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
        [DataRow("Abcdef1234", "Weak")]
        [DataRow("Password1!", "Weak")]
        [DataRow("P@ssw0rd123", "Weak")]
        [DataRow("password1234", "Weak")]
        [DataRow("passwordpassword", "Weak")]
        [DataRow("qwertyuiopasdfghj", "Weak")]
        [DataRow("aaaaaaaaaaaaaaaaaa", "Weak")]
        [DataRow("kT9#vQ2x", "Fair")]
        [DataRow("kT9#vQ2xLm", "Good")]
        [DataRow("kT9#vQ2xLm7&Rw", "Strong")]
        [DataRow("Correct-Horse-Battery-Staple-99!", "Strong")]
        public void PasswordStrengthCategories(string password, string expected)
        {
            Assert.AreEqual(expected, PasswordStrength.Describe(password, out Color color));
            Assert.AreNotEqual(Color.Empty, color);
        }
    }
}
