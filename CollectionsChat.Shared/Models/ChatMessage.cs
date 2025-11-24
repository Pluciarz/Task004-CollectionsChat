namespace CollectionsChat.Shared.Models
{
    /// <summary>
    /// Reprezentuje pojedynczą wiadomość czatu przechowywaną i przesyłaną w aplikacji.
    /// </summary>
    public class ChatMessage
    {
        /// <summary>
        /// Identyfikator wiadomości generowany po stronie serwera.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Pełne imię i nazwisko autora zaczerpnięte z tokenu JWT.
        /// </summary>
        public string AuthorName { get; set; }

        /// <summary>
        /// Treść wiadomości w formacie HTML pochodząca z edytora WYSIWYG.
        /// </summary>
        public string TextHtml { get; set; }

        /// <summary>
        /// Opcjonalny obrazek zakodowany w base64 (np. PNG lub JPEG) dołączony do wiadomości.
        /// </summary>
        public string? ImageBase64 { get; set; }

        /// <summary>
        /// Czas utworzenia wiadomości (UTC).
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Konstruktor bezparametrowy wymagany przez serializatory.
        /// </summary>
        public ChatMessage()
        {
            Id = Guid.NewGuid().ToString();
            AuthorName = string.Empty;
            TextHtml = string.Empty;
            Timestamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Pomocniczy konstruktor ułatwiający szybkie tworzenie wiadomości.
        /// </summary>
        public ChatMessage(string authorName, string textHtml, string? imageBase64, DateTime timestamp)
        {
            Id = Guid.NewGuid().ToString();
            AuthorName = authorName;
            TextHtml = textHtml;
            ImageBase64 = imageBase64;
            Timestamp = timestamp;
        }
    }
}
