using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Crypto_Notepad.Tests
{
    /// <summary>
    /// The files in the Samples folder were encrypted by the code of the versions in their names. They must never be replaced:
    /// if a test fails, users can't open their files
    /// </summary>
    [TestClass]
    public class OldVersionsTests
    {
        const string password = "test Пароль 1";
        const string text = "Saved by Crypto Notepad\nПривіт, світе\n你好 😀\n";

        private static string Read(string name)
        {
            return File.ReadAllText(GetPath(name));
        }

        private static string GetPath(string name)
        {
            return Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Samples", name);
        }

        [TestMethod]
        [DataRow("v2.0.0.cnp", null)]
        [DataRow("v2.0.0 key file.cnp", "v2.0.0 key file.bin")]
        public async Task CurrentFormat(string name, string keyFileName)
        {
            KeyFile keyFile = keyFileName == null ? null : new KeyFile(GetPath(keyFileName));
            Assert.IsFalse(AES.IsOldFormat(Read(name)));
            Assert.AreEqual(keyFile != null, AES.UsesKeyFile(Read(name)));
            Assert.AreEqual(text, await AES.Decrypt(Read(name), password, keyFile));
        }

        // The default settings of these versions, and the other values available in the settings
        [TestMethod]
        [DataRow("v1.1.3.cnp", "SHA1", 2, 192)]
        [DataRow("v1.8.0.cnp", "SHA1", 1000, 256)]
        [DataRow("v1.8.0 MD5 128.cnp", "MD5", 5000, 128)]
        public async Task OldFormat(string name, string hashAlgorithm, int iterations, int keySize)
        {
            Assert.IsTrue(AES.IsOldFormat(Read(name)));
            Assert.IsFalse(AES.UsesKeyFile(Read(name)));
            Assert.AreEqual(text, await AES.Decrypt(Read(name), password, null, hashAlgorithm, iterations, keySize, "Kosher"));
            await Assert.ThrowsExactlyAsync<CryptographicException>(() => AES.Decrypt(Read(name), "wrong", null, hashAlgorithm, iterations, keySize, "Kosher"));
        }

        [TestMethod]
        public async Task OldFormatWithoutMetadata()
        {
            System.Func<bool> confirm = AES.ConfirmMissingMetadata;
            try
            {
                AES.ConfirmMissingMetadata = () => true;
                Assert.AreEqual(text, await AES.Decrypt(Read("v1.1.2.cnp"), password, null, "SHA1", 2, 192, "Kosher"));
                AES.ConfirmMissingMetadata = () => false;
                Assert.IsNull(await AES.Decrypt(Read("v1.1.2.cnp"), password, null, "SHA1", 2, 192, "Kosher"));
                Assert.IsTrue(PublicVar.metadataCorrupt);
            }
            finally
            {
                AES.ConfirmMissingMetadata = confirm;
                PublicVar.metadataCorrupt = false;
            }
        }
    }
}
