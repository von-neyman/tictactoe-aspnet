namespace TicTacToe.Server.Datasource.Repository;

using Microsoft.EntityFrameworkCore;
using TicTacToe.Server.Datasource.Model;

/// <summary>Контекст базы данных игры.</summary>
public class GameDbContext : DbContext
{
    /// <summary>Конструктор контекста.</summary>
    /// <param name="options">Опции контекста.</param>
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

    /// <summary>Пользователи.</summary>
    public DbSet<UserEntity> Users { get; set; } = null!;

    /// <summary>Игры.</summary>
    public DbSet<GameEntity> Games { get; set; } = null!;
}