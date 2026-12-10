namespace TicTacToe.Server;

using TicTacToe.Server.DI;
using TicTacToe.Server.Logging;
using TicTacToe.Server.Web.ExceptionHandling;

/// <summary>Точка входа приложения: настройка конвейера обработки запросов и запуск сервера.</summary>
public class Program
{
    /// <summary>Собирает приложение и запускает обработку запросов.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHealthChecks();

        builder.Logging.AddFileLogging(builder.Configuration, builder.Environment);

        Configuration.Configure(builder.Services, builder.Configuration);

        var app = builder.Build();

        app.UseCors();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.MapControllers();
        app.MapHealthChecks("/health");
        app.Run();
    }
}