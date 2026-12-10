namespace TicTacToe.Server.Logging;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

/// <summary>Регистрация провайдеров логирования.</summary>
public static class LoggingRegistration
{
    /// <summary>Включает запись журнала в файл, если в конфигурации задан путь (ключ Logging:File:Path).</summary>
    /// <param name="logging">Построитель логирования.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <param name="environment">Окружение приложения (для корневого каталога содержимого).</param>
    /// <returns>Тот же построитель для цепочки вызовов.</returns>
    public static ILoggingBuilder AddFileLogging(this ILoggingBuilder logging, IConfiguration configuration, IHostEnvironment environment)
    {
        var directory = configuration["Logging:File:Path"];
        if (string.IsNullOrWhiteSpace(directory)) return logging;

        try
        {
            logging.AddProvider(new FileLoggerProvider(Path.Combine(environment.ContentRootPath, directory), "server"));
        }
        catch (Exception exception)
        {
            // Логирование не должно мешать запуску: если файл недоступен, работаем с консолью.
            Console.Error.WriteLine($"Файловое логирование недоступно: {exception.Message}");
        }

        return logging;
    }
}