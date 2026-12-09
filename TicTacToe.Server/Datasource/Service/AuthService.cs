namespace TicTacToe.Server.Datasource.Service;

using System.Text;
using TicTacToe.Server.Domain.Model;
using TicTacToe.Server.Domain.Service;

/// <summary>Реализация сервиса аутентификации через UserService.</summary>
internal class AuthService : IAuthService
{
    /// <summary>Сервис пользователей.</summary>
    private readonly IUserService userService;

    /// <summary>Принимает UserService через конструктор.</summary>
    /// <param name="userService">Сервис пользователей.</param>
    public AuthService(IUserService userService)
    {
        this.userService = userService;
    }

    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    /// <returns>true, если регистрация успешна; false, если логин занят.</returns>
    public bool Register(SignUpRequest request) => userService.Register(request);

    /// <summary>Проверяет заголовок Authorization и возвращает UUID пользователя.</summary>
    /// <param name="authorizationHeader">Значение заголовка Authorization.</param>
    /// <returns>UUID пользователя или null.</returns>
    public Guid? Authenticate(string authorizationHeader)
    {
        var credentials = ParseBasicCredentials(authorizationHeader);
        if (credentials == null) return null;

        return userService.ValidateCredentials(credentials.Value.Login, credentials.Value.Password);
    }

    /// <summary>Извлекает логин и пароль из заголовка Authorization: Basic base64(login:password).</summary>
    /// <param name="authorizationHeader">Значение заголовка Authorization.</param>
    /// <returns>Пара логин/пароль либо null, если заголовок отсутствует или имеет неверный формат.</returns>
    private static (string Login, string Password)? ParseBasicCredentials(string authorizationHeader)
    {
        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !authorizationHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return null;

        var encoded = authorizationHeader.Substring("Basic ".Length).Trim();

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
        }
        catch (FormatException)
        {
            return null;
        }

        var index = decoded.IndexOf(':');
        if (index < 0) return null;

        return (decoded.Substring(0, index), decoded.Substring(index + 1));
    }
}