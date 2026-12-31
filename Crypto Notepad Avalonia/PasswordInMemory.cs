using System;
using System.Security.Cryptography;
using System.Text;

namespace Crypto_Notepad
{
    /// <summary>
    /// Keeps the password of the opened file. DPAPI exists only in Windows, so the password is encrypted with a key of this process:
    /// it can't be found by a text search in a memory dump, but the key is in the same dump
    /// </summary>
    sealed class PasswordInMemory
    {
        private readonly byte[] key = RandomNumberGenerator.GetBytes(32);
        private readonly byte[] nonce = new byte[12];
        private readonly byte[] tag = new byte[16];
        private readonly byte[] cipherText;

        public PasswordInMemory(string password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            cipherText = new byte[bytes.Length];
            // The key is used only once, so the nonce can be empty
            using (AesGcm aes = new AesGcm(key, tag.Length))
            {
                aes.Encrypt(nonce, bytes, cipherText, tag);
            }
            CryptographicOperations.ZeroMemory(bytes);
        }

        public string Get()
        {
            byte[] bytes = new byte[cipherText.Length];
            try
            {
                using (AesGcm aes = new AesGcm(key, tag.Length))
                {
                    aes.Decrypt(nonce, cipherText, tag, bytes);
                }
                return Encoding.UTF8.GetString(bytes);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(bytes);
            }
        }
    }
}
