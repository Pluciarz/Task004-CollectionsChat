namespace CollectionsChat.Shared.Models
{
    /// <summary>
    /// Reprezentuje dane logowania przesyłane z klienta do API.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Login użytkownika.
        /// </summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Hasło użytkownika.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
