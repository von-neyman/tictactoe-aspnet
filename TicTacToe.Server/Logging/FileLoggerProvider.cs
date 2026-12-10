namespace TicTacToe.Server.Logging;

/// <summary>Провайдер логирования, записывающий записи журнала в текстовый файл на текущую дату.</summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    /// <summary>Писатель в файл журнала.</summary>
    private readonly StreamWriter writer;

    /// <summary>Объект для синхронизации записи из разных потоков.</summary>
    private readonly object syncRoot = new();

    /// <summary>Открывает файл журнала на текущую дату; при повторном запуске в тот же день файл дописывается.</summary>
    /// <param name="directory">Папка для файлов журнала.</param>
    /// <param name="baseName">Префикс имени файла.</param>
    public FileLoggerProvider(string directory, string baseName)
    {
        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, $"{baseName}-{DateTime.Now:yyyy-MM-dd}.log");
        writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read))
        {
            AutoFlush = true
        };
    }

    /// <summary>Создаёт логгер для указанной категории.</summary>
    /// <param name="categoryName">Имя категории (обычно полное имя класса).</param>
    /// <returns>Логгер, пишущий в файл.</returns>
    public ILogger CreateLogger(string categoryName) => new FileLogger(this, categoryName);

    /// <summary>Закрывает файл журнала.</summary>
    public void Dispose()
    {
        lock (syncRoot) writer.Dispose();
    }

    /// <summary>Записывает строку в файл; вызывается из логгеров.</summary>
    /// <param name="line">Готовая строка журнала.</param>
    internal void Write(string line)
    {
        lock (syncRoot) writer.WriteLine(line);
    }
}