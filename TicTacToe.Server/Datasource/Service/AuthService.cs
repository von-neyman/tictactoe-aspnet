namespace TicTacToe.Server.Datasource.Service;

using System.IdentityModel.Tokens.Jwt;
using TicTacToe.Server.Domain.Model;
using TicTacToe.Server.Domain.Service;
using TicTacToe.Server.Security;

/// <summary>Реализация сервиса аутентификации: регистрация, вход и обновление токенов.</summary>
internal class AuthService : IAuthService
{
    /// <summary>Тип токенов, сообщаемый клиенту в ответе.</summary>
    private const string TokenType = "Bearer";

    /// <summary>Сервис пользователей.</summary>
    private readonly IUserService userService;

    /// <summary>Провайдер JWT-токенов.</summary>
    private readonly IJwtProvider jwtProvider;

    /// <summary>Принимает сервис пользователей и провайдер токенов через конструктор.</summary>
    /// <param name="userService">Сервис пользователей.</param>
    /// <param name="jwtProvider">Провайдер JWT-токенов.</param>
    public AuthService(IUserService userService, IJwtProvider jwtProvider)
    {
        this.userService = userService;
        this.jwtProvider = jwtProvider;
    }

    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    /// <returns>true, если регистрация успешна; false, если логин занят.</returns>
    public bool Register(SignUpRequest request) => userService.Register(request);

    /// <summary>Проверяет логин и пароль и выпускает пару токенов.</summary>
    /// <param name="request">Логин и пароль пользователя.</param>
    /// <returns>Пара токенов либо null, если логин не найден или пароль неверен.</returns>
    public JwtResponse? Authenticate(JwtRequest request)
    {
        var user = userService.ValidateCredentials(request.Login, request.Password);
        if (user == null) return null;

        return CreateResponse(user);
    }

    /// <summary>Продлевает access-токен по действующему refresh-токену.</summary>
    /// <param name="refreshToken">Действующий refresh-токен.</param>
    /// <returns>Новый access-токен и тот же самый refresh-токен либо null, если refresh-токен недействителен.</returns>
    public JwtResponse? RenewAccessToken(string refreshToken)
    {
        var user = GetUserByRefreshToken(refreshToken);
        if (user == null) return null;

        return new JwtResponse
        {
            Type = TokenType,
            AccessToken = jwtProvider.GenerateAccessToken(user),
            RefreshToken = refreshToken
        };
    }

    /// <summary>Продлевает refresh-токен по действующему refresh-токену, выпуская новую пару.</summary>
    /// <param name="refreshToken">Действующий refresh-токен.</param>
    /// <param name="currentUserId">UUID пользователя, от имени которого пришёл запрос.</param>
    /// <returns>Новая пара токенов либо null, если refresh-токен недействителен или принадлежит другому пользователю.</returns>
    public JwtResponse? RenewRefreshToken(string refreshToken, Guid currentUserId)
    {
        var user = GetUserByRefreshToken(refreshToken);
        if (user == null || user.Id != currentUserId) return null;

        return CreateResponse(user);
    }

    /// <summary>Выпускает пару токенов для пользователя.</summary>
    /// <param name="user">Пользователь.</param>
    /// <returns>Пара токенов.</returns>
    private JwtResponse CreateResponse(User user)
    {
        return new JwtResponse
        {
            Type = TokenType,
            AccessToken = jwtProvider.GenerateAccessToken(user),
            RefreshToken = jwtProvider.GenerateRefreshToken(user)
        };
    }

    /// <summary>Возвращает пользователя — владельца refresh-токена.</summary>
    /// <param name="refreshToken">Строка refresh-токена.</param>
    /// <returns>Пользователь либо null, если токен недействителен или пользователь не найден.</returns>
    private User? GetUserByRefreshToken(string refreshToken)
    {
        if (!jwtProvider.ValidateRefreshToken(refreshToken)) return null;

        var claims = jwtProvider.GetClaims(refreshToken);
        var userId = claims?.FirstOrDefault(claim => claim.Type == JwtRegisteredClaimNames.Sub)?.Value;
        if (!Guid.TryParse(userId, out var id)) return null;

        return userService.GetById(id);
    }
}