using System.Security.Cryptography;
using System.Text;

namespace OpenResearch.Api.Security
{
    public class EncryptionHandler
    {
        private readonly byte[] _encryptionKey;
        private readonly byte[] _initialisationVector;

        public EncryptionHandler(string encryptionKey)
        {
            using var sha256 = SHA256.Create();
            _encryptionKey = sha256.ComputeHash(Encoding.UTF8.GetBytes(encryptionKey));

            _initialisationVector = new byte[16];
            Array.Copy(_encryptionKey, _initialisationVector, _initialisationVector.Length);
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.IV = _initialisationVector;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var memoryStream = new MemoryStream();
            using var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            using var streamWriter = new StreamWriter(cryptoStream);

            streamWriter.Write(plainText);

            streamWriter.Close();
            cryptoStream.Close();

            return Convert.ToBase64String(memoryStream.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.IV = _initialisationVector;

            var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var memoryStream = new MemoryStream(Convert.FromBase64String(cipherText));
            using var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
            using var streamReader = new StreamReader(cryptoStream);

            return streamReader.ReadToEnd();
        }
    }
}
