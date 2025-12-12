using System.Security.Cryptography;
using System.Text;

namespace SecurePassLite.Services
{
    public class PasswordGenerator
    {
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        public string GeneratePassword(int length, bool includeUppercase, bool includeLowercase, bool includeDigits, bool includeSpecial)
        {
            if (length < 8 || length > 32)
                length = 12;

            var charPool = new StringBuilder();

            if (includeLowercase)
                charPool.Append(LowercaseChars);

            if (includeUppercase)
                charPool.Append(UppercaseChars);

            if (includeDigits)
                charPool.Append(DigitChars);

            if (includeSpecial)
                charPool.Append(SpecialChars);

            // Если ничего не выбрано, используем строчные буквы
            if (charPool.Length == 0)
                charPool.Append(LowercaseChars);

            var password = new StringBuilder();
            var charPoolString = charPool.ToString();

            // Гарантируем наличие хотя бы одного символа из каждой выбранной группы
            if (includeLowercase)
                password.Append(GetRandomChar(LowercaseChars));

            if (includeUppercase)
                password.Append(GetRandomChar(UppercaseChars));

            if (includeDigits)
                password.Append(GetRandomChar(DigitChars));

            if (includeSpecial)
                password.Append(GetRandomChar(SpecialChars));

            // Заполняем остаток длины
            for (int i = password.Length; i < length; i++)
            {
                password.Append(GetRandomChar(charPoolString));
            }

            // Перемешиваем символы
            return ShuffleString(password.ToString());
        }

        public string GeneratePassword(int length, bool includeUppercase, bool includeDigits, bool includeSpecial)
        {
            return GeneratePassword(length, includeUppercase, true, includeDigits, includeSpecial);
        }

        private char GetRandomChar(string charSet)
        {
            return charSet[RandomNumberGenerator.GetInt32(charSet.Length)];
        }

        private string ShuffleString(string input)
        {
            var chars = input.ToCharArray();

            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }
    }
}