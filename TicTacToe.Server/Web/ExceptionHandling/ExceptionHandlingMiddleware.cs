namespace TicTacToe.Server.Web.ExceptionHandling;

using TicTacToe.Server.Web.Model;

/// <summary>Middleware обработки непредвиденных исключений: единый формат ответа и запись в лог.</summary>
internal class ExceptionHandlingMiddleware
{
    /// <summary>Следующий компонент конвейера.</summary>
    private readonly RequestDelegate next;

    /// <summary>Логгер приложения.</summary>
    private readonly ILogger<ExceptionHandlingMiddleware> logger;

    /// <summary>Принимает следующий компонент конвейера и логгер.</summary>
    /// <param name="next">Следующий делегат конвейера.</param>
    /// <param name="logger">Логгер приложения.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    /// <summary>Выполняет следующий компонент конвейера и перехватывает необработанные исключения.</summary>
    /// <param name="context">Контекст текущего HTTP-запроса.</param>
    /// <returns>Задача обработки запроса.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Необработанное исключение при обработке запроса {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted) throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ErrorResponse { Message = "Внутренняя ошибка сервера." });
        }
    }
}