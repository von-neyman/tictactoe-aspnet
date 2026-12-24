namespace TicTacToe.Server.Domain.Service;

using TicTacToe.Server.Domain.Model;

/// <summary>Сервис аутентификации: регистрация, вход и обновление токенов.</summary>
public interface IAuthService
{
    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    /// <returns>true, если регистрация успешна; false, если логин занят.</returns>
    bool Register(SignUpRequest request);

    /// <summary>Проверяет логин и пароль и выпускает пару токенов.</summary>
    /// <param name="request">Логин и пароль пользователя.</param>
    /// <returns>Пара токенов либо null, если логин не найден или пароль неверен.</returns>
    JwtResponse? Authenticate(JwtRequest request);

    /// <summary>Продлевает access-токен по действующему refresh-токену.</summary>
    /// <param name="refreshToken">Действующий refresh-токен.</param>
    /// <returns>Новый access-токен и тот же самый refresh-токен либо null, если refresh-токен недействителен.</returns>
    JwtResponse? RenewAccessToken(string refreshToken);

    /// <summary>Продлевает refresh-токен по действующему refresh-токену, выпуская новую пару.</summary>
    /// <param name="refreshToken">Действующий refresh-токен.</param>
    /// <param name="currentUserId">UUID пользователя, от имени которого пришёл запрос.</param>
    /// <returns>Новая пара токенов либо null, если refresh-токен недействителен или принадлежит другому пользователю.</returns>
    JwtResponse? RenewRefreshToken(string refreshToken, Guid currentUserId);
}