using CollectionsChat.Client.Data;

namespace CollectionsChat.Client.Services
{
    /// <summary>
    /// Implementacja prostego systemu powiadomień toastowych dla komponentów.
    /// </summary>
    public class NotificationService : INotificationService
    {
        public event Action<NotificationMessage>? NotificationReceived;

        public void ShowSuccess(string message) =>
            NotificationReceived?.Invoke(new NotificationMessage
            {
                Title = "Sukces",
                Content = message,
                Severity = Severity.Success.ToString().ToLower()
            });

        public void ShowError(string message) =>
            NotificationReceived?.Invoke(new NotificationMessage
            {
                Title = "Błąd",
                Content = message,
                Severity = Severity.Danger.ToString().ToLower()
            });

        public void ShowInfo(string message) =>
            NotificationReceived?.Invoke(new NotificationMessage
            {
                Title = "Informacja",
                Content = message,
                Severity = Severity.Info.ToString().ToLower()
            });
    }
}
