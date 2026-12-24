namespace TicTacToe.Server.Datasource.Service;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TicTacToe.Server.Datasource.Repository;
using TicTacToe.Server.Domain.Model;
using TicTacToe.Server.Domain.Service;

/// <summary>Реализация сервиса пользователей с хешированием паролей.</summary>
internal class UserService : IUserService
{
    /// <summary>Репозиторий для работы с пользователями.</summary>
    private readonly IUserRepository repository;

    /// <summary>Хешер паролей.</summary>
    private readonly PasswordHasher<User> passwordHasher;

    /// <summary>Принимает репозиторий через конструктор.</summary>
    /// <param name="repository">Репозиторий пользователей.</param>
    public UserService(IUserRepository repository)
    {
        this.repository = repository;
        this.passwordHasher = new PasswordHasher<User>();
    }

    /// <summary>Регистрирует нового пользователя.</summary>
    /// <param name="request">Логин и пароль.</param>
    /// <returns>true, если регистрация успешна; false, если логин занят.</returns>
    public bool Register(SignUpRequest request)
    {
        if (repository.GetByLogin(request.Login) != null) return false;

        var userForHashing = new User
        {
            Id = Guid.NewGuid(),
            Login = request.Login,
            PasswordHash = string.Empty
        };

        var user = new User
        {
            Id = userForHashing.Id,
            Login = userForHashing.Login,
            PasswordHash = passwordHasher.HashPassword(userForHashing, request.Password)
        };

        try
        {
            repository.Add(user);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Между проверкой выше и вставкой параллельный запрос успел создать пользователя с тем же логином.
            return false;
        }
    }

    /// <summary>Проверяет пару логин/пароль и возвращает пользователя.</summary>
    /// <param name="login">Логин пользователя.</param>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <returns>Доменная модель пользователя либо null, если логин не найден или пароль неверен.</returns>
    public User? ValidateCredentials(string login, string password)
    {
        var user = repository.GetByLogin(login);
        if (user == null) return null;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;

        return user;
    }

    /// <summary>Возвращает пользователя по идентификатору или null.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <returns>Доменная модель пользователя или null.</returns>
    public User? GetById(Guid id) => repository.GetById(id);

    /// <summary>Возвращает логины пользователей по их идентификаторам одним запросом.</summary>
    /// <param name="ids">Идентификаторы пользователей.</param>
    /// <returns>Словарь «UUID пользователя — логин» для найденных пользователей.</returns>
    public Dictionary<Guid, string> GetLoginsByIds(IEnumerable<Guid> ids) => repository.GetLoginsByIds(ids);
}