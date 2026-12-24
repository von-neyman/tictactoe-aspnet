namespace TicTacToe.Server.Web.Controller;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.Domain.Service;
using TicTacToe.Server.Web.Authentication;
using TicTacToe.Server.Web.Mapper;
using TicTacToe.Server.Web.Model;

/// <summary>Контроллер регистрации и авторизации.</summary>
[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    /// <summary>Сервис аутентификации.</summary>
    private readonly IAuthService authService;

    /// <summary>Принимает сервис аутентификации через конструктор.</summary>
    /// <param name="authService">Сервис аутентификации.</param>
    public AuthController(IAuthService authService)
    {
        this.authService = authService;
    }

    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    [HttpPost("signup")]
    [AllowAnonymous]
    public IActionResult SignUp([FromBody] Web.Model.SignUpRequest request)
    {
        var domainRequest = WebMapper.SignUpRequestToDomain(request);
        var success = authService.Register(domainRequest);
        if (!success) return BadRequest(new ErrorResponse { Message = "Логин уже занят." });

        return Ok();
    }

    /// <summary>Проверяет логин и пароль и возвращает пару токенов.</summary>
    /// <param name="request">Логин и пароль.</param>
    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] Web.Model.JwtRequest request)
    {
        var response = authService.Authenticate(WebMapper.JwtRequestToDomain(request));
        if (response == null) return Unauthorized(new ErrorResponse { Message = "Неверный логин или пароль." });

        return Ok(WebMapper.JwtResponseToDto(response));
    }

    /// <summary>Выдаёт новый access-токен по действующему refresh-токену.</summary>
    /// <param name="request">Refresh-токен.</param>
    [HttpPost("access-token")]
    [AllowAnonymous]
    public IActionResult RenewAccessToken([FromBody] RefreshJwtRequest request)
    {
        var response = authService.RenewAccessToken(request.RefreshToken);
        if (response == null) return Unauthorized(new ErrorResponse { Message = "Недействительный токен обновления." });

        return Ok(WebMapper.JwtResponseToDto(response));
    }

    /// <summary>Выдаёт новую пару токенов по действующему refresh-токену.</summary>
    /// <param name="request">Refresh-токен.</param>
    [HttpPost("refresh-token")]
    [Authorize]
    public IActionResult RenewRefreshToken([FromBody] RefreshJwtRequest request)
    {
        var response = authService.RenewRefreshToken(request.RefreshToken, User.GetUserId());
        if (response == null) return Unauthorized(new ErrorResponse { Message = "Недействительный токен обновления." });

        return Ok(WebMapper.JwtResponseToDto(response));
    }
}