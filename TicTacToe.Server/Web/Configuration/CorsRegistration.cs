namespace TicTacToe.Server.Web.Configuration;

using Microsoft.Extensions.Configuration;

/// <summary>Регистрация политики CORS.</summary>
public static class CorsRegistration
{
    /// <summary>Разрешает запросы с адреса клиента, указанного в конфигурации (ключ CorsOrigins).</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddApplicationCors(this IServiceCollection services, IConfiguration configuration)
    {
        var corsOrigins = configuration["CorsOrigins"] ?? "";

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
            });
        });

        return services;
    }
}