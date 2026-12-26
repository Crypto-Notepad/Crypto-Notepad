using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Text;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class PlainTextTests
    {
        const string text = "First line\r\nПривіт, світе\n你好 😀\r";

        [TestMethod]
        public void Unicode()
        {
            Encoding[] encodings =
            {
                new UTF8Encoding(false), new UTF8Encoding(true), new UnicodeEncoding(false, true), new UnicodeEncoding(true, true), new UTF32Encoding(false, true)
            };
            foreach (Encoding expected in encodings)
            {
                byte[] bytes = expected.GetPreamble().Concat(expected.GetBytes(text)).ToArray();
                Assert.AreEqual(text, PlainText.Decode(bytes, out Encoding encoding), expected.WebName);
                Assert.AreEqual(expected.WebName, encoding.WebName);
                Assert.IsTrue(PlainText.IsLossless(bytes, text, encoding), expected.WebName);
            }
        }

        [TestMethod]
        public void DefaultEncodingOfWindows()
        {
            byte[] bytes = { 0x61, 0xE9, 0x62 }; // not valid in UTF-8
            string decoded = PlainText.Decode(bytes, out Encoding encoding);
            Assert.AreEqual(Encoding.Default.WebName, encoding.WebName);
            Assert.AreEqual(Encoding.Default.GetString(bytes), decoded);
            Assert.IsTrue(PlainText.IsLossless(bytes, decoded, encoding));
        }

        [TestMethod]
        public void IncompleteCharacterIsNotLost()
        {
            byte[] bytes = Encoding.UTF8.GetBytes("abc é").Take(5).ToArray();
            string decoded = PlainText.Decode(bytes, out _);
            Assert.AreEqual(5, decoded.Length);
        }

        [TestMethod]
        public void DamagedTextIsNotLossless()
        {
            byte[] bytes = { 0xFF, 0xFE, 0x61, 0x00, 0x62 }; // half of a character at the end
            string decoded = PlainText.Decode(bytes, out Encoding encoding);
            Assert.IsFalse(PlainText.IsLossless(bytes, decoded, encoding));
        }

        [TestMethod]
        public void EmptyFile()
        {
            Assert.AreEqual("", PlainText.Decode(new byte[0], out Encoding encoding));
            Assert.IsTrue(PlainText.IsLossless(new byte[0], "", encoding));
        }

        [TestMethod]
        public void CanEncode()
        {
            Assert.IsTrue(PlainText.CanEncode(new UTF8Encoding(false), text));
            Assert.IsTrue(PlainText.CanEncode(Encoding.GetEncoding(1251), "Привіт"));
            Assert.IsFalse(PlainText.CanEncode(Encoding.GetEncoding(1251), "你好"));
        }
    }
}
