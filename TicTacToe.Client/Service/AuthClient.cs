namespace TicTacToe.Client.Service;

using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TicTacToe.Client.Model;

/// <summary>Клиент для взаимодействия с API аутентификации.</summary>
public class AuthClient
{
    /// <summary>HTTP-клиент для запросов к серверу.</summary>
    private readonly HttpClient http;

    /// <summary>Логгер клиента.</summary>
    private readonly ILogger<AuthClient> logger;

    /// <summary>Принимает зависимости через конструктор.</summary>
    /// <param name="http">HTTP-клиент.</param>
    /// <param name="logger">Логгер.</param>
    public AuthClient(HttpClient http, ILogger<AuthClient> logger)
    {
        this.http = http;
        this.logger = logger;
    }

    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <returns>true, если регистрация успешна.</returns>
    public async Task<bool> SignUpAsync(string login, string password)
    {
        try
        {
            var request = new SignUpRequest { Login = login, Password = password };
            var response = await http.PostAsJsonAsync("auth/signup", request);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Не удалось отправить запрос регистрации.");
            return false;
        }
    }

    /// <summary>Авторизует пользователя и возвращает UUID.</summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <returns>UUID пользователя или null, если авторизация не удалась.</returns>
    public async Task<Guid?> LoginAsync(string login, string password)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "auth/login");
            request.Headers.Add("Authorization", AuthorizationHeader.CreateBasic(login, password));

            var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return result?.Id;
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Не удалось отправить запрос авторизации.");
            return null;
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Не удалось разобрать ответ сервера при авторизации.");
            return null;
        }
    }

    /// <summary>Внутренняя модель ответа логина.</summary>
    private class LoginResponse
    {
        /// <summary>UUID пользователя.</summary>
        public Guid Id { get; set; }
    }
}