namespace SecurePassLite.Models
{
    public class PasswordEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;    // Название (Яндекс, МАКС ,ВК и т.д.)
        public string Username { get; set; } = string.Empty;     // Логин/email
        public string EncryptedPassword { get; set; } = string.Empty; // Зашифрованный пароль
        public DateTime CreatedDate { get; set; }
        public string Category { get; set; } = string.Empty;     // Соцсети, Почта и т.д.
    }
}