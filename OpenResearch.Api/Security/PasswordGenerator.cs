using System.Security.Cryptography;

namespace OpenResearch.Api.Security
{
    public class PasswordGenerator
    {
        public const string AllowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%&*()+-:;<=>?[]{|}~";
        public const int DefaultPasswordLength = 64;

        public static string GeneratePassword(int passwordLength = DefaultPasswordLength)
        {
            return new string(RandomNumberGenerator.GetItems(AllowedCharacters.AsSpan(), passwordLength));
        }
    }
}
