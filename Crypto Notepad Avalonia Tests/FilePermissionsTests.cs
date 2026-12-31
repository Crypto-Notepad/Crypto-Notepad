using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class FilePermissionsTests
    {
        [TestMethod]
        public void SavingKeepsPermissions()
        {
            if (OperatingSystem.IsWindows())
            {
                return;
            }
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.Write("a.cnp", 1);
                File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
                SafeFile.WriteAllText(path, "new", Encoding.UTF8);
                Assert.AreEqual(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(path));
            }
        }

        [TestMethod]
        public void LinkIsKept()
        {
            if (OperatingSystem.IsWindows())
            {
                return; // links need the rights of an administrator
            }
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.Write("a.cnp", 1), link = folder.GetPath("link.cnp");
                File.CreateSymbolicLink(link, path);
                SafeFile.WriteAllText(link, "new", new UTF8Encoding(false));
                Assert.IsNotNull(new FileInfo(link).LinkTarget);
                Assert.AreEqual("new", File.ReadAllText(path));
            }
        }

        // Most file systems outside Windows limit a name to 255 bytes, not characters
        [TestMethod]
        public void LongName()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.Write(new string('ї', 122) + ".cnp", 1);
                SafeFile.WriteAllText(path, "new", new UTF8Encoding(false));
                Assert.AreEqual("new", File.ReadAllText(path));
            }
        }
    }
}
