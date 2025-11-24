namespace CollectionsChat.Shared.Models
{
    /// <summary>
    /// Wynik próby logowania wraz z ewentualnym tokenem JWT lub opisem błędu.
    /// </summary>
    public class LoginResponse
    {
        /// <summary>
        /// Czy logowanie zakończyło się powodzeniem.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Wygenerowany token JWT zwracany po poprawnej autoryzacji.
        /// </summary>
        public string? Token { get; set; }

        /// <summary>
        /// Opcjonalny komunikat błędu w przypadku niepowodzenia.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Pełne imię i nazwisko użytkownika przekazane w tokenie.
        /// </summary>
        public string? FullName { get; set; }
    }
}
