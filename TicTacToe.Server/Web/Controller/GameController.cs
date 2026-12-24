namespace TicTacToe.Server.Web.Controller;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.Domain.Model;
using TicTacToe.Server.Domain.Service;
using TicTacToe.Server.Web.Authentication;
using TicTacToe.Server.Web.Mapper;
using TicTacToe.Server.Web.Model;

/// <summary>Контроллер для игры в крестики-нолики.</summary>
[Authorize]
[ApiController]
[Route("game")]
public class GameController : ControllerBase
{
    /// <summary>Сервис игровой логики.</summary>
    private readonly IGameService gameService;

    /// <summary>Сервис пользователей.</summary>
    private readonly IUserService userService;

    /// <summary>Принимает сервисы через конструктор.</summary>
    /// <param name="gameService">Сервис игровой логики.</param>
    /// <param name="userService">Сервис пользователей.</param>
    public GameController(IGameService gameService, IUserService userService)
    {
        this.gameService = gameService;
        this.userService = userService;
    }

    /// <summary>Создаёт новую игру и возвращает её.</summary>
    /// <param name="request">Параметры новой игры: символ и (опционально) сложность.</param>
    [HttpPost("new")]
    public IActionResult NewGame([FromBody] NewGameRequest request)
    {
        var userId = User.GetUserId();
        var game = gameService.NewGame(userId, request.PlayerSymbol, request.Difficulty);
        return Ok(WebMapper.GameToDto(game, GetLogins(game)));
    }

    /// <summary>Присоединяет текущего пользователя к игре.</summary>
    /// <param name="request">Идентификатор игры.</param>
    [HttpPost("join")]
    public IActionResult JoinGame([FromBody] JoinGameRequest request)
    {
        var userId = User.GetUserId();
        var success = gameService.JoinGame(request.GameId, userId);
        if (!success) return BadRequest(new ErrorResponse { Message = "Не удалось присоединиться к игре." });
        return Ok();
    }

    /// <summary>Возвращает список доступных игр (ожидание игроков).</summary>
    [HttpGet("available")]
    public IActionResult GetAvailableGames()
    {
        var userId = User.GetUserId();
        var games = gameService.GetAvailableGames(userId);
        var logins = GetLogins(games);

        var dtos = games.Select(game => WebMapper.GameToAvailableDto(game, logins.GetValueOrDefault(game.CreatorId) ?? "Unknown")).ToList();

        return Ok(dtos);
    }

    /// <summary>Возвращает список незавершённых игр текущего пользователя.</summary>
    [HttpGet("my")]
    public IActionResult GetUserGames()
    {
        var userId = User.GetUserId();
        var games = gameService.GetUserGames(userId);
        var logins = GetLogins(games);

        return Ok(games.Select(game => WebMapper.GameToDto(game, logins)).ToList());
    }

    /// <summary>Возвращает список завершённых игр текущего пользователя.</summary>
    [HttpGet("history")]
    public IActionResult GetFinishedGames()
    {
        var userId = User.GetUserId();
        var games = gameService.GetFinishedGames(userId);
        var logins = GetLogins(games);

        return Ok(games.Select(game => WebMapper.GameToDto(game, logins)).ToList());
    }

    /// <summary>Возвращает таблицу лидеров: первых N игроков по соотношению побед.</summary>
    /// <param name="count">Количество игроков в таблице (от 1 до 100).</param>
    [HttpGet("leaderboard")]
    public IActionResult GetLeaderboard([FromQuery][Required(ErrorMessage = "Количество игроков не передано.")][Range(1, 100, ErrorMessage = "Количество игроков должно быть от 1 до 100.")] int? count)
    {
        var entries = gameService.GetTopPlayers(count!.Value);
        var logins = GetLogins(entries.Select(entry => entry.UserId));

        var dtos = entries.Select(entry => WebMapper.LeaderboardEntryToDto(entry, logins.GetValueOrDefault(entry.UserId) ?? "Unknown")).ToList();

        return Ok(dtos);
    }

    /// <summary>Делает ход игрока и (если нужно) ход компьютера.</summary>
    /// <param name="id">Идентификатор игры.</param>
    /// <param name="field">Состояние поля после хода.</param>
    [HttpPost("{id}/move")]
    public IActionResult MakeMove(Guid id, [FromBody] GameFieldDto field)
    {
        var userId = User.GetUserId();
        var playerField = WebMapper.GameFieldToDomain(field);
        var success = gameService.MakeMove(id, userId, playerField);
        if (!success) return BadRequest(new ErrorResponse { Message = "Некорректный ход." });
        return Ok();
    }

    /// <summary>Возвращает актуальное состояние игры.</summary>
    /// <param name="id">Идентификатор игры.</param>
    [HttpGet("{id}")]
    public IActionResult GetGame(Guid id)
    {
        var game = gameService.GetGame(id);
        if (game == null) return NotFound(new ErrorResponse { Message = "Игра не найдена." });
        return Ok(WebMapper.GameToDto(game, GetLogins(game)));
    }

    /// <summary>Собирает логины участников и создателей переданных игр одним запросом к хранилищу.</summary>
    /// <param name="games">Игры, для которых нужны логины.</param>
    /// <returns>Словарь «UUID пользователя — логин».</returns>
    private Dictionary<Guid, string> GetLogins(IEnumerable<Game> games)
    {
        var ids = new HashSet<Guid>();
        foreach (var game in games)
        {
            ids.Add(game.CreatorId);
            if (game.PlayerXId.HasValue) ids.Add(game.PlayerXId.Value);
            if (game.PlayerOId.HasValue) ids.Add(game.PlayerOId.Value);
        }

        return GetLogins(ids);
    }

    /// <summary>Собирает логины пользователей по их идентификаторам одним запросом к хранилищу.</summary>
    /// <param name="ids">Идентификаторы пользователей.</param>
    /// <returns>Словарь «UUID пользователя — логин».</returns>
    private Dictionary<Guid, string> GetLogins(IEnumerable<Guid> ids) => userService.GetLoginsByIds(ids);

    /// <summary>Собирает логины участников и создателя одной игры одним запросом к хранилищу.</summary>
    /// <param name="game">Игра, для которой нужны логины.</param>
    /// <returns>Словарь «UUID пользователя — логин».</returns>
    private Dictionary<Guid, string> GetLogins(Game game) => GetLogins(new[] { game });
}