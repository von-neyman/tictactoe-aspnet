namespace TicTacToe.Server.Web.Model;

/// <summary>Ответ с парой токенов для клиента.</summary>
public class JwtResponse
{
    /// <summary>Тип токенов, подставляемый клиентом в заголовок Authorization (Bearer).</summary>
    public string Type { get; set; } = null!;

    /// <summary>Access-токен: краткоживущий пропуск для рабочих запросов.</summary>
    public string AccessToken { get; set; } = null!;

    /// <summary>Refresh-токен: долгоживущий токен для продления сессии.</summary>
    public string RefreshToken { get; set; } = null!;
}