namespace TicTacToe.Client.Service;

using System.Text.Json;
using Microsoft.JSInterop;
using TicTacToe.Client.Model;

/// <summary>Сервис сессии: хранит токены и сведения о пользователе и сохраняет их в sessionStorage вкладки.</summary>
public class AuthService
{
    /// <summary>Ключ, под которым сессия хранится в sessionStorage браузера.</summary>
    private const string StorageKey = "tictactoe.session";

    /// <summary>Интерфейс взаимодействия с JavaScript.</summary>
    private readonly IJSRuntime js;

    /// <summary>Логин текущего пользователя (null, если не аутентифицирован).</summary>
    public string? Login { get; private set; }

    /// <summary>UUID текущего пользователя (null, если не аутентифицирован).</summary>
    public Guid? UserId { get; private set; }

    /// <summary>Access-токен текущей сессии (null, если не аутентифицирован).</summary>
    public string? AccessToken { get; private set; }

    /// <summary>Refresh-токен текущей сессии (null, если не аутентифицирован).</summary>
    public string? RefreshToken { get; private set; }

    /// <summary>Признак того, что пользователь аутентифицирован.</summary>
    public bool IsAuthenticated => AccessToken != null && RefreshToken != null && Login != null;

    /// <summary>Событие, возникающее, когда сессия истекла и пользователя нужно увести на экран входа.</summary>
    public event EventHandler? SessionExpired;

    /// <summary>Принимает интерфейс взаимодействия с JavaScript через конструктор.</summary>
    /// <param name="js">Интерфейс взаимодействия с JavaScript.</param>
    public AuthService(IJSRuntime js)
    {
        this.js = js;
    }

    /// <summary>Загружает сохранённую сессию из sessionStorage при запуске приложения.</summary>
    public async Task InitializeAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);
            if (string.IsNullOrEmpty(json)) return;

            var session = JsonSerializer.Deserialize<StoredSession>(json);
            if (session == null) return;

            AccessToken = session.AccessToken;
            RefreshToken = session.RefreshToken;
            Login = session.Login;
            UserId = session.UserId;
        }
        catch (JsonException)
        {
            // Повреждённая запись в хранилище не должна мешать работе: считаем, что сессии нет.
        }
    }

    /// <summary>Устанавливает сессию после входа и записывает её в sessionStorage.</summary>
    /// <param name="tokens">Пара токенов, полученная от сервера.</param>
    /// <param name="login">Логин пользователя.</param>
    /// <param name="userId">UUID пользователя.</param>
    public async Task SetSessionAsync(JwtResponse tokens, string login, Guid userId)
    {
        AccessToken = tokens.AccessToken;
        RefreshToken = tokens.RefreshToken;
        Login = login;
        UserId = userId;

        await SaveAsync();
    }

    /// <summary>Обновляет токены сессии и записывает их в sessionStorage.</summary>
    /// <param name="tokens">Новая пара токенов.</param>
    public async Task UpdateTokensAsync(JwtResponse tokens)
    {
        AccessToken = tokens.AccessToken;
        RefreshToken = tokens.RefreshToken;

        await SaveAsync();
    }

    /// <summary>Очищает сессию и удаляет её из sessionStorage.</summary>
    public async Task ClearAsync()
    {
        AccessToken = null;
        RefreshToken = null;
        Login = null;
        UserId = null;

        await js.InvokeVoidAsync("sessionStorage.removeItem", StorageKey);
    }

    /// <summary>Очищает сессию и сообщает подписчикам, что она истекла.</summary>
    /// <remarks>Используется, когда продлить токены не удалось: пользователя нужно увести на экран входа.</remarks>
    public async Task ExpireAsync()
    {
        await ClearAsync();

        SessionExpired?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Записывает текущую сессию в sessionStorage.</summary>
    private async Task SaveAsync()
    {
        var session = new StoredSession
        {
            AccessToken = AccessToken,
            RefreshToken = RefreshToken,
            Login = Login,
            UserId = UserId
        };

        await js.InvokeVoidAsync("sessionStorage.setItem", StorageKey, JsonSerializer.Serialize(session));
    }

    /// <summary>Запись сессии в sessionStorage: токены и сведения о пользователе одним объектом.</summary>
    private class StoredSession
    {
        /// <summary>Access-токен.</summary>
        public string? AccessToken { get; set; }

        /// <summary>Refresh-токен.</summary>
        public string? RefreshToken { get; set; }

        /// <summary>Логин пользователя.</summary>
        public string? Login { get; set; }

        /// <summary>UUID пользователя.</summary>
        public Guid? UserId { get; set; }
    }
}