namespace TicTacToe.Server.Domain.Model;

/// <summary>Доменная модель ответа с парой токенов.</summary>
public class JwtResponse
{
    /// <summary>Тип токенов, подставляемый клиентом в заголовок Authorization (Bearer).</summary>
    public string Type { get; init; } = null!;

    /// <summary>Access-токен: краткоживущий пропуск для рабочих запросов.</summary>
    public string AccessToken { get; init; } = null!;

    /// <summary>Refresh-токен: долгоживущий токен для продления сессии.</summary>
    public string RefreshToken { get; init; } = null!;
}