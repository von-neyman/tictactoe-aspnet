namespace TicTacToe.Client.Service;

using System.Text;
using System.Text.Json;

/// <summary>Чтение данных из строки JWT-токена без проверки подписи.</summary>
/// <remarks>Подпись проверяет сервер; клиенту достаточно знать срок действия собственного токена.</remarks>
internal static class TokenPayload
{
    /// <summary>Имя поля с моментом истечения срока действия в payload токена.</summary>
    private const string ExpirationClaim = "exp";

    /// <summary>Возвращает момент истечения срока действия токена в UTC.</summary>
    /// <param name="token">Строка JWT-токена.</param>
    /// <returns>Момент истечения либо null, если срок не указан или токен не удалось разобрать.</returns>
    internal static DateTime? GetExpiresAt(string token)
    {
        var encoded = GetPayloadSegment(token);
        if (encoded == null) return null;

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(ExpirationClaim, out var expiration)) return null;
            if (!expiration.TryGetInt64(out var seconds)) return null;

            return DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Извлекает среднюю часть токена и приводит её к обычному base64.</summary>
    /// <param name="token">Строка JWT-токена.</param>
    /// <returns>Строка base64 с дополнением либо null, если токен состоит не из трёх частей.</returns>
    private static string? GetPayloadSegment(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3) return null;

        var encoded = parts[1].Replace('-', '+').Replace('_', '/');
        encoded += new string('=', (4 - encoded.Length % 4) % 4);

        return encoded;
    }
}