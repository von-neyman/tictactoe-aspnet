namespace TicTacToe.Server.DI;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TicTacToe.Server.Datasource.Repository;
using TicTacToe.Server.Datasource.Service;
using TicTacToe.Server.Domain.Service;
using TicTacToe.Server.Security;
using TicTacToe.Server.Web.Configuration;

/// <summary>Конфигурация графа зависимостей приложения.</summary>
public static class Configuration
{
    /// <summary>Регистрирует все зависимости в DI-контейнере.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    public static void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationCors(configuration);
        services.AddBearerAuthentication();
        services.AddJwtOptions(configuration);
        services.AddErrorResponseFormat();
        services.AddApplicationSwagger();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var password = configuration["DbPassword"];
        if (!string.IsNullOrEmpty(password))
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString)
            {
                Password = password
            };
            connectionString = builder.ConnectionString;
        }

        services.AddDbContext<GameDbContext>(options => options.UseNpgsql(connectionString));

        services.AddSingleton<IJwtProvider, JwtProvider>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGameService, GameService>();
    }
}