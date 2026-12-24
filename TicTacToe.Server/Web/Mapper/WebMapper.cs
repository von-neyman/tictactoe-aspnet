namespace TicTacToe.Server.Web.Mapper;

using TicTacToe.Server.Domain.Enum;
using TicTacToe.Server.Domain.Model;
using TicTacToe.Server.Web.Model;

/// <summary>Преобразование моделей между слоями Web и Domain.</summary>
internal static class WebMapper
{
    /// <summary>Преобразует модель поля из веб-слоя в доменную.</summary>
    /// <param name="dto">Модель поля от клиента.</param>
    /// <returns>Доменная модель поля.</returns>
    internal static GameField GameFieldToDomain(GameFieldDto dto)
    {
        return GameField.FromCells(dto.Cells);
    }

    /// <summary>Преобразует доменную модель поля в модель веб-слоя.</summary>
    /// <param name="domain">Доменная модель поля.</param>
    /// <returns>Модель поля для клиента.</returns>
    internal static GameFieldDto GameFieldToDto(GameField domain)
    {
        var cells = new CellState[GameField.Size][];
        for (int i = 0; i < GameField.Size; i++)
        {
            cells[i] = new CellState[GameField.Size];
            for (int j = 0; j < GameField.Size; j++)
                cells[i][j] = domain[i, j];
        }
        return new GameFieldDto { Cells = cells };
    }

    /// <summary>Преобразует доменную модель игры в модель веб-слоя.</summary>
    /// <param name="domain">Доменная модель игры.</param>
    /// <param name="logins">Словарь «UUID пользователя — логин» для участников игры.</param>
    /// <returns>Модель игры для клиента.</returns>
    internal static GameDto GameToDto(Game domain, IReadOnlyDictionary<Guid, string> logins)
    {
        return new GameDto
        {
            Id = domain.Id,
            CreatorId = domain.CreatorId,
            Field = GameFieldToDto(domain.Field),
            PlayerXType = domain.PlayerXType,
            PlayerXId = domain.PlayerXId,
            PlayerXLogin = domain.PlayerXId != null ? logins.GetValueOrDefault(domain.PlayerXId.Value) : null,
            PlayerOType = domain.PlayerOType,
            PlayerOId = domain.PlayerOId,
            PlayerOLogin = domain.PlayerOId != null ? logins.GetValueOrDefault(domain.PlayerOId.Value) : null,
            Difficulty = domain.Difficulty,
            State = domain.State,
            CurrentTurnPlayerId = domain.CurrentTurnPlayerId,
            WinnerPlayerId = domain.WinnerPlayerId,
            CreatedAt = domain.CreatedAt,
            LastMoveAt = domain.LastMoveAt,
            MoveCount = domain.MoveCount
        };
    }

    /// <summary>Преобразует доменную модель игры в модель доступной игры для списка.</summary>
    /// <param name="domain">Доменная модель игры.</param>
    /// <param name="creatorLogin">Логин создателя игры.</param>
    /// <returns>Модель доступной игры.</returns>
    internal static AvailableGameDto GameToAvailableDto(Game domain, string creatorLogin)
    {
        var creatorSymbol = domain.PlayerXId == domain.CreatorId ? CellState.X : CellState.O;
        return new AvailableGameDto
        {
            Id = domain.Id,
            CreatorLogin = creatorLogin,
            CreatorSymbol = creatorSymbol,
            CreatedAt = domain.CreatedAt
        };
    }

    /// <summary>Преобразует доменную модель пользователя в модель веб-слоя.</summary>
    /// <param name="domain">Доменная модель пользователя.</param>
    /// <returns>Модель пользователя для клиента.</returns>
    internal static UserDto UserToDto(User domain)
    {
        return new UserDto
        {
            Id = domain.Id,
            Login = domain.Login
        };
    }

    /// <summary>Преобразует доменную запись таблицы лидеров в модель веб-слоя.</summary>
    /// <param name="domain">Доменная запись таблицы лидеров.</param>
    /// <param name="login">Логин игрока.</param>
    /// <returns>Строка таблицы лидеров для клиента.</returns>
    internal static LeaderboardEntryDto LeaderboardEntryToDto(LeaderboardEntry domain, string login)
    {
        return new LeaderboardEntryDto
        {
            UserId = domain.UserId,
            Login = login,
            WinRatio = domain.WinRatio,
            Wins = domain.Wins,
            Losses = domain.Losses,
            Draws = domain.Draws
        };
    }

    /// <summary>Преобразует Web-модель SignUpRequest в доменную.</summary>
    /// <param name="request">Модель запроса на регистрацию от клиента.</param>
    /// <returns>Доменная модель запроса на регистрацию.</returns>
    internal static Domain.Model.SignUpRequest SignUpRequestToDomain(Web.Model.SignUpRequest request)
    {
        return new Domain.Model.SignUpRequest
        {
            Login = request.Login,
            Password = request.Password
        };
    }

    /// <summary>Преобразует Web-модель JwtRequest в доменную.</summary>
    /// <param name="request">Модель запроса входа от клиента.</param>
    /// <returns>Доменная модель запроса входа.</returns>
    internal static Domain.Model.JwtRequest JwtRequestToDomain(Web.Model.JwtRequest request)
    {
        return new Domain.Model.JwtRequest
        {
            Login = request.Login,
            Password = request.Password
        };
    }

    /// <summary>Преобразует доменную модель JwtResponse в модель веб-слоя.</summary>
    /// <param name="domain">Доменная модель ответа с токенами.</param>
    /// <returns>Модель ответа с токенами для клиента.</returns>
    internal static Web.Model.JwtResponse JwtResponseToDto(Domain.Model.JwtResponse domain)
    {
        return new Web.Model.JwtResponse
        {
            Type = domain.Type,
            AccessToken = domain.AccessToken,
            RefreshToken = domain.RefreshToken
        };
    }
}