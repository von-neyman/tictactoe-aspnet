namespace TicTacToe.Server.Datasource.Repository;

using TicTacToe.Server.Datasource.Model;
using TicTacToe.Server.Domain.Enum;

/// <summary>Реализация репозитория игр через EF Core.</summary>
internal class GameRepository : IGameRepository
{
    /// <summary>Контекст базы данных.</summary>
    private readonly GameDbContext context;

    /// <summary>Принимает контекст базы данных через конструктор.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public GameRepository(GameDbContext context)
    {
        this.context = context;
    }

    /// <summary>Сохраняет игру: добавляет новую или обновляет существующую.</summary>
    /// <param name="game">Модель игры для сохранения.</param>
    public void Save(GameEntity game)
    {
        var existing = GetById(game.Id);

        if (existing == null) context.Games.Add(game);
        else context.Entry(existing).CurrentValues.SetValues(game);

        context.SaveChanges();
    }

    /// <summary>Возвращает игру по идентификатору или null, если игра не найдена.</summary>
    /// <param name="id">Идентификатор игры.</param>
    /// <returns>Модель игры или null.</returns>
    public GameEntity? GetById(Guid id) => context.Games.Find(id);

    /// <summary>Возвращает список доступных игр (ожидание игроков), исключая игры указанного пользователя.</summary>
    /// <param name="excludeUserId">UUID пользователя, чьи игры нужно исключить.</param>
    /// <returns>Список моделей игр.</returns>
    public List<GameEntity> GetAvailableGames(Guid? excludeUserId = null)
    {
        var query = context.Games.Where(g => g.State == GameState.WaitingForPlayers);
        if (excludeUserId.HasValue) query = query.Where(g => g.CreatorId != excludeUserId);
        return query.ToList();
    }

    /// <summary>Возвращает список незавершённых игр пользователя.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>Список моделей игр.</returns>
    public List<GameEntity> GetUserGames(Guid? userId = null)
    {
        var query = context.Games.Where(g => g.State != GameState.Draw && g.State != GameState.PlayerWon);
        if (userId.HasValue) query = query.Where(g => g.PlayerXId == userId || g.PlayerOId == userId);
        return query.ToList();
    }

    /// <summary>Возвращает список завершённых игр пользователя: победы и ничьи, свежие сверху.</summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>Список моделей игр.</returns>
    public List<GameEntity> GetFinishedGames(Guid userId)
    {
        return context.Games.Where(g => (g.State == GameState.PlayerWon || g.State == GameState.Draw) && (g.PlayerXId == userId || g.PlayerOId == userId)).OrderByDescending(g => g.CreatedAt).ToList();
    }
}