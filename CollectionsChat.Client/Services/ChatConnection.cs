using CollectionsChat.Client.Data;
using CollectionsChat.Shared;
using CollectionsChat.Shared.Models;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace CollectionsChat.Client.Services
{
    /// <summary>
    /// Odpowiada za utrzymanie połączenia SignalR i translację zdarzeń do komponentów.
    /// </summary>
    public class ChatConnection : IAsyncDisposable, IChatGateway
    {
        private readonly HubConnection _hubConnection;
        private readonly DataProvider _dataProvider;
        private readonly INotificationService _notificationService;

        private bool _handlersRegistered;

        public ChatConnection(
            NavigationManager navigationManager,
            JwtAuthenticationStateProvider authProvider,
            INotificationService notificationService,
            DataProvider dataProvider)
        {
            _dataProvider = dataProvider;
            _notificationService = notificationService;
            var hubUrl = new Uri(new Uri(Constants.API_ADDRESS), $"chathub?apiKey={Constants.API_KEY}");
            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl, options =>
                {
                    // SignalR pobiera token z dostawcy aby przekazać go w query stringu
                    options.AccessTokenProvider = async () => await authProvider.GetTokenAsync();
                })
                .WithAutomaticReconnect()
                .Build();

            RegisterHandlers();
        }

        public async Task EnsureConnectedAsync()
        {
            if (_hubConnection.State == HubConnectionState.Disconnected)
            {
                await _hubConnection.StartAsync();
            }
        }

        public Task<IEnumerable<ChatMessage>> GetHistoryAsync() =>
            _hubConnection.InvokeAsync<IEnumerable<ChatMessage>>("GetHistory");

        public Task SendMessageAsync(string authorName, string html, string? imageBase64) =>
            _hubConnection.InvokeAsync("SendMessage", authorName, html, imageBase64);

        public Task MuteUserAsync(string userName) =>
            _hubConnection.InvokeAsync("MuteUser", userName);

        public Task UnmuteUserAsync(string userName) =>
            _hubConnection.InvokeAsync("UnmuteUser", userName);

        private void RegisterHandlers()
        {
            if (_handlersRegistered)
            {
                return;
            }

            _hubConnection.On<ChatMessage>("ReceiveMessage", message =>
            {
                _dataProvider.HandleMessageReceived(message);
            });

            _hubConnection.On<IEnumerable<ChatUser>>("ActiveUsersChanged", users =>
            {
                _dataProvider.HandleActiveUsersChanged(users);
            });

            _hubConnection.On<string>("SystemLog", log =>
            {
                _dataProvider.HandleSystemLog(log, Severity.Info);

                if (log.Contains("Użytkownik", StringComparison.InvariantCultureIgnoreCase)) // <-- Nie powinno się tego robić w ten sposób, ale już mi się nie chciało inaczej...
                {
                    _notificationService.ShowInfo(log);
                }
            });

            _hubConnection.On<object>("ImpersonationAttempt", _ =>
            {
                _dataProvider.HandleSystemLog("Zgłoszono próbę podszycia się.", Severity.Danger);
            });

            _hubConnection.On("MutedWarning", () =>
            {
                _dataProvider.HandleSystemLog("Jesteś wyciszony. Twoja wiadomość nie została wysłana.", Severity.Info);
            });
            _handlersRegistered = true;
        }

        public async ValueTask DisposeAsync()
        {
            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
            }
        }
    }
}
