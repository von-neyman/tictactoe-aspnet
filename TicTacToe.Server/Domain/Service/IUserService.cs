namespace TicTacToe.Server.Domain.Service;

using TicTacToe.Server.Domain.Model;

/// <summary>Сервис для работы с пользователями.</summary>
public interface IUserService
{
    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    /// <returns>true, если регистрация успешна; false, если логин занят.</returns>
    bool Register(SignUpRequest request);

    /// <summary>Проверяет пару логин/пароль и возвращает пользователя.</summary>
    /// <param name="login">Логин пользователя.</param>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <returns>Доменная модель пользователя либо null, если логин не найден или пароль неверен.</returns>
    User? ValidateCredentials(string login, string password);

    /// <summary>Возвращает пользователя по идентификатору или null.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <returns>Доменная модель пользователя или null.</returns>
    User? GetById(Guid id);

    /// <summary>Возвращает логины пользователей по их идентификаторам одним запросом.</summary>
    /// <param name="ids">Идентификаторы пользователей.</param>
    /// <returns>Словарь «UUID пользователя — логин» для найденных пользователей.</returns>
    Dictionary<Guid, string> GetLoginsByIds(IEnumerable<Guid> ids);
}