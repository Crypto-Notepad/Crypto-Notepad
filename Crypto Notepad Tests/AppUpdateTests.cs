using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class AppUpdateTests
    {
        private static readonly byte[] app = File.ReadAllBytes(typeof(MainForm).Assembly.Location);
        private static readonly Version olderVersion = new Version(1, 0, 0, 0);

        private static string GetChecksum(byte[] content)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return string.Concat(sha256.ComputeHash(content).Select(item => item.ToString("x2"))) + "  Crypto-Notepad-Update.zip\n";
            }
        }

        private static byte[] Zip(string name, byte[] content)
        {
            MemoryStream stream = new MemoryStream();
            using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Create))
            using (Stream entry = zip.CreateEntry(name).Open())
            {
                entry.Write(content, 0, content.Length);
            }
            return stream.ToArray();
        }

        /// <summary>
        /// The folder is used both as the server and as the folder of the app
        /// </summary>
        private static string Prepare(TempFolder folder, byte[] archive, string checksum)
        {
            folder.Write("Crypto-Notepad-Update.zip", archive);
            File.WriteAllText(folder.GetPath("Crypto-Notepad-Update.zip.sha256"), checksum);
            return folder.Write("app.exe", 1, 2, 3);
        }

        private static string GetAddress(TempFolder folder)
        {
            return new Uri(folder.GetPath("") + "\\").AbsoluteUri;
        }

        private static Task Download(TempFolder folder, string appPath, Version currentVersion)
        {
            return AppUpdate.Download(appPath, currentVersion, new Progress<int>(), CancellationToken.None, GetAddress(folder));
        }

        [TestMethod]
        public async Task NewVersionTakesThePlaceOfTheOldOne()
        {
            using (TempFolder folder = new TempFolder())
            {
                byte[] archive = Zip("Crypto Notepad.exe", app);
                string appPath = Prepare(folder, archive, GetChecksum(archive));
                File.WriteAllText(folder.GetPath("version.txt"), "2.1.0.0\n");
                Assert.AreEqual(new Version(2, 1, 0, 0), await AppUpdate.GetLatestVersion(GetAddress(folder)));
                await Download(folder, appPath, olderVersion);
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, File.ReadAllBytes(appPath));
                File.WriteAllText(appPath + ".old", "left from the previous update");
                AppUpdate.Install(appPath);
                CollectionAssert.AreEqual(app, File.ReadAllBytes(appPath));
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, File.ReadAllBytes(appPath + ".old"));
                Assert.IsFalse(File.Exists(appPath + ".new"));
                folder.Write("Updater.exe", 1);
                await AppUpdate.DeletePreviousVersion(appPath);
                CollectionAssert.AreEquivalent(new[] { "app.exe", "Crypto-Notepad-Update.zip.sha256", "version.txt" },
                    Directory.GetFiles(folder.GetPath("")).Select(Path.GetFileName).ToList());
            }
        }

        [TestMethod]
        [DataRow("wrong checksum")]
        [DataRow("empty checksum")]
        [DataRow("same version")]
        [DataRow("no app in the archive")]
        [DataRow("not an app")]
        [DataRow("not an archive")]
        public async Task WrongFileIsNotInstalled(string problem)
        {
            using (TempFolder folder = new TempFolder())
            {
                byte[] archive = problem == "not an archive" ? new byte[] { 1, 2, 3 }
                    : problem == "not an app" ? Zip("Crypto Notepad.exe", new byte[] { 1, 2, 3 })
                    : Zip(problem == "no app in the archive" ? "readme.txt" : "Crypto Notepad.exe", app);
                string checksum = problem == "wrong checksum" ? GetChecksum(new byte[0]) : problem == "empty checksum" ? "" : GetChecksum(archive);
                string appPath = Prepare(folder, archive, checksum);
                Version currentVersion = problem == "same version" ? new Version(System.Diagnostics.FileVersionInfo.GetVersionInfo(typeof(MainForm).Assembly.Location).ProductVersion) : olderVersion;
                await Assert.ThrowsExactlyAsync<InvalidDataException>(() => Download(folder, appPath, currentVersion));
                Assert.IsFalse(File.Exists(appPath + ".new"));
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, File.ReadAllBytes(appPath));
            }
        }

        [TestMethod]
        public async Task MissingFileOnTheServerIsAnError()
        {
            using (TempFolder folder = new TempFolder())
            {
                string appPath = folder.Write("app.exe", 1);
                await Assert.ThrowsExactlyAsync<HttpRequestException>(() => Download(folder, appPath, olderVersion));
                Assert.IsFalse(File.Exists(appPath + ".new"));
            }
        }

        [TestMethod]
        [DataRow("{\"tag_name\": \"v2.3.0\"}", "2.3.0")]
        [DataRow("{\"tag_name\":\"2.2.3.0\"}", "2.2.3.0")]
        public void ParseReleaseTagVersion(string json, string expected)
        {
            Assert.AreEqual(new Version(expected), AppUpdate.ParseReleaseTagVersion(json));
        }

        [TestMethod]
        public void GetErrorMessageHandlesHttpAndTimeout()
        {
            Assert.IsTrue(AppUpdate.GetErrorMessage(new HttpRequestException("404"), @"C:\app\app.exe").Contains("Connection lost"));
            Assert.IsTrue(AppUpdate.GetErrorMessage(new TaskCanceledException("timeout"), @"C:\app\app.exe").Contains("Connection lost"));
        }

        [TestMethod]
        public void OldVersionStaysIfTheNewOneIsMissing()
        {
            using (TempFolder folder = new TempFolder())
            {
                string appPath = folder.Write("app.exe", 1);
                Assert.ThrowsExactly<FileNotFoundException>(() => AppUpdate.Install(appPath));
                CollectionAssert.AreEqual(new byte[] { 1 }, File.ReadAllBytes(appPath));
                Assert.IsFalse(File.Exists(appPath + ".old"));
            }
        }

        [TestMethod]
        public void NothingIsInstalledIfThePreviousVersionIsStillRunning()
        {
            using (TempFolder folder = new TempFolder())
            {
                string appPath = folder.Write("app.exe", 1);
                folder.Write("app.exe.new", 2);
                using (File.Create(appPath + ".old"))
                {
                    Assert.ThrowsExactly<IOException>(() => AppUpdate.Install(appPath));
                }
                CollectionAssert.AreEqual(new byte[] { 1 }, File.ReadAllBytes(appPath));
            }
        }

        [TestMethod]
        public void PublishedChecksumIsRight()
        {
            DirectoryInfo folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (!File.Exists(Path.Combine(folder.FullName, "version.txt")))
            {
                folder = folder.Parent;
            }
            string archivePath = Path.Combine(folder.FullName, "Crypto-Notepad-Update.zip");
            byte[] content = AppUpdate.Unpack(File.ReadAllBytes(archivePath), File.ReadAllText(archivePath + ".sha256"));
            using (TempFolder temp = new TempFolder())
            {
                string version = System.Diagnostics.FileVersionInfo.GetVersionInfo(temp.Write("app.exe", content)).ProductVersion;
                Assert.AreEqual(File.ReadAllText(Path.Combine(folder.FullName, "version.txt")).Trim(), version);
            }
        }
    }
}
