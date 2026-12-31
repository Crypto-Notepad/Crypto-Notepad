using System;
using System.Security.Cryptography;
using System.Text;

namespace Crypto_Notepad
{
    /// <summary>
    /// Stores a string encrypted in memory with Windows DPAPI to defend against memory dumps
    /// </summary>
    class EncryptedString : IDisposable
    {
        private readonly byte[] entropy = new byte[16];
        private byte[] encryptedString = null;

        public EncryptedString()
        {
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(entropy);
            }
        }

        public EncryptedString(string value) : this()
        {
            Set(value);
        }

        public void Dispose()
        {
            ClearEncrypted();
            Array.Clear(entropy, 0, entropy.Length);
        }

        public string Get()
        {
            if (encryptedString == null)
            {
                return null;
            }
            byte[] plainBytes = ProtectedData.Unprotect(encryptedString, entropy, DataProtectionScope.CurrentUser);
            try
            {
                return Encoding.UTF8.GetString(plainBytes);
            }
            finally
            {
                Array.Clear(plainBytes, 0, plainBytes.Length);
            }
        }

        public void Set(string value)
        {
            ClearEncrypted();
            if (value == null)
            {
                return;
            }
            byte[] plainBytes = Encoding.UTF8.GetBytes(value);
            try
            {
                encryptedString = ProtectedData.Protect(plainBytes, entropy, DataProtectionScope.CurrentUser);
            }
            finally
            {
                Array.Clear(plainBytes, 0, plainBytes.Length);
            }
        }

        private void ClearEncrypted()
        {
            if (encryptedString != null)
            {
                Array.Clear(encryptedString, 0, encryptedString.Length);
                encryptedString = null;
            }
        }
    }
}
