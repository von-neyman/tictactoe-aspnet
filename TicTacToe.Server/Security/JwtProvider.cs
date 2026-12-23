namespace TicTacToe.Server.Security;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TicTacToe.Server.Domain.Model;

/// <summary>Выпуск и проверка JWT-токенов средствами System.IdentityModel.Tokens.Jwt.</summary>
public class JwtProvider : IJwtProvider
{
    /// <summary>Имя claim'а с идентификатором пользователя.</summary>
    private const string UserIdClaim = JwtRegisteredClaimNames.Sub;

    /// <summary>Имя claim'а с назначением токена.</summary>
    private const string TokenTypeClaim = "token_type";

    /// <summary>Назначение access-токена.</summary>
    private const string AccessTokenType = "access";

    /// <summary>Назначение refresh-токена.</summary>
    private const string RefreshTokenType = "refresh";

    /// <summary>Настройки выпуска и проверки токенов.</summary>
    private readonly JwtOptions options;

    /// <summary>Ключ подписи и проверки подписи.</summary>
    private readonly SymmetricSecurityKey signingKey;

    /// <summary>Обработчик токенов: запись, чтение и проверка.</summary>
    private readonly JwtSecurityTokenHandler handler;

    /// <summary>Принимает настройки JWT через конструктор.</summary>
    /// <param name="options">Настройки JWT.</param>
    public JwtProvider(IOptions<JwtOptions> options)
    {
        this.options = options.Value;
        signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.options.Key));
        handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
    }

    /// <summary>Выпускает access-токен для пользователя.</summary>
    /// <param name="user">Пользователь, для которого выпускается токен.</param>
    /// <returns>Строка токена.</returns>
    public string GenerateAccessToken(User user) => GenerateToken(user, AccessTokenType, options.AccessTokenLifetime);

    /// <summary>Выпускает refresh-токен для пользователя.</summary>
    /// <param name="user">Пользователь, для которого выпускается токен.</param>
    /// <returns>Строка токена.</returns>
    public string GenerateRefreshToken(User user) => GenerateToken(user, RefreshTokenType, options.RefreshTokenLifetime);

    /// <summary>Проверяет access-токен.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>true, если токен подлинный, не истёк и выпущен как access-токен.</returns>
    public bool ValidateAccessToken(string token) => Validate(token, AccessTokenType) != null;

    /// <summary>Проверяет refresh-токен.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>true, если токен подлинный, не истёк и выпущен как refresh-токен.</returns>
    public bool ValidateRefreshToken(string token) => Validate(token, RefreshTokenType) != null;

    /// <summary>Возвращает claims из подлинного токена.</summary>
    /// <param name="token">Строка токена.</param>
    /// <returns>Список claims либо null, если токен не прошёл проверку подписи и срока.</returns>
    public IReadOnlyList<Claim>? GetClaims(string token) => Validate(token, null)?.Claims.ToList();

    /// <summary>Собирает и подписывает токен указанного назначения.</summary>
    /// <param name="user">Пользователь, для которого выпускается токен.</param>
    /// <param name="tokenType">Назначение токена: access или refresh.</param>
    /// <param name="lifetimeMinutes">Срок жизни токена в минутах.</param>
    /// <returns>Строка токена.</returns>
    private string GenerateToken(User user, string tokenType, int lifetimeMinutes)
    {
        var claims = new[]
        {
            new Claim(UserIdClaim, user.Id.ToString()),
            new Claim(TokenTypeClaim, tokenType)
        };

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(lifetimeMinutes),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return handler.WriteToken(token);
    }

    /// <summary>Проверяет подпись, срок, издателя, аудиторию и (если задано) назначение токена.</summary>
    /// <param name="token">Строка токена.</param>
    /// <param name="expectedTokenType">Ожидаемое назначение токена либо null, если назначение не проверяется.</param>
    /// <returns>Principal с claims токена либо null, если проверка не пройдена.</returns>
    private ClaimsPrincipal? Validate(string token, string? expectedTokenType)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            var principal = handler.ValidateToken(token, parameters, out _);

            if (expectedTokenType == null) return principal;

            var tokenType = principal.FindFirst(TokenTypeClaim)?.Value;
            return tokenType == expectedTokenType ? principal : null;
        }
        catch (SecurityTokenException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}