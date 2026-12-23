namespace TicTacToe.Server.Security;

using System.Security.Claims;
using TicTacToe.Server.Domain.Model;

/// <summary>Выпуск и проверка JWT-токенов.</summary>
public interface IJwtProvider
{
    /// <summary>Выпускает access-токен для пользователя.</summary>
    /// <param name="user">Пользователь, для которого выпускается токен.</param>
    /// <returns>Строка токена.</returns>
    string GenerateAccessToken(User user);

    /// <summary>Выпускает refresh-токен для пользователя.</summary>
    /// <param name="user">Пользователь, для которого выпускается токен.</param>
    /// <returns>Строка токена.</returns>
    string GenerateRefreshToken(User user);

    /// <summary>Проверяет access-токен.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>true, если токен подлинный, не истёк и выпущен как access-токен.</returns>
    bool ValidateAccessToken(string token);

    /// <summary>Проверяет refresh-токен.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>true, если токен подлинный, не истёк и выпущен как refresh-токен.</returns>
    bool ValidateRefreshToken(string token);

    /// <summary>Возвращает claims из подлинного токена.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>Список claims либо null, если токен не прошёл проверку подписи и срока.</returns>
    IReadOnlyList<Claim>? GetClaims(string token);
}