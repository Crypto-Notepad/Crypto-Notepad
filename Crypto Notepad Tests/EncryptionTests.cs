using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class EncryptionTests
    {
        const string password = "correct horse Пароль 密码 🔑";
        const string text = "First line\nПривіт, світе\n你好 😀\n\ttab ";

        [TestMethod]
        [DataRow(text)]
        [DataRow("")]
        [DataRow("exactly 16 bytes")]
        [DataRow("zero \0 inside")]
        public async Task TextIsRestored(string plainText)
        {
            string encrypted = await AES.Encrypt(plainText, password, null);
            Assert.AreEqual(plainText, await AES.Decrypt(encrypted, password));
        }

        [TestMethod]
        public async Task BigTextIsRestored()
        {
            string bigText = string.Concat(System.Linq.Enumerable.Repeat(text, 50000));
            Assert.AreEqual(bigText, await AES.Decrypt(await AES.Encrypt(bigText, password, null), password));
        }

        [TestMethod]
        public async Task TextIsNotReadableInFile()
        {
            string encrypted = await AES.Encrypt("secret secret secret", password, null);
            string bytes = System.Text.Encoding.ASCII.GetString(Convert.FromBase64String(encrypted.Substring(FileHeader.Signature.Length)));
            Assert.IsFalse(encrypted.Contains("secret") || bytes.Contains("secret"));
        }

        [TestMethod]
        public async Task SameTextIsEncryptedDifferently()
        {
            string first = await AES.Encrypt(text, password, null), second = await AES.Encrypt(text, password, null);
            // The salt and the initialization vector are random
            Assert.AreNotEqual(first, second);
            Assert.AreNotEqual(first.Substring(40, 40), second.Substring(40, 40));
        }

        [TestMethod]
        [DataRow("wrong")]
        [DataRow("correct horse Пароль 密码 🔑 ")]
        [DataRow("Correct horse Пароль 密码 🔑")]
        public async Task WrongPassword(string wrongPassword)
        {
            string encrypted = await AES.Encrypt(text, password, null);
            await Assert.ThrowsExactlyAsync<CryptographicException>(() => AES.Decrypt(encrypted, wrongPassword));
        }

        [TestMethod]
        public async Task EmptyPasswordIsRefused()
        {
            await Assert.ThrowsExactlyAsync<ArgumentException>(() => AES.Encrypt(text, "", null));
        }

        [TestMethod]
        public async Task KeyFile()
        {
            using (TempFolder folder = new TempFolder())
            {
                KeyFile keyFile = new KeyFile(folder.Write("key.bin", 1, 2, 3)), sameContent = new KeyFile(folder.Write("copy.bin", 1, 2, 3)),
                    wrongKeyFile = new KeyFile(folder.Write("wrong.bin", 1, 2, 4));
                string encrypted = await AES.Encrypt(text, password, keyFile);
                Assert.IsTrue(AES.UsesKeyFile(encrypted));
                Assert.AreEqual(text, await AES.Decrypt(encrypted, password, keyFile));
                Assert.AreEqual(text, await AES.Decrypt(encrypted, password, sameContent), "The name of the key file must not matter.");
                await Assert.ThrowsExactlyAsync<CryptographicException>(() => AES.Decrypt(encrypted, password, wrongKeyFile));
                await Assert.ThrowsExactlyAsync<CryptographicException>(() => AES.Decrypt(encrypted, "wrong", keyFile));
                await Assert.ThrowsExactlyAsync<InvalidDataException>(() => AES.Decrypt(encrypted, password, null));
            }
        }

        [TestMethod]
        public async Task KeyFileIsNotNeeded()
        {
            using (TempFolder folder = new TempFolder())
            {
                string encrypted = await AES.Encrypt(text, password, null);
                Assert.IsFalse(AES.UsesKeyFile(encrypted));
                Assert.AreEqual(text, await AES.Decrypt(encrypted, password, new KeyFile(folder.Write("key.bin", 1))));
            }
        }

        [TestMethod]
        public void UnsuitableKeyFiles()
        {
            using (TempFolder folder = new TempFolder())
            {
                Assert.ThrowsExactly<InvalidDataException>(() => new KeyFile(folder.Write("empty.bin")));
                Assert.ThrowsExactly<InvalidDataException>(() => new KeyFile(folder.Write("text.CNP", 1)));
                Assert.ThrowsExactly<FileNotFoundException>(() => new KeyFile(folder.GetPath("missing.bin")));
            }
        }

        [TestMethod]
        public async Task DamagedFile()
        {
            string encrypted = await AES.Encrypt(text, password, null);
            byte[] data = Convert.FromBase64String(encrypted.Substring(FileHeader.Signature.Length));
            for (int i = 0; i < data.Length; i++)
            {
                byte[] damaged = (byte[])data.Clone();
                damaged[i] ^= 1;
                await AssertIsDamaged(FileHeader.Signature + Convert.ToBase64String(damaged), "byte " + i);
            }
            for (int length = 0; length < encrypted.Length; length++)
            {
                string cut = encrypted.Substring(0, length);
                if (cut.StartsWith(FileHeader.Signature))
                {
                    await AssertIsDamaged(cut, "length " + length);
                }
            }
            await AssertIsDamaged(encrypted + "AAAA", "added bytes");
        }

        private static async Task AssertIsDamaged(string encrypted, string message)
        {
            InvalidDataException ex = await Assert.ThrowsExactlyAsync<InvalidDataException>(() => AES.Decrypt(encrypted, password), message);
            Assert.AreEqual("The file is damaged.", ex.Message, message);
        }

        [TestMethod]
        public async Task FileOfNewerVersion()
        {
            string encrypted = (await AES.Encrypt(text, password, null)).Replace("CNP2:", "CNP3:");
            Assert.IsFalse(AES.IsOldFormat(encrypted));
            InvalidDataException ex = await Assert.ThrowsExactlyAsync<InvalidDataException>(() => AES.Decrypt(encrypted, password));
            StringAssert.Contains(ex.Message, "newer version");
        }
    }
}
