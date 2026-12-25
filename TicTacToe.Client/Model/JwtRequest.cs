namespace TicTacToe.Client.Model;

/// <summary>Запрос на вход в систему.</summary>
public class JwtRequest
{
    /// <summary>Логин пользователя.</summary>
    public string Login { get; set; } = null!;

    /// <summary>Пароль пользователя.</summary>
    public string Password { get; set; } = null!;
}