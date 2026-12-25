using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Crypto_Notepad
{
    /// <summary>
    /// This class extracts information needed for decryption from a .cnp file saved by v1.8.0 and older
    /// </summary>
    class AESMetadata
    {
        /// <summary>
        /// Offset to actual AES data; size of metadata
        /// </summary>
        public int OffsetToData { get; private set; }
        public byte[] InitialVector { get; private set; }
        public byte[] Salt { get; private set; }

        public AESMetadata()
        {
            InitialVector = new byte[16];
            Salt = null;
        }

        public void DeleteMetadataFromBuffer(ref byte[] rawData)
        {
            byte[] buffer = new byte[rawData.Length - OffsetToData];
            Buffer.BlockCopy(rawData, OffsetToData, buffer, 0, rawData.Length - OffsetToData);
            rawData = buffer;
        }

        private bool ReadData(byte[] rawData, int offset, ref byte[] dataOut)
        {
            // Buffer to store bytes
            List<byte> buffer = new List<byte>();
            const byte nullTerminator = 0;
            bool foundData = false;

            // Push data to buffer
            for (int i = offset; i < rawData.Length; i++)
            {
                if (rawData[i] == nullTerminator) { foundData = true; break; }
                else { buffer.Add(rawData[i]); }
            }

            if (foundData == true)
            {
                dataOut = buffer.ToArray();
                return true;
            }
            return false;
        }

        public bool GetMetadata(byte[] rawData)
        {
            int offset = 0;
            byte[] buffer = null;

            if (!ReadData(rawData, 0, ref buffer)) { return false; }
            InitialVector = buffer;
            offset += buffer.Length + 1;

            if (!ReadData(rawData, offset, ref buffer)) { return false; }
            Salt = buffer;
            offset += buffer.Length + 1;

            OffsetToData = offset;

            return true;
        }
    }

    /// <summary>
    /// Information needed for decryption, stored at the beginning of a .cnp file since v2.0.0
    /// </summary>
    class FileHeader
    {
        // Has a character that Base64 doesn't use, so older versions don't take the file for their own
        public const string Signature = "CNP2:";
        const int saltSize = 32;
        const int ivSize = 16;
        // The position in the list is stored in the files, so only add new items to the end
        static readonly string[] hashAlgorithms = { "MD5", "SHA1", "SHA256", "SHA384", "SHA512" };

        public string HashAlgorithm { get; private set; }
        public int PasswordIterations { get; private set; }
        public int KeySize { get; private set; }
        public byte[] Salt { get; private set; }
        public byte[] InitialVector { get; private set; }

        private FileHeader()
        {
        }

        public FileHeader(string hashAlgorithm, int passwordIterations, int keySize)
        {
            HashAlgorithm = hashAlgorithm;
            PasswordIterations = passwordIterations;
            KeySize = keySize;
            Check();
            Salt = GetRandomBytes(saltSize);
            InitialVector = GetRandomBytes(ivSize);
        }

        private void Check()
        {
            if (Array.IndexOf(hashAlgorithms, HashAlgorithm) < 0 || PasswordIterations < 1 || KeySize != 128 && KeySize != 192 && KeySize != 256)
            {
                throw new InvalidDataException("Wrong encryption parameters.");
            }
        }

        private static byte[] GetRandomBytes(int length)
        {
            byte[] result = new byte[length];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(result);
            }
            return result;
        }

        public void Write(Stream stream)
        {
            BinaryWriter writer = new BinaryWriter(stream);
            writer.Write((byte)Array.IndexOf(hashAlgorithms, HashAlgorithm));
            writer.Write(PasswordIterations);
            writer.Write((short)KeySize);
            writer.Write(Salt);
            writer.Write(InitialVector);
            writer.Flush();
        }

        public static FileHeader Read(Stream stream)
        {
            BinaryReader reader = new BinaryReader(stream);
            byte hashAlgorithm = reader.ReadByte();
            FileHeader header = new FileHeader
            {
                HashAlgorithm = hashAlgorithm < hashAlgorithms.Length ? hashAlgorithms[hashAlgorithm] : null,
                PasswordIterations = reader.ReadInt32(),
                KeySize = reader.ReadInt16(),
                Salt = reader.ReadBytes(saltSize),
                InitialVector = reader.ReadBytes(ivSize)
            };
            header.Check();
            if (header.InitialVector.Length != ivSize)
            {
                throw new EndOfStreamException();
            }
            return header;
        }
    }

    class AES
    {
        /// <summary>
        /// Files saved by v1.8.0 and older don't store the encryption parameters
        /// </summary>
        public static bool IsOldFormat(string cipherText)
        {
            return !string.IsNullOrEmpty(cipherText) && !Regex.IsMatch(cipherText, @"^\s*CNP[0-9]+:");
        }

        private static byte[] DeriveKey(string password, byte[] salt, string hashAlgorithm, int passwordIterations, int keySize)
        {
            using (PasswordDeriveBytes derivedPassword = new PasswordDeriveBytes(password, salt, hashAlgorithm, passwordIterations))
            {
                return derivedPassword.GetBytes(keySize / 8);
            }
        }

        public static async Task<string> Encrypt(string plainText, string password, string hashAlgorithm, int passwordIterations, int keySize)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(password))
                {
                    return null;
                }
                FileHeader header = new FileHeader(hashAlgorithm, passwordIterations, keySize);
                byte[] keyBytes = DeriveKey(password, header.Salt, hashAlgorithm, passwordIterations, keySize);
                byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                using (MemoryStream memStream = new MemoryStream())
                using (RijndaelManaged symmetricKey = new RijndaelManaged { Mode = CipherMode.CBC })
                using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, header.InitialVector))
                {
                    header.Write(memStream);
                    byte[] cipherTextBytes = encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);
                    memStream.Write(cipherTextBytes, 0, cipherTextBytes.Length);
                    return FileHeader.Signature + Convert.ToBase64String(memStream.ToArray());
                }
            });
        }

        /// <param name="hashAlgorithm">Used only for the old format, as well as the other parameters after it</param>
        public static async Task<string> Decrypt(string cipherText, string password, string hashAlgorithm, int passwordIterations, int keySize,
            string salt = "Kosher")
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrEmpty(cipherText) || string.IsNullOrEmpty(password))
                {
                    return null;
                }
                return IsOldFormat(cipherText)
                    ? DecryptOldFormat(cipherText, password, salt, hashAlgorithm, passwordIterations, keySize)
                    : DecryptNewFormat(cipherText.TrimStart(), password);
            });
        }

        private static string DecryptNewFormat(string cipherText, string password)
        {
            if (!cipherText.StartsWith(FileHeader.Signature, StringComparison.Ordinal))
            {
                throw new InvalidDataException("The file was saved by a newer version of " + PublicVar.appName + ".");
            }
            FileHeader header;
            byte[] cipherTextBytes;
            try
            {
                using (MemoryStream memStream = new MemoryStream(Convert.FromBase64String(cipherText.Substring(FileHeader.Signature.Length))))
                {
                    header = FileHeader.Read(memStream);
                    cipherTextBytes = new byte[memStream.Length - memStream.Position];
                    memStream.Read(cipherTextBytes, 0, cipherTextBytes.Length);
                }
                if (cipherTextBytes.Length == 0 || cipherTextBytes.Length % header.InitialVector.Length != 0)
                {
                    throw new EndOfStreamException();
                }
            }
            catch (Exception ex) when (ex is FormatException || ex is InvalidDataException || ex is EndOfStreamException)
            {
                throw new InvalidDataException("The file is damaged.", ex);
            }
            byte[] keyBytes = DeriveKey(password, header.Salt, header.HashAlgorithm, header.PasswordIterations, header.KeySize);
            using (RijndaelManaged symmetricKey = new RijndaelManaged { Mode = CipherMode.CBC })
            using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, header.InitialVector))
            {
                return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(cipherTextBytes, 0, cipherTextBytes.Length));
            }
        }

        private static string DecryptOldFormat(string cipherText, string password, string salt, string hashAlgorithm, int passwordIterations, int keySize)
        {
            byte[] initialVectorBytes;
            byte[] saltValueBytes;
            byte[] cipherTextBytes = Convert.FromBase64String(cipherText);

            // Extract metadata from file
            AESMetadata metadata = new AESMetadata();
            if (!metadata.GetMetadata(cipherTextBytes))
            {
                // Metadata parsing error
                DialogResult result = MessageBox.Show("Unable to parse file metadata.\nAttempt to open anyway?\n(May result in a \'Incorrect Key\' error if the salt is wrong.)",
                "Missing or Corrupted Metadata", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                if (result == DialogResult.Yes)
                {
                    // Default initialization vector from builds v1.1.2 and older
                    const string default_IV = "16CHARSLONG12345";
                    initialVectorBytes = Encoding.ASCII.GetBytes(default_IV);
                    saltValueBytes = Encoding.ASCII.GetBytes(salt);
                }
                else
                {
                    PublicVar.metadataCorrupt = true;
                    return null;
                }
            }
            else
            {
                saltValueBytes = metadata.Salt;
                initialVectorBytes = metadata.InitialVector;
                metadata.DeleteMetadataFromBuffer(ref cipherTextBytes);
            }

            byte[] keyBytes = DeriveKey(password, saltValueBytes, hashAlgorithm, passwordIterations, keySize);

            RijndaelManaged symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;

            byte[] plainTextBytes = new byte[cipherTextBytes.Length];
            int byteCount = 0;

            using (MemoryStream memStream = new MemoryStream(cipherTextBytes))
            {
                using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor
                         (keyBytes, initialVectorBytes))
                {
                    using (CryptoStream cryptoStream
                    = new CryptoStream(memStream, decryptor, CryptoStreamMode.Read))
                    {
                        byteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                        memStream.Close();
                        cryptoStream.Close();
                    }
                }

                symmetricKey.Dispose();
            }

            return Encoding.UTF8.GetString(plainTextBytes, 0, byteCount);
        }
    }
}
