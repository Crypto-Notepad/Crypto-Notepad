using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class FileSnapshotTests
    {
        [TestMethod]
        public void Changes()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.Write("a.cnp", 1, 2, 3);
                FileSnapshot snapshot = new FileSnapshot(path, new byte[] { 1, 2, 3 });
                Assert.AreEqual(FileChange.None, snapshot.GetChange());

                File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddDays(1));
                Assert.AreEqual(FileChange.None, snapshot.GetChange(), "Only the time is changed.");

                folder.Write("a.cnp", 1, 2, 4);
                Assert.AreEqual(FileChange.Changed, snapshot.GetChange(), "The same length.");
                folder.Write("a.cnp", 1, 2, 3, 4);
                Assert.AreEqual(FileChange.Changed, snapshot.GetChange());
                folder.Write("a.cnp", 1, 2, 3);
                Assert.AreEqual(FileChange.None, snapshot.GetChange(), "The old content is back.");

                File.Delete(path);
                Assert.AreEqual(FileChange.Deleted, snapshot.GetChange());
            }
        }

        [TestMethod]
        public void UnavailableFile()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.Write("a.cnp", 1);
                FileSnapshot snapshot = new FileSnapshot(path, new byte[] { 2 });
                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    Assert.AreEqual(FileChange.None, snapshot.GetChange());
                }
                Assert.AreEqual(FileChange.None, new FileSnapshot(Path.Combine(folder.GetPath("missing"), "a.cnp"), new byte[] { 1 }).GetChange());
            }
        }

        [TestMethod]
        public void IsSameFile()
        {
#if AVALONIA
            if (!OperatingSystem.IsWindows())
            {
                Assert.Inconclusive("The paths are of Windows.");
            }
#endif
            FileSnapshot snapshot = new FileSnapshot(@"C:\Folder\a.cnp", new byte[0]);
            Assert.IsTrue(snapshot.IsSameFile(@"c:\folder\x\..\A.CNP"));
            Assert.IsFalse(snapshot.IsSameFile(@"C:\Folder\b.cnp"));
        }
    }
}
