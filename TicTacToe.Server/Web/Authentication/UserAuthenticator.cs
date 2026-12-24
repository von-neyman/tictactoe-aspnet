namespace TicTacToe.Server.Web.Authentication;

using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using TicTacToe.Server.Security;

/// <summary>Обработчик аутентификации по Bearer-токену из заголовка Authorization.</summary>
public class UserAuthenticator : AuthenticationHandler<AuthenticationSchemeOptions>
{
    /// <summary>Префикс заголовка Authorization для схемы Bearer.</summary>
    private const string BearerPrefix = "Bearer ";

    /// <summary>Провайдер JWT-токенов.</summary>
    private readonly IJwtProvider jwtProvider;

    /// <summary>Конструктор обработчика.</summary>
    /// <param name="options">Опции схемы аутентификации.</param>
    /// <param name="logger">Фабрика логгеров.</param>
    /// <param name="encoder">Кодировщик URL.</param>
    /// <param name="jwtProvider">Провайдер JWT-токенов.</param>
    public UserAuthenticator(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IJwtProvider jwtProvider)
        : base(options, logger, encoder)
    {
        this.jwtProvider = jwtProvider;
    }

    /// <summary>Проверяет access-токен из заголовка Authorization и строит личность пользователя.</summary>
    /// <returns>Результат аутентификации.</returns>
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var headerValues))
            return Task.FromResult(AuthenticateResult.NoResult());

        var header = headerValues.ToString();
        if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.Fail("Ожидается схема Bearer."));

        var token = header.Substring(BearerPrefix.Length).Trim();
        if (string.IsNullOrEmpty(token))
            return Task.FromResult(AuthenticateResult.Fail("Токен не передан."));

        if (!jwtProvider.ValidateAccessToken(token))
            return Task.FromResult(AuthenticateResult.Fail("Недействительный access-токен."));

        var claims = jwtProvider.GetClaims(token);
        if (claims == null)
            return Task.FromResult(AuthenticateResult.Fail("Не удалось получить claims из токена."));

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}