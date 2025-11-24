using CollectionsChat.Client.Services;

using Microsoft.AspNetCore.Components;

namespace CollectionsChat.Client.Components
{
    public partial class NotificationContainer : ComponentBase, IDisposable
    {
        private readonly List<NotificationMessage> notifications = new();

        [Inject]
        private INotificationService NotificationService { get; set; } = default!;

        protected override void OnInitialized()
        {
            // subskrybujemy zdarzenia, aby pokazywać toasty w rogu ekranu
            NotificationService.NotificationReceived += OnNotificationReceived;
        }

        private void OnNotificationReceived(NotificationMessage message)
        {
            notifications.Add(message);
            StateHasChanged();

            _ = Task.Run(async () =>
            {
                await Task.Delay(4000);
                notifications.Remove(message);
                await InvokeAsync(StateHasChanged);
            });
        }

        public void Dispose()
        {
            NotificationService.NotificationReceived -= OnNotificationReceived;
        }
    }
}
