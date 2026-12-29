using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class SecurityTests
    {
        [TestMethod]
        public void EncryptedStringRoundtripAndClear()
        {
            using (EncryptedString secret = new EncryptedString("initial-secret-🔐"))
            {
                Assert.AreEqual("initial-secret-🔐", secret.Get());
                secret.Set("updated");
                Assert.AreEqual("updated", secret.Get());
                secret.Set("");
                Assert.AreEqual("", secret.Get());
                secret.Set(null);
                Assert.IsNull(secret.Get());
            }
        }

        [TestMethod]
        [DataRow("", "Weak")]
        [DataRow("12345", "Weak")]
        [DataRow("abcdefgh", "Weak")]
        [DataRow("Abcdef1234", "Fair")]
        [DataRow("Abcdef1234!@", "Good")]
        [DataRow("Correct-Horse-Battery-Staple-99!", "Strong")]
        public void PasswordStrengthCategories(string password, string expected)
        {
            Assert.AreEqual(expected, PasswordStrength.Describe(password, out Color color));
            Assert.AreNotEqual(Color.Empty, color);
        }
    }
}
