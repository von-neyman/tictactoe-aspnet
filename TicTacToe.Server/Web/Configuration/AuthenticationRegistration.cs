namespace TicTacToe.Server.Web.Configuration;

using Microsoft.AspNetCore.Authentication;
using TicTacToe.Server.Web.Authentication;

/// <summary>Регистрация схемы аутентификации в DI-контейнере.</summary>
public static class AuthenticationRegistration
{
    /// <summary>Имя схемы аутентификации: по стандарту RFC 6750 это Bearer.</summary>
    /// <remarks>Должно совпадать со значением, которое сервис авторизации возвращает в поле Type ответа.</remarks>
    public const string SchemeName = "Bearer";

    /// <summary>Подключает Bearer-аутентификацию и авторизацию.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddBearerAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(SchemeName).AddScheme<AuthenticationSchemeOptions, UserAuthenticator>(SchemeName, null);
        services.AddAuthorization();

        return services;
    }
}