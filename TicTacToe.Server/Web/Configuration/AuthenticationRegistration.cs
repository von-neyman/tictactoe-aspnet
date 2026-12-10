namespace TicTacToe.Server.Web.Configuration;

using Microsoft.AspNetCore.Authentication;
using TicTacToe.Server.Web.Authentication;

/// <summary>Регистрация схемы аутентификации в DI-контейнере.</summary>
public static class AuthenticationRegistration
{
    /// <summary>Подключает Basic-аутентификацию и авторизацию.</summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddBasicAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication("Basic").AddScheme<AuthenticationSchemeOptions, UserAuthenticator>("Basic", null);
        services.AddAuthorization();

        return services;
    }
}