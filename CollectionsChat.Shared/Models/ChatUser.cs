namespace CollectionsChat.Shared.Models
{
    /// <summary>
    /// Reprezentuje użytkownika aktywnego w czacie wraz ze stanem wyciszenia.
    /// </summary>
    public class ChatUser
    {
        /// <summary>
        /// Identyfikator połączenia SignalR przypisany użytkownikowi.
        /// </summary>
        public string ConnectionId { get; set; }

        /// <summary>
        /// Pełne imię i nazwisko pobrane z tokenu JWT.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Flaga określająca, czy użytkownik jest aktualnie wyciszony.
        /// </summary>
        public bool IsMuted { get; set; }

        /// <summary>
        /// Czas ostatniej aktywności użytkownika w czacie.
        /// </summary>
        public DateTime LastSeen { get; set; }

        /// <summary>
        /// Konstruktor bezparametrowy wspierający serializację.
        /// </summary>
        public ChatUser()
        {
            ConnectionId = string.Empty;
            Name = string.Empty;
            LastSeen = DateTime.UtcNow;
        }

        /// <summary>
        /// Konstruktor ułatwiający tworzenie obiektu z kluczowymi danymi.
        /// </summary>
        public ChatUser(string connectionId, string name, bool isMuted, DateTime lastSeen)
        {
            ConnectionId = connectionId;
            Name = name;
            IsMuted = isMuted;
            LastSeen = lastSeen;
        }
    }
}
