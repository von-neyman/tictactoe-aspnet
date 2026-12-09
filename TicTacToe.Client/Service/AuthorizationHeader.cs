namespace TicTacToe.Client.Service;

using System.Text;

/// <summary>Формирование заголовка авторизации.</summary>
internal static class AuthorizationHeader
{
    /// <summary>Создаёт значение заголовка Authorization для схемы Basic.</summary>
    /// <param name="login">Логин пользователя.</param>
    /// <param name="password">Пароль пользователя.</param>
    /// <returns>Строка вида "Basic base64(login:password)".</returns>
    internal static string CreateBasic(string login, string password)
    {
        var credentials = $"{login}:{password}";
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
        return $"Basic {encoded}";
    }
}