namespace CollectionsChat.Client.Services
{
    /// <summary>
    /// Model powiadomienia prezentowanego w UI.
    /// </summary>
    public class NotificationMessage
    {
        public string Title { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
        public string Severity { get; init; } = "info";
    }
}
