using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class WindowsVersionTests
    {
        [TestMethod]
        [DataRow("Windows 10 Pro", 19045, "Windows 10 Pro")]
        [DataRow("Windows 10 Pro", 22000, "Windows 11 Pro")]
        [DataRow("Windows 7 Professional", 7601, "Windows 7 Professional")]
        [DataRow("Windows Server 2025 Standard", 26100, "Windows Server 2025 Standard")]
        [DataRow(null, 26100, "unknown")]
        public void GetName(string productName, int build, string expected)
        {
            Assert.AreEqual(expected, WindowsVersion.GetName(productName, build));
        }

        [TestMethod]
        public void GetNumber()
        {
            Assert.AreEqual("10.0.26100.1234", WindowsVersion.GetNumber(new Version(10, 0, 26100, 0), 1234));
            Assert.AreEqual("6.1.7601", WindowsVersion.GetNumber(new Version(6, 1, 7601, 65536), null));
        }

        [TestMethod]
        public void ThisComputer()
        {
            StringAssert.StartsWith(WindowsVersion.Name, "Windows ");
            StringAssert.StartsWith(WindowsVersion.Number, Environment.OSVersion.Version.ToString(3));
        }
    }
}
