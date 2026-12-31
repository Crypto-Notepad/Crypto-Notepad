using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class SafeFileTests
    {
        [TestMethod]
        [DataRow(null)]
        [DataRow("old")]
        [DataRow("a longer text that must not remain at the end of the file")]
        public void FileIsSaved(string previousText)
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("файл.cnp");
                if (previousText != null)
                {
                    File.WriteAllText(path, previousText);
                }
                SafeFile.WriteAllText(path, "new Текст", new UTF8Encoding(false));
                CollectionAssert.AreEqual(new UTF8Encoding(false).GetBytes("new Текст"), File.ReadAllBytes(path));
                SafeFile.WriteAllText(path, "BOM", Encoding.Unicode);
                CollectionAssert.AreEqual(new byte[] { 0xFF, 0xFE, 0x42, 0, 0x4F, 0, 0x4D, 0 }, File.ReadAllBytes(path));
                AssertNoOtherFiles(folder, path);
            }
        }

        [TestMethod]
        public void ReadOnlyFileIsNotChanged()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.cnp");
                File.WriteAllText(path, "old");
                File.SetAttributes(path, FileAttributes.ReadOnly);
                Assert.ThrowsExactly<UnauthorizedAccessException>(() => SafeFile.WriteAllText(path, "new", Encoding.UTF8));
                File.SetAttributes(path, FileAttributes.Normal);
                Assert.AreEqual("old", File.ReadAllText(path));
                AssertNoOtherFiles(folder, path);
            }
        }

        [TestMethod]
        public void LockedFileIsNotChanged()
        {
#if AVALONIA
            if (!OperatingSystem.IsWindows())
            {
                Assert.Inconclusive("Only Windows locks files.");
            }
#endif
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.cnp");
                File.WriteAllText(path, "old");
                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Assert.ThrowsExactly<IOException>(() => SafeFile.WriteAllText(path, "new", Encoding.UTF8));
                }
                Assert.AreEqual("old", File.ReadAllText(path));
                AssertNoOtherFiles(folder, path);
            }
        }

        private static void AssertNoOtherFiles(TempFolder folder, string path)
        {
            CollectionAssert.AreEqual(new[] { path }, Directory.GetFiles(folder.GetPath("")).ToArray(), "Temporary files are not deleted.");
        }
    }
}
