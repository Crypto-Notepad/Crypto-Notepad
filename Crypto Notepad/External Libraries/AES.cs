using Konscious.Security.Cryptography;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows.Forms;
#endif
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
        // Recommended by RFC 9106. Can be changed without breaking the existing files
        const int defaultMemorySize = 64 * 1024;
        const int defaultIterations = 3;
        const int defaultParallelism = 4;
        // More than this is only possible in a file made to hang the app
        const int maxMemorySize = 256 * 1024;
        const int maxIterations = 20;
        const int maxParallelism = 64;

        public bool UsesKeyFile { get; private set; }
        // Argon2id parameters
        public int MemorySize { get; private set; } // in KiB
        public int Iterations { get; private set; }
        public int Parallelism { get; private set; }
        public byte[] Salt { get; private set; }
        public byte[] InitialVector { get; private set; }

        private FileHeader()
        {
        }

        public static FileHeader Create(bool usesKeyFile)
        {
            return new FileHeader
            {
                UsesKeyFile = usesKeyFile,
                MemorySize = defaultMemorySize,
                Iterations = defaultIterations,
                Parallelism = defaultParallelism,
                Salt = GetRandomBytes(saltSize),
                InitialVector = GetRandomBytes(ivSize)
            };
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
            writer.Write((byte)(UsesKeyFile ? 1 : 0));
            writer.Write(MemorySize);
            writer.Write(Iterations);
            writer.Write(Parallelism);
            writer.Write(Salt);
            writer.Write(InitialVector);
            writer.Flush();
        }

        public static FileHeader Read(Stream stream)
        {
            BinaryReader reader = new BinaryReader(stream);
            byte flags = reader.ReadByte();
            if (flags > 1)
            {
                throw new InvalidDataException("Wrong encryption parameters.");
            }
            FileHeader header = new FileHeader
            {
                UsesKeyFile = flags == 1,
                MemorySize = reader.ReadInt32(),
                Iterations = reader.ReadInt32(),
                Parallelism = reader.ReadInt32(),
                Salt = reader.ReadBytes(saltSize),
                InitialVector = reader.ReadBytes(ivSize)
            };
            if (header.InitialVector.Length != ivSize)
            {
                throw new EndOfStreamException();
            }
            if (header.Parallelism < 1 || header.Parallelism > maxParallelism || header.Iterations < 1 || header.Iterations > maxIterations ||
                header.MemorySize < 8 * header.Parallelism || header.MemorySize > maxMemorySize)
            {
                throw new InvalidDataException("Wrong encryption parameters.");
            }
            return header;
        }
    }

    class AES
    {
        const int keySize = 32;
        const int hashSize = 32;

        /// <summary>
        /// Files saved by v1.1.2 and older have no metadata. The tests answer the question without a window
        /// </summary>
#if AVALONIA
        internal static Func<bool> ConfirmMissingMetadata = () => false;
#else
        internal static Func<bool> ConfirmMissingMetadata = () =>
            MsgBox.Show("Unable to parse file metadata.\nAttempt to open anyway?\n(May result in a \'Incorrect Key\' error if the salt is wrong.)",
                "Missing or Corrupted Metadata", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Asterisk) == DialogResult.Yes;
#endif

        /// <summary>
        /// Files saved by v1.8.0 and older don't store the encryption parameters
        /// </summary>
        public static bool IsOldFormat(string cipherText)
        {
            return !string.IsNullOrEmpty(cipherText) && !Regex.IsMatch(cipherText, @"^\s*CNP[0-9]+:");
        }

        /// <param name="cipherText">The beginning of the file is enough</param>
        public static bool UsesKeyFile(string cipherText)
        {
            cipherText = cipherText.TrimStart();
            if (!cipherText.StartsWith(FileHeader.Signature, StringComparison.Ordinal) || cipherText.Length < FileHeader.Signature.Length + 4)
            {
                return false;
            }
            try
            {
                // The first of the 3 bytes stored in 4 characters
                return Convert.FromBase64String(cipherText.Substring(FileHeader.Signature.Length, 4)).FirstOrDefault() == 1;
            }
            catch (FormatException)
            {
                return false; // Decrypt reports that the file is damaged
            }
        }

        private static void ClearBytes(params byte[][] buffers)
        {
            foreach (byte[] buffer in buffers)
            {
                if (buffer != null)
                {
                    Array.Clear(buffer, 0, buffer.Length);
                }
            }
        }

        private static byte[] DeriveKey(string password, KeyFile keyFile, FileHeader header)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            try
            {
                using (Argon2id argon2 = new Argon2id(passwordBytes))
                {
                    if (header.UsesKeyFile)
                    {
                        argon2.KnownSecret = keyFile.Hash;
                    }
                    argon2.Salt = header.Salt;
                    argon2.MemorySize = header.MemorySize;
                    argon2.Iterations = header.Iterations;
                    argon2.DegreeOfParallelism = header.Parallelism;
                    return argon2.GetBytes(keySize);
                }
            }
            finally
            {
                ClearBytes(passwordBytes);
            }
        }

        // The encryption and the authentication must not use the same key
        private static byte[] DeriveSubkey(byte[] key, string purpose, int size)
        {
            using (HMACSHA256 hmac = new HMACSHA256(key))
            {
                byte[] subkey = hmac.ComputeHash(Encoding.ASCII.GetBytes(purpose));
                Array.Resize(ref subkey, size);
                return subkey;
            }
        }

        // The signature is included, so the code is valid only for this version of the format
        private static byte[] ComputeHash(HashAlgorithm algorithm, byte[] data, int length)
        {
            byte[] signature = Encoding.ASCII.GetBytes(FileHeader.Signature);
            algorithm.TransformBlock(signature, 0, signature.Length, null, 0);
            algorithm.TransformFinalBlock(data, 0, length);
            return algorithm.Hash;
        }

        private static bool HashEquals(byte[] hash, byte[] data, int offset)
        {
            int difference = 0;
            for (int i = 0; i < hash.Length; i++)
            {
                difference |= hash[i] ^ data[offset + i];
            }
            return difference == 0;
        }

        // File content: header, encrypted text, authentication code (depends on the password), checksum (doesn't depend on it)
        public static async Task<string> Encrypt(string plainText, string password, KeyFile keyFile)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrEmpty(password))
                {
                    throw new ArgumentException("The password is empty.");
                }
                FileHeader header = FileHeader.Create(keyFile != null);
                byte[] keyBytes = null;
                byte[] encryptionKey = null;
                byte[] authenticationKey = null;
                byte[] plainTextBytes = null;
                try
                {
                    keyBytes = DeriveKey(password, keyFile, header);
                    encryptionKey = DeriveSubkey(keyBytes, "encryption", keySize);
                    authenticationKey = DeriveSubkey(keyBytes, "authentication", hashSize);
                    plainTextBytes = Encoding.UTF8.GetBytes(plainText ?? "");
                    using (MemoryStream memStream = new MemoryStream())
                    using (RijndaelManaged symmetricKey = new RijndaelManaged { Mode = CipherMode.CBC })
                    using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(encryptionKey, header.InitialVector))
                    using (HMACSHA256 hmac = new HMACSHA256(authenticationKey))
                    using (SHA256 sha = SHA256.Create())
                    {
                        header.Write(memStream);
                        byte[] cipherTextBytes = encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);
                        memStream.Write(cipherTextBytes, 0, cipherTextBytes.Length);
                        memStream.Write(ComputeHash(hmac, memStream.GetBuffer(), (int)memStream.Length), 0, hashSize);
                        memStream.Write(ComputeHash(sha, memStream.GetBuffer(), (int)memStream.Length), 0, hashSize);
                        return FileHeader.Signature + Convert.ToBase64String(memStream.GetBuffer(), 0, (int)memStream.Length);
                    }
                }
                finally
                {
                    ClearBytes(keyBytes, encryptionKey, authenticationKey, plainTextBytes);
                }
            });
        }

        /// <param name="keyFile">Ignored if the file was saved without a key file</param>
        /// <param name="hashAlgorithm">Used only for the old format, as well as the other parameters after it</param>
        public static async Task<string> Decrypt(string cipherText, string password, KeyFile keyFile = null, string hashAlgorithm = null, int passwordIterations = 0,
            int keySize = 0, string salt = null)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrEmpty(cipherText) || string.IsNullOrEmpty(password))
                {
                    return null;
                }
                return IsOldFormat(cipherText)
                    ? DecryptOldFormat(cipherText, password, salt, hashAlgorithm, passwordIterations, keySize)
                    : DecryptNewFormat(cipherText.TrimStart(), password, keyFile);
            });
        }

        private static string DecryptNewFormat(string cipherText, string password, KeyFile keyFile)
        {
            if (!cipherText.StartsWith(FileHeader.Signature, StringComparison.Ordinal))
            {
                throw new InvalidDataException("The file was saved by a newer version of " + PublicVar.appName + ".");
            }
            FileHeader header;
            byte[] data;
            int cipherTextOffset;
            int authenticationCodeOffset;
            try
            {
                data = Convert.FromBase64String(cipherText.Substring(FileHeader.Signature.Length));
                int checksumOffset = data.Length - hashSize;
                authenticationCodeOffset = checksumOffset - hashSize;
                using (SHA256 sha = SHA256.Create())
                {
                    if (authenticationCodeOffset < 0 || !HashEquals(ComputeHash(sha, data, checksumOffset), data, checksumOffset))
                    {
                        throw new InvalidDataException("Wrong checksum.");
                    }
                }
                using (MemoryStream memStream = new MemoryStream(data, 0, authenticationCodeOffset))
                {
                    header = FileHeader.Read(memStream);
                    cipherTextOffset = (int)memStream.Position;
                }
            }
            catch (Exception ex) when (ex is FormatException || ex is InvalidDataException || ex is EndOfStreamException)
            {
                throw new InvalidDataException("The file is damaged.", ex);
            }
            if (header.UsesKeyFile && keyFile == null)
            {
                throw new InvalidDataException("The file can be opened only with its key file.");
            }
            byte[] keyBytes = null;
            byte[] authenticationKey = null;
            byte[] encryptionKey = null;
            byte[] plainTextBytes = null;
            try
            {
                keyBytes = DeriveKey(password, keyFile, header);
                authenticationKey = DeriveSubkey(keyBytes, "authentication", hashSize);
                using (HMACSHA256 hmac = new HMACSHA256(authenticationKey))
                {
                    if (!HashEquals(ComputeHash(hmac, data, authenticationCodeOffset), data, authenticationCodeOffset))
                    {
                        throw new CryptographicException("Wrong password.");
                    }
                }
                encryptionKey = DeriveSubkey(keyBytes, "encryption", keySize);
                using (RijndaelManaged symmetricKey = new RijndaelManaged { Mode = CipherMode.CBC })
                using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(encryptionKey, header.InitialVector))
                {
                    plainTextBytes = decryptor.TransformFinalBlock(data, cipherTextOffset, authenticationCodeOffset - cipherTextOffset);
                    return Encoding.UTF8.GetString(plainTextBytes);
                }
            }
            finally
            {
                ClearBytes(keyBytes, authenticationKey, encryptionKey, plainTextBytes);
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
                if (ConfirmMissingMetadata())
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

            byte[] keyBytes = null;
            byte[] plainTextBytes = new byte[cipherTextBytes.Length];
            int byteCount = 0;
            try
            {
                using (PasswordDeriveBytes derivedPassword = new PasswordDeriveBytes(password, saltValueBytes, hashAlgorithm, passwordIterations))
                {
                    keyBytes = derivedPassword.GetBytes(keySize / 8);
                }

                using (RijndaelManaged symmetricKey = new RijndaelManaged { Mode = CipherMode.CBC })
                using (MemoryStream memStream = new MemoryStream(cipherTextBytes))
                using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initialVectorBytes))
                using (CryptoStream cryptoStream = new CryptoStream(memStream, decryptor, CryptoStreamMode.Read))
                {
                    // Newer versions of .NET return the text in parts
                    int count;
                    while ((count = cryptoStream.Read(plainTextBytes, byteCount, plainTextBytes.Length - byteCount)) > 0)
                    {
                        byteCount += count;
                    }
                }

                return Encoding.UTF8.GetString(plainTextBytes, 0, byteCount);
            }
            finally
            {
                ClearBytes(keyBytes, plainTextBytes);
            }
        }
    }
}
