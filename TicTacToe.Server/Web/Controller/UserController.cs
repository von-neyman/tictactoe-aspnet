namespace TicTacToe.Server.Web.Controller;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.Domain.Service;
using TicTacToe.Server.Web.Authentication;
using TicTacToe.Server.Web.Mapper;
using TicTacToe.Server.Web.Model;

/// <summary>Контроллер для получения информации о пользователе.</summary>
[Authorize]
[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    /// <summary>Сервис пользователей.</summary>
    private readonly IUserService userService;

    /// <summary>Принимает сервис пользователей через конструктор.</summary>
    /// <param name="userService">Сервис пользователей.</param>
    public UserController(IUserService userService)
    {
        this.userService = userService;
    }

    /// <summary>Возвращает информацию о пользователе по UUID.</summary>
    /// <param name="id">UUID пользователя.</param>
    [HttpGet("{id}")]
    public IActionResult GetUser(Guid id)
    {
        var user = userService.GetById(id);
        if (user == null) return NotFound(new ErrorResponse { Message = "Пользователь не найден." });

        return Ok(WebMapper.UserToDto(user));
    }

    /// <summary>Возвращает информацию о текущем пользователе по access-токену.</summary>
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var user = userService.GetById(User.GetUserId());
        if (user == null) return NotFound(new ErrorResponse { Message = "Пользователь не найден." });

        return Ok(WebMapper.UserToDto(user));
    }
}