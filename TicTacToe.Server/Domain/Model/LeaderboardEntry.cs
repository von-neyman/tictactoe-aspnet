namespace TicTacToe.Server.Domain.Model;

/// <summary>Запись таблицы лидеров: результаты игрока.</summary>
public class LeaderboardEntry
{
    /// <summary>UUID игрока.</summary>
    public Guid UserId { get; init; }

    /// <summary>Количество побед.</summary>
    public int Wins { get; init; }

    /// <summary>Количество поражений.</summary>
    public int Losses { get; init; }

    /// <summary>Количество ничьих.</summary>
    public int Draws { get; init; }

    /// <summary>Отношение побед к сумме поражений и ничьих.</summary>
    /// <remarks>null означает, что поражений и ничьих нет и отношение не определено: игрок ни разу не проиграл.</remarks>
    public double? WinRatio { get; init; }
}