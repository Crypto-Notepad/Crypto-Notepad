using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class MethodsTests
    {
        [TestMethod]
        [DataRow("http://example.com", true)]
        [DataRow("https://example.com/path?q=1#top", true)]
        [DataRow("HTTPS://CRYPTO-NOTEPAD.GITHUB.IO/", true)]
        [DataRow("mailto:user@example.com", true)]
        [DataRow("file:///C:/Windows/win.ini", false)]
        [DataRow("file://server/share/app.exe", false)]
        [DataRow("javascript:alert(1)", false)]
        [DataRow("ms-msdt:id", false)]
        [DataRow(@"C:\Windows\notepad.exe", false)]
        [DataRow("", false)]
        [DataRow("   ", false)]
        [DataRow(null, false)]
        [DataRow("not a url", false)]
        public void IsSafeLinkScheme(string link, bool expected)
        {
            Assert.AreEqual(expected, Methods.IsSafeLinkScheme(link));
        }

        [TestMethod]
        [DataRow("www.example.com", "http://www.example.com")]
        [DataRow("WWW.example.com/a?b=1", "http://WWW.example.com/a?b=1")]
        [DataRow("https://www.example.com", "https://www.example.com")]
        [DataRow("file://server/www.example.com", "file://server/www.example.com")]
        [DataRow(null, null)]
        public void GetLinkAddress(string link, string expected)
        {
            Assert.AreEqual(expected, Methods.GetLinkAddress(link));
        }

        [TestMethod]
        [DataRow(@"C:\notes\a.cnp", "/select,\"C:\\notes\\a.cnp\"")]
        [DataRow(@"C:\my notes\note 1.cnp", "/select,\"C:\\my notes\\note 1.cnp\"")]
        [DataRow(@"C:\comma, folder\note, 2.cnp", "/select,\"C:\\comma, folder\\note, 2.cnp\"")]
        [DataRow("", "")]
        [DataRow(null, "")]
        public void ExplorerSelectArguments(string path, string expected)
        {
            Assert.AreEqual(expected, Methods.ExplorerSelectArguments(path));
        }
    }
}
