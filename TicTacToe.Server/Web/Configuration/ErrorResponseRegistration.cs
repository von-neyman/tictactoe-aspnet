namespace TicTacToe.Server.Web.Configuration;

using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.Web.Model;

/// <summary>Регистрация единого формата ответа на ошибки валидации модели.</summary>
public static class ErrorResponseRegistration
{
    /// <summary>Заменяет стандартный ответ ProblemDetails на ErrorResponse с текстом причины.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddErrorResponseFormat(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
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

        return services;
    }
}