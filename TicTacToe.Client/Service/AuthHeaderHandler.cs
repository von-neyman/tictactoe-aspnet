namespace TicTacToe.Client.Service;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TicTacToe.Client.Model;

/// <summary>Обработчик HTTP-сообщений: подставляет Bearer-токен и обновляет его при отказе сервера.</summary>
public class AuthHeaderHandler : DelegatingHandler
{
    /// <summary>Имя HTTP-клиента, которым выполняются запросы обновления токенов в обход этого обработчика.</summary>
    public const string RefreshClientName = "token-refresh";

    /// <summary>За сколько минут до истечения refresh-токена он продлевается.</summary>
    private const int RefreshRenewalThresholdMinutes = 60;

    /// <summary>Сервис сессии.</summary>
    private readonly AuthService authService;

    /// <summary>Фабрика HTTP-клиентов для запросов обновления.</summary>
    private readonly IHttpClientFactory httpClientFactory;

    /// <summary>Логгер.</summary>
    private readonly ILogger<AuthHeaderHandler> logger;

    /// <summary>Блокировка, чтобы одновременные отказы сервера не запускали несколько обновлений подряд.</summary>
    private readonly SemaphoreSlim refreshLock = new(1, 1);

    /// <summary>Принимает зависимости через конструктор.</summary>
    /// <param name="authService">Сервис сессии.</param>
    /// <param name="httpClientFactory">Фабрика HTTP-клиентов.</param>
    /// <param name="logger">Логгер.</param>
    public AuthHeaderHandler(AuthService authService, IHttpClientFactory httpClientFactory, ILogger<AuthHeaderHandler> logger)
    {
        this.authService = authService;
        this.httpClientFactory = httpClientFactory;
        this.logger = logger;
    }

    /// <summary>Подставляет токен, отправляет запрос и при отказе обновляет токен и повторяет запрос.</summary>
    /// <param name="request">Исходящий запрос.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Ответ сервера.</returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var accessToken = authService.AccessToken;
        AttachAccessToken(request, accessToken);

        // Запрос нельзя отправить дважды, поэтому копия для повтора готовится заранее.
        var retry = accessToken != null && authService.RefreshToken != null ? await CloneAsync(request, cancellationToken) : null;

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || retry == null) return response;

        if (!await TryRefreshAsync(accessToken, cancellationToken)) return response;

        AttachAccessToken(retry, authService.AccessToken);
        return await base.SendAsync(retry, cancellationToken);
    }

    /// <summary>Подставляет заголовок Authorization с Bearer-токеном, если токен есть.</summary>
    /// <param name="request">Запрос.</param>
    /// <param name="accessToken">Access-токен либо null.</param>
    private static void AttachAccessToken(HttpRequestMessage request, string? accessToken)
    {
        if (accessToken == null) return;

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    /// <summary>Делает копию запроса, пригодную для повторной отправки.</summary>
    /// <param name="request">Исходный запрос.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Копия запроса с буферизованным телом.</returns>
    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        if (request.Content != null)
        {
            var body = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            clone.Content = new ByteArrayContent(body);

            foreach (var header in request.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        return clone;
    }

    /// <summary>Обновляет токены сессии, если это ещё не сделал другой запрос.</summary>
    /// <param name="failedAccessToken">Токен, с которым запрос получил отказ.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>true, если токены обновлены и запрос можно повторить.</returns>
    private async Task<bool> TryRefreshAsync(string? failedAccessToken, CancellationToken cancellationToken)
    {
        await refreshLock.WaitAsync(cancellationToken);

        try
        {
            // Токен уже сменился: если он есть — его обновил другой запрос и можно повторять, а если сессию уже сожгли — повторять нечего.
            if (authService.AccessToken != failedAccessToken) return authService.AccessToken != null;

            var refreshToken = authService.RefreshToken;
            if (refreshToken == null) return false;

            var client = httpClientFactory.CreateClient(RefreshClientName);

            var renewed = await RequestNewAccessTokenAsync(client, refreshToken, cancellationToken);
            if (renewed == null)
            {
                await authService.ExpireAsync();
                return false;
            }

            await authService.UpdateTokensAsync(renewed);

            if (ShouldRenewRefreshToken(renewed.RefreshToken))
            {
                var pair = await RequestNewTokenPairAsync(client, renewed, cancellationToken);
                if (pair != null) await authService.UpdateTokensAsync(pair);
            }

            return true;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    /// <summary>Проверяет, пора ли продлить refresh-токен: до истечения осталось меньше часа.</summary>
    /// <param name="refreshToken">Строка refresh-токена.</param>
    /// <returns>true, если refresh-токен пора продлить.</returns>
    private static bool ShouldRenewRefreshToken(string refreshToken)
    {
        var expiresAt = TokenPayload.GetExpiresAt(refreshToken);
        if (expiresAt == null) return false;

        return expiresAt.Value - DateTime.UtcNow < TimeSpan.FromMinutes(RefreshRenewalThresholdMinutes);
    }

    /// <summary>Запрашивает новый access-токен по refresh-токену.</summary>
    /// <param name="client">HTTP-клиент без этого обработчика.</param>
    /// <param name="refreshToken">Действующий refresh-токен.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Новая пара либо null, если запрос не удался.</returns>
    private async Task<JwtResponse?> RequestNewAccessTokenAsync(HttpClient client, string refreshToken, CancellationToken cancellationToken)
    {
        try
        {
            var body = new RefreshJwtRequest { RefreshToken = refreshToken };
            var response = await client.PostAsJsonAsync("auth/access-token", body, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<JwtResponse>(cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Не удалось обновить access-токен.");
            return null;
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Не удалось разобрать ответ сервера при обновлении access-токена.");
            return null;
        }
    }

    /// <summary>Запрашивает новую пару токенов по действующему refresh-токену.</summary>
    /// <param name="client">HTTP-клиент без этого обработчика.</param>
    /// <param name="tokens">Действующая пара токенов.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Новая пара либо null, если запрос не удался.</returns>
    private async Task<JwtResponse?> RequestNewTokenPairAsync(HttpClient client, JwtResponse tokens, CancellationToken cancellationToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "auth/refresh-token")
            {
                Content = JsonContent.Create(new RefreshJwtRequest { RefreshToken = tokens.RefreshToken })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

            var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<JwtResponse>(cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Не удалось продлить refresh-токен.");
            return null;
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Не удалось разобрать ответ сервера при продлении refresh-токена.");
            return null;
        }
    }
}