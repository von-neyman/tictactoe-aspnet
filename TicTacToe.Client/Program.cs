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

        // Scoped в Blazor WebAssembly означает один экземпляр на всё время жизни приложения в браузере.
        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<ScoreService>();

        builder.Services.AddHttpClient<GameClient>(client => client.BaseAddress = new Uri(serverUrl));
        builder.Services.AddHttpClient<AuthClient>(client => client.BaseAddress = new Uri(serverUrl));

        await builder.Build().RunAsync();
    }
}