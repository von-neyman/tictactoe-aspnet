namespace TicTacToe.Server.Domain.Model;

/// <summary>Доменная модель запроса на вход: логин и пароль.</summary>
public class JwtRequest
{
    /// <summary>Логин пользователя.</summary>
    public string Login { get; init; } = null!;

    /// <summary>Пароль пользователя.</summary>
    public string Password { get; init; } = null!;
}