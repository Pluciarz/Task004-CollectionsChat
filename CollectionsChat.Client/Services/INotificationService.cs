namespace CollectionsChat.Client.Services
{
    /// <summary>
    /// Prosty serwis emitujący zdarzenia o nowych powiadomieniach w UI.
    /// </summary>
    public interface INotificationService
    {
        event Action<NotificationMessage>? NotificationReceived;

        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowInfo(string message);
    }
}
