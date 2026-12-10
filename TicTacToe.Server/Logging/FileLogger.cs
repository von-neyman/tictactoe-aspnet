namespace TicTacToe.Server.Logging;

using System.Text;

/// <summary>Логгер, форматирующий запись журнала и передающий её провайдеру.</summary>
internal sealed class FileLogger : ILogger
{
    /// <summary>Провайдер, которому передаётся готовая строка.</summary>
    private readonly FileLoggerProvider provider;

    /// <summary>Категория логгера.</summary>
    private readonly string category;

    /// <summary>Создаёт логгер для указанной категории.</summary>
    /// <param name="provider">Провайдер, пишущий в файл.</param>
    /// <param name="category">Имя категории.</param>
    public FileLogger(FileLoggerProvider provider, string category)
    {
        this.provider = provider;
        this.category = category;
    }

    /// <summary>Области видимости не поддерживаются: возвращается null.</summary>
    /// <typeparam name="TState">Тип состояния области.</typeparam>
    /// <param name="state">Состояние области.</param>
    /// <returns>Всегда null.</returns>
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    /// <summary>Проверяет, нужно ли писать запись такого уровня.</summary>
    /// <param name="logLevel">Уровень записи.</param>
    /// <returns>true, если уровень не None; итоговая фильтрация выполняется настройками логирования.</returns>
    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    /// <summary>Форматирует запись и передаёт её в файл.</summary>
    /// <typeparam name="TState">Тип состояния записи.</typeparam>
    /// <param name="logLevel">Уровень записи.</param>
    /// <param name="eventId">Идентификатор события.</param>
    /// <param name="state">Состояние записи.</param>
    /// <param name="exception">Исключение, если есть.</param>
    /// <param name="formatter">Функция форматирования сообщения.</param>
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var builder = new StringBuilder();
        builder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
            .Append(' ')
            .Append(logLevel.ToString().ToUpperInvariant())
            .Append(' ')
            .Append(category)
            .Append(": ")
            .Append(formatter(state, exception));

        if (exception != null) builder.AppendLine().Append(exception);

        provider.Write(builder.ToString());
    }
}