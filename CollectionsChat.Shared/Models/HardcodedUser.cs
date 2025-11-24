namespace CollectionsChat.Shared.Models
{
    /// <summary>
    /// Prosty model użytkownika do przechowywania danych logowania w pamięci.
    /// </summary>
    public class HardcodedUser
    {
        /// <summary>
        /// Nazwa użytkownika wykorzystywana do logowania.
        /// </summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Hasło użytkownika wykorzystywane wyłącznie w środowisku demo.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Pełne imię i nazwisko używane do prezentacji w czacie.
        /// </summary>
        public string FullName { get; set; } = string.Empty;
    }
}
