namespace TicTacToe.Client.Service;

/// <summary>Сервис для хранения учётных данных текущего пользователя.</summary>
public class AuthService
{
    /// <summary>Логин текущего пользователя (null, если не аутентифицирован).</summary>
    public string? Login { get; private set; }

    /// <summary>UUID текущего пользователя (null, если не аутентифицирован).</summary>
    public Guid? UserId { get; private set; }

    /// <summary>Пароль текущего пользователя (null, если не аутентифицирован).</summary>
    private string? password;

    /// <summary>Признак того, что пользователь аутентифицирован.</summary>
    public bool IsAuthenticated => Login != null && password != null;

    /// <summary>Сохраняет учётные данные после успешного логина.</summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <param name="userId">UUID пользователя.</param>
    public void SetCredentials(string login, string password, Guid userId)
    {
        Login = login;
        this.password = password;
        UserId = userId;
    }

    /// <summary>Очищает учётные данные (выход).</summary>
    public void Clear()
    {
        Login = null;
        password = null;
        UserId = null;
    }

    /// <summary>Возвращает значение заголовка Authorization для Basic Auth.</summary>
    /// <returns>Строка вида "Basic base64(login:password)".</returns>
    public string GetAuthorizationHeader()
    {
        if (Login == null || password == null) return string.Empty;
        return AuthorizationHeader.CreateBasic(Login, password);
    }
}