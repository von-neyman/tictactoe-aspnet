namespace TicTacToe.Server;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.DI;
using TicTacToe.Server.Web.Authentication;
using TicTacToe.Server.Web.ExceptionHandling;
using TicTacToe.Server.Web.Model;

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

        // Ошибки валидации модели тоже отдаём в общем формате ErrorResponse, а не в виде ProblemDetails.
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var message = string.Join(" ", context.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? error.Exception?.Message
                        : error.ErrorMessage)
                    .Where(text => !string.IsNullOrWhiteSpace(text)));

                if (string.IsNullOrWhiteSpace(message)) message = "Некорректный запрос.";

                return new BadRequestObjectResult(new ErrorResponse { Message = message });
            };
        });

        builder.Services.AddAuthentication("Basic").AddScheme<AuthenticationSchemeOptions, UserAuthenticator>("Basic", null);
        builder.Services.AddAuthorization();

        var corsOrigins = builder.Configuration["CorsOrigins"] ?? "";
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
            });
        });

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