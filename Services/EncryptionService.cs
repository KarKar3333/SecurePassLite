using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace SecurePassLite.Services
{
    public class EncryptionService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;
        private const string FIXED_MASTER_PASSWORD = "123456";

        public EncryptionService()
        {
            // Используем фиксированный мастер-пароль для генерации ключа
            using (var sha256 = SHA256.Create())
            {
                // Создаем хеш из мастер-пароля
                byte[] passwordHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(FIXED_MASTER_PASSWORD));

                // Используем хеш для создания ключа шифрования
                _key = sha256.ComputeHash(Encoding.UTF8.GetBytes(Convert.ToBase64String(passwordHash) + "SecurePassSalt"));
                _iv = new byte[16];
                Array.Copy(_key, _iv, 16);
            }
        }

        // МЕТОД ДЛЯ ПРОВЕРКИ МАСТЕР-ПАРОЛЯ
        public static bool VerifyMasterPassword(string inputPassword)
        {
            if (string.IsNullOrEmpty(inputPassword))
                return false;

            // Прямое сравнение с фиксированным мастер-паролем
            return inputPassword == FIXED_MASTER_PASSWORD;
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            using (Aes aes = Aes.Create())
            {
                aes.Key = _key;
                aes.IV = _iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            try
            {
                byte[] buffer = Convert.FromBase64String(cipherText);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = _key;
                    aes.IV = _iv;

                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    using (MemoryStream ms = new MemoryStream(buffer))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch (CryptographicException)
            {
                MessageBox.Show("Error decrypting password. Master password is incorrect.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return "*** ERROR ***";
            }
            catch
            {
                return "*** ERROR ***";
            }
        }
    }
}