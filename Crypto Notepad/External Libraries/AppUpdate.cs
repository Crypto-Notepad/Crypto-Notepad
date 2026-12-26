using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Crypto_Notepad
{
    /// <summary>
    /// Downloads a new version of the app and puts it in the place of the running one.
    /// Windows doesn't allow overwriting or deleting a running app, but allows renaming it
    /// </summary>
    static class AppUpdate
    {
        const string defaultSource = "https://raw.githubusercontent.com/Crypto-Notepad/Crypto-Notepad/master/";
        const string versionName = "version.txt";
        const string archiveName = "Crypto-Notepad-Update.zip";
        const string checksumName = archiveName + ".sha256";
        const string newSuffix = ".new";
        const string oldSuffix = ".old";

        /// <summary>
        /// The new version has to be started when this one is closed
        /// </summary>
        public static bool RestartNeeded { get; set; }

        public static async Task<Version> GetLatestVersion(string source = defaultSource)
        {
            using (WebClient client = new WebClient())
            {
                return new Version((await client.DownloadStringTaskAsync(source + versionName)).Trim());
            }
        }

        /// <summary>
        /// Downloads the new version and saves it next to the app if its checksum is right
        /// </summary>
        public static async Task Download(string appPath, Version currentVersion, IProgress<int> progress, CancellationToken cancellation, string source = defaultSource)
        {
            string newPath = appPath + newSuffix;
            // There is no point in downloading if the app has no permission to write to its folder
            File.WriteAllBytes(newPath, new byte[0]);
            try
            {
                using (WebClient client = new WebClient())
                using (cancellation.Register(client.CancelAsync))
                {
                    string checksum = await client.DownloadStringTaskAsync(source + checksumName);
                    cancellation.ThrowIfCancellationRequested();
                    client.DownloadProgressChanged += (sender, e) => progress.Report(e.ProgressPercentage);
                    byte[] archive = await client.DownloadDataTaskAsync(source + archiveName);
                    cancellation.ThrowIfCancellationRequested();
                    File.WriteAllBytes(newPath, Unpack(archive, checksum));
                }
                // The server can still have the previous version for a few minutes after a release
                if (!Version.TryParse(FileVersionInfo.GetVersionInfo(newPath).ProductVersion, out Version newVersion) || newVersion <= currentVersion)
                {
                    throw new InvalidDataException();
                }
            }
            catch
            {
                TryDelete(newPath);
                throw;
            }
        }

        internal static byte[] Unpack(byte[] archive, string checksum)
        {
            string archiveChecksum;
            using (SHA256 sha256 = SHA256.Create())
            {
                archiveChecksum = BitConverter.ToString(sha256.ComputeHash(archive)).Replace("-", "");
            }
            // The format of sha256sum: the checksum, then the name of the file
            if (!string.Equals(checksum.Trim().Split(' ')[0], archiveChecksum, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException();
            }
            using (ZipArchive zip = new ZipArchive(new MemoryStream(archive)))
            {
                ZipArchiveEntry entry = zip.Entries.SingleOrDefault(item => item.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidDataException();
                using (Stream stream = entry.Open())
                using (MemoryStream content = new MemoryStream())
                {
                    stream.CopyTo(content);
                    return content.ToArray();
                }
            }
        }

        /// <summary>
        /// Puts the downloaded version in the place of the running one. If it's not possible, the running one stays in place
        /// </summary>
        public static void Install(string appPath)
        {
            string oldPath = appPath + oldSuffix;
            if (!TryDelete(oldPath))
            {
                // Another window of the previous version is open, or this one was already updated from another window
                throw new IOException("Close all windows of " + PublicVar.appName + " and open it again.");
            }
            File.Move(appPath, oldPath);
            try
            {
                File.Move(appPath + newSuffix, appPath);
            }
            catch
            {
                File.Move(oldPath, appPath);
                throw;
            }
        }

        /// <summary>
        /// Deletes the downloaded version that will not be installed
        /// </summary>
        public static void Cancel(string appPath)
        {
            TryDelete(appPath + newSuffix);
        }

        /// <summary>
        /// Deletes the previous version. It can still be closing, so there are several attempts
        /// </summary>
        public static async Task DeletePreviousVersion(string appPath)
        {
            string folder = Path.GetDirectoryName(appPath);
            // Versions before 2.1.0 were updated by a separate program
            string[] paths = { appPath + oldSuffix, Path.Combine(folder, "Updater.exe"), Path.Combine(folder, archiveName) };
            for (int attempt = 0; attempt < 20 && !paths.All(TryDelete); attempt++)
            {
                await Task.Delay(500);
            }
        }

        public static string GetErrorMessage(Exception ex, string appPath)
        {
            if (ex is WebException)
            {
                return "Downloading the update failed:\nConnection lost or the server is busy.";
            }
            if (ex is InvalidDataException)
            {
                return "The downloaded file is damaged, so the update is not installed.\nTry again later.";
            }
            if (ex is UnauthorizedAccessException)
            {
                return PublicVar.appName + " has no permission to change files in its folder:\n" + Path.GetDirectoryName(appPath) +
                    "\n\nRun it as administrator to update, or move it to another folder.";
            }
            return "The update is not installed:\n" + ex.Message;
        }

        private static bool TryDelete(string path)
        {
            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
