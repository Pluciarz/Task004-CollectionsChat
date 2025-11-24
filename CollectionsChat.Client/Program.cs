using CollectionsChat.Client.Services;
using CollectionsChat.Shared;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace CollectionsChat.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // HttpClient wskazuje na adres serwera API
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(Constants.API_ADDRESS) });

            builder.Services.AddScoped<JwtAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());
            builder.Services.AddAuthorizationCore();
            builder.Services.AddSingleton<INotificationService, NotificationService>();
            builder.Services.AddScoped<ChatConnection>();
            builder.Services.AddScoped<DataProvider>();

            await builder.Build().RunAsync();
        }
    }
}
