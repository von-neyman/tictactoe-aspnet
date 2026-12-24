namespace TicTacToe.Server.Web.Authentication;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

/// <summary>Расширения для чтения данных пользователя из claims.</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Возвращает UUID текущего пользователя из claim'а sub.</summary>
    /// <param name="principal">Principal с claims аутентифицированного пользователя.</param>
    /// <returns>UUID пользователя.</returns>
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!Guid.TryParse(claim, out var userId))
        {
            throw new InvalidOperationException("В claims пользователя отсутствует корректный идентификатор.");
        }

        return userId;
    }
}