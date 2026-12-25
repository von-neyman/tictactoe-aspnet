namespace TicTacToe.Client.Service;

using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TicTacToe.Client.Enum;
using TicTacToe.Client.Model;

/// <summary>Клиент для взаимодействия с API игры.</summary>
public class GameClient
{
    /// <summary>HTTP-клиент для запросов к серверу.</summary>
    private readonly HttpClient http;

    /// <summary>Логгер клиента.</summary>
    private readonly ILogger<GameClient> logger;

    /// <summary>Принимает зависимости через конструктор.</summary>
    /// <param name="http">HTTP-клиент.</param>
    /// <param name="logger">Логгер.</param>
    public GameClient(HttpClient http, ILogger<GameClient> logger)
    {
        this.http = http;
        this.logger = logger;
    }

    /// <summary>Создаёт новую игру на сервере.</summary>
    /// <param name="playerSymbol">Символ игрока.</param>
    /// <param name="difficulty">Сложность (null — игра с человеком).</param>
    /// <returns>Созданная игра или null.</returns>
    public async Task<GameDto?> CreateGameAsync(CellState playerSymbol, int? difficulty)
    {
        var request = new NewGameRequest { PlayerSymbol = playerSymbol, Difficulty = difficulty };
        var response = await SendAsync(HttpMethod.Post, "game/new", request);
        if (response == null || !response.IsSuccessStatusCode) return null;
        return await ReadAsync<GameDto>(response);
    }

    /// <summary>Присоединяет текущего пользователя к игре.</summary>
    /// <param name="gameId">Идентификатор игры.</param>
    /// <returns>true, если присоединение успешно.</returns>
    public async Task<bool> JoinGameAsync(Guid gameId)
    {
        var request = new JoinGameRequest { GameId = gameId };
        var response = await SendAsync(HttpMethod.Post, "game/join", request);
        return response?.IsSuccessStatusCode ?? false;
    }

    /// <summary>Возвращает список доступных игр.</summary>
    /// <returns>Список игр или пустой список.</returns>
    public async Task<List<AvailableGameDto>> GetAvailableGamesAsync()
    {
        var response = await SendAsync(HttpMethod.Get, "game/available");
        if (response == null || !response.IsSuccessStatusCode) return new List<AvailableGameDto>();
        return await ReadAsync<List<AvailableGameDto>>(response) ?? new List<AvailableGameDto>();
    }

    /// <summary>Возвращает список незавершённых игр пользователя.</summary>
    /// <returns>Список игр или пустой список.</returns>
    public async Task<List<GameDto>> GetUserGamesAsync()
    {
        var response = await SendAsync(HttpMethod.Get, "game/my");
        if (response == null || !response.IsSuccessStatusCode) return new List<GameDto>();
        return await ReadAsync<List<GameDto>>(response) ?? new List<GameDto>();
    }

    /// <summary>Возвращает список завершённых игр пользователя.</summary>
    /// <returns>Список игр или пустой список.</returns>
    public async Task<List<GameDto>> GetHistoryAsync()
    {
        var response = await SendAsync(HttpMethod.Get, "game/history");
        if (response == null || !response.IsSuccessStatusCode) return new List<GameDto>();
        return await ReadAsync<List<GameDto>>(response) ?? new List<GameDto>();
    }

    /// <summary>Возвращает таблицу лидеров.</summary>
    /// <param name="count">Количество игроков в таблице.</param>
    /// <returns>Список лучших игроков или пустой список.</returns>
    public async Task<List<LeaderboardEntryDto>> GetLeaderboardAsync(int count)
    {
        var response = await SendAsync(HttpMethod.Get, $"game/leaderboard?count={count}");
        if (response == null || !response.IsSuccessStatusCode) return new List<LeaderboardEntryDto>();
        return await ReadAsync<List<LeaderboardEntryDto>>(response) ?? new List<LeaderboardEntryDto>();
    }

    /// <summary>Делает ход в игре.</summary>
    /// <param name="gameId">Идентификатор игры.</param>
    /// <param name="field">Поле после хода.</param>
    /// <returns>true, если ход успешен.</returns>
    public async Task<bool> MakeMoveAsync(Guid gameId, GameFieldDto field)
    {
        var response = await SendAsync(HttpMethod.Post, $"game/{gameId}/move", field);
        return response?.IsSuccessStatusCode ?? false;
    }

    /// <summary>Возвращает актуальное состояние игры.</summary>
    /// <param name="gameId">Идентификатор игры.</param>
    /// <returns>Игра или null.</returns>
    public async Task<GameDto?> GetGameAsync(Guid gameId)
    {
        var response = await SendAsync(HttpMethod.Get, $"game/{gameId}");
        if (response == null || !response.IsSuccessStatusCode) return null;
        return await ReadAsync<GameDto>(response);
    }

    /// <summary>Отправляет HTTP-запрос к серверу.</summary>
    /// <param name="method">HTTP-метод.</param>
    /// <param name="url">Относительный адрес запроса.</param>
    /// <param name="body">Тело запроса (может отсутствовать).</param>
    /// <returns>Ответ сервера или null, если запрос не удалось отправить.</returns>
    /// <remarks>Заголовок Authorization подставляет AuthHeaderHandler, зарегистрированный в цепочке этого клиента.</remarks>
    private async Task<HttpResponseMessage?> SendAsync(HttpMethod method, string url, object? body = null)
    {
        try
        {
            var request = new HttpRequestMessage(method, url);

            if (body != null) request.Content = JsonContent.Create(body);

            return await http.SendAsync(request);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Не удалось выполнить запрос {Method} {Url}.", method, url);
            return null;
        }
    }

    /// <summary>Читает тело ответа и преобразует его в модель.</summary>
    /// <typeparam name="T">Тип модели.</typeparam>
    /// <param name="response">Ответ сервера.</param>
    /// <returns>Модель или значение по умолчанию, если ответ не удалось разобрать.</returns>
    private async Task<T?> ReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>();
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Не удалось разобрать ответ сервера.");
            return default;
        }
    }
}