namespace TicTacToe.Client.Model;

/// <summary>Ответ сервера с парой токенов.</summary>
public class JwtResponse
{
    /// <summary>Тип токенов, подставляемый в заголовок Authorization (Bearer).</summary>
    public string Type { get; set; } = null!;

    /// <summary>Access-токен: краткоживущий пропуск для рабочих запросов.</summary>
    public string AccessToken { get; set; } = null!;

    /// <summary>Refresh-токен: долгоживущий токен для продления сессии.</summary>
    public string RefreshToken { get; set; } = null!;
}