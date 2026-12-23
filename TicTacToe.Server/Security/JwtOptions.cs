namespace TicTacToe.Server.Security;

/// <summary>Настройки выпуска и проверки JWT-токенов.</summary>
/// <remarks>
/// Читаются из секции <see cref="SectionName"/> конфигурации приложения.
/// Ключ подписи в appsettings.json не хранится: локально он задаётся пользовательскими
/// секретами, в Docker — переменной окружения <c>Jwt__Key</c>.
/// </remarks>
public class JwtOptions
{
    /// <summary>Имя секции конфигурации, из которой читаются настройки JWT.</summary>
    public const string SectionName = "Jwt";

    /// <summary>Секретный ключ, которым подписываются и проверяются токены.</summary>
    public string Key { get; init; } = null!;

    /// <summary>Издатель токена: кто его выпустил.</summary>
    public string Issuer { get; init; } = null!;

    /// <summary>Аудитория токена: для кого он предназначен.</summary>
    public string Audience { get; init; } = null!;

    /// <summary>Срок жизни access-токена в минутах.</summary>
    public int AccessTokenLifetime { get; init; }

    /// <summary>Срок жизни refresh-токена в минутах.</summary>
    public int RefreshTokenLifetime { get; init; }
}