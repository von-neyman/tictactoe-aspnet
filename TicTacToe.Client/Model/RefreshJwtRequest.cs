namespace TicTacToe.Client.Model;

/// <summary>Запрос на обновление токена по refresh-токену.</summary>
public class RefreshJwtRequest
{
    /// <summary>Refresh-токен.</summary>
    public string RefreshToken { get; set; } = null!;
}