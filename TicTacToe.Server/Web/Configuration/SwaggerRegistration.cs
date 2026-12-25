namespace TicTacToe.Server.Web.Configuration;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

/// <summary>Регистрация Swagger и описания схемы авторизации для него.</summary>
public static class SwaggerRegistration
{
    /// <summary>Имя схемы безопасности в описании OpenAPI.</summary>
    private const string SecuritySchemeName = "Bearer";

    /// <summary>Подключает Swagger с описанием Bearer-авторизации.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddApplicationSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(SecuritySchemeName, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Access-токен, полученный при входе. Слово Bearer Swagger подставит сам."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = SecuritySchemeName
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}