using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TicTacToe.Client.Service;

namespace TicTacToe.Client;

/// <summary>Точка входа клиентского приложения.</summary>
public class Program
{
    /// <summary>Регистрирует сервисы и запускает Blazor-приложение в браузере.</summary>
    /// <param name="args">Аргументы командной строки.</param>
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        // В Docker конфигурация пустая, и адрес берётся из BaseAddress: клиент и сервер за одним прокси.
        var serverUrl = builder.Configuration["ServerUrl"] ?? builder.HostEnvironment.BaseAddress;

        // Сессия одна на всё приложение. Singleton, а не Scoped: обработчик HTTP-сообщений создаётся в собственной области видимости контейнера, и в ней Scoped-сервис был бы другим экземпляром.
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddScoped<ScoreService>();
        builder.Services.AddTransient<AuthHeaderHandler>();

        builder.Services.AddHttpClient<GameClient>(client => client.BaseAddress = new Uri(serverUrl)).AddHttpMessageHandler<AuthHeaderHandler>();
        builder.Services.AddHttpClient<AuthClient>(client => client.BaseAddress = new Uri(serverUrl));

        // Клиент без обработчика: через него идут запросы обновления токенов, иначе обработчик перехватил бы их снова и получился бы бесконечный цикл.
        builder.Services.AddHttpClient(AuthHeaderHandler.RefreshClientName, client => client.BaseAddress = new Uri(serverUrl));

        var host = builder.Build();

        // Сессия читается из sessionStorage до первого рендера: иначе первая же страница увидит пустого пользователя и отправит его на экран входа.
        await host.Services.GetRequiredService<AuthService>().InitializeAsync();

        await host.RunAsync();
    }
}