namespace TicTacToe.Server.Security;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>Регистрация настроек JWT в DI-контейнере.</summary>
public static class JwtRegistration
{
    /// <summary>Минимально допустимая длина ключа подписи JWT в символах.</summary>
    private const int MinJwtKeyLength = 32;

    /// <summary>Привязывает настройки JWT и проверяет, что ключ подписи задан и достаточно длинный.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddJwtOptions(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtOptions.SectionName);

        var key = section[nameof(JwtOptions.Key)];
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("Ключ подписи JWT не задан. Задайте 'Jwt:Key' пользовательскими секретами или переменной окружения.");
        }

        if (key.Length < MinJwtKeyLength)
        {
            throw new InvalidOperationException($"Ключ подписи JWT слишком короткий: {key.Length} символов, требуется не менее {MinJwtKeyLength}.");
        }

        services.Configure<JwtOptions>(section);

        return services;
    }
}