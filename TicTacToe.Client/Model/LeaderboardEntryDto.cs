namespace TicTacToe.Client.Model;

/// <summary>Строка таблицы лидеров.</summary>
public class LeaderboardEntryDto
{
    /// <summary>UUID игрока.</summary>
    public Guid UserId { get; set; }

    /// <summary>Логин игрока.</summary>
    public string Login { get; set; } = null!;

    /// <summary>Отношение побед к сумме поражений и ничьих.</summary>
    /// <remarks>null означает, что поражений и ничьих нет и отношение не определено.</remarks>
    public double? WinRatio { get; set; }

    /// <summary>Количество побед.</summary>
    public int Wins { get; set; }

    /// <summary>Количество поражений.</summary>
    public int Losses { get; set; }

    /// <summary>Количество ничьих.</summary>
    public int Draws { get; set; }
}