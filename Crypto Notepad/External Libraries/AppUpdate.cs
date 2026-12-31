using Crypto_Notepad.Properties;
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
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
        const string defaultSource = "https://raw.githubusercontent.com/Crypto-Notepad/Crypto-Notepad/main/";
        const string versionName = "version.txt";
        const string archiveName = "Crypto-Notepad-Update.zip";
        const string checksumName = archiveName + ".sha256";
        const string newSuffix = ".new";
        const string oldSuffix = ".old";

        // Without an answer or without new data
        internal static TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        private static readonly HttpClient httpClient = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            HttpClient client = new HttpClient
            {
                Timeout = Timeout
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Crypto-Notepad");
            return client;
        }

        /// <summary>
        /// The new version has to be started when this one is closed
        /// </summary>
        public static bool RestartNeeded { get; set; }

        public static async Task<Version> GetLatestVersion(string source = defaultSource, CancellationToken cancellation = default)
        {
            string versionText = await DownloadStringAsync(source + versionName, cancellation);
            return new Version(versionText.Trim());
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
                string checksum = await DownloadStringAsync(source + checksumName, cancellation);
                cancellation.ThrowIfCancellationRequested();
                byte[] archive = await DownloadBytesAsync(source + archiveName, progress, cancellation);
                cancellation.ThrowIfCancellationRequested();
                File.WriteAllBytes(newPath, Unpack(archive, checksum));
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

        private static async Task<string> DownloadStringAsync(string url, CancellationToken cancellation)
        {
            Uri uri = new Uri(url);
            if (uri.IsFile)
            {
                cancellation.ThrowIfCancellationRequested();
                try
                {
                    return File.ReadAllText(uri.LocalPath);
                }
                catch (IOException ex)
                {
                    throw new HttpRequestException(ex.Message, ex);
                }
            }
            using (HttpResponseMessage response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseContentRead, cancellation).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        private static async Task<byte[]> DownloadBytesAsync(string url, IProgress<int> progress, CancellationToken cancellation)
        {
            Uri uri = new Uri(url);
            if (uri.IsFile)
            {
                cancellation.ThrowIfCancellationRequested();
                try
                {
                    byte[] bytes = File.ReadAllBytes(uri.LocalPath);
                    progress?.Report(100);
                    return bytes;
                }
                catch (IOException ex)
                {
                    throw new HttpRequestException(ex.Message, ex);
                }
            }
            using (HttpResponseMessage response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellation).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                long? totalBytes = response.Content.Headers.ContentLength;
                using (Stream contentStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (MemoryStream memory = new MemoryStream())
                {
                    byte[] buffer = new byte[8192];
                    long totalRead = 0;
                    int lastPercent = -1;
                    int read;
                    while ((read = await ReadAsync(contentStream, buffer, cancellation).ConfigureAwait(false)) > 0)
                    {
                        memory.Write(buffer, 0, read);
                        totalRead += read;
                        if (totalBytes.HasValue && totalBytes.Value > 0 && progress != null)
                        {
                            int percent = (int)Math.Min(100, (totalRead * 100) / totalBytes.Value);
                            if (percent != lastPercent)
                            {
                                lastPercent = percent;
                                progress.Report(percent);
                            }
                        }
                    }
                    if (totalBytes.HasValue && totalRead < totalBytes.Value)
                    {
                        throw new HttpRequestException("The connection was closed too early.");
                    }
                    return memory.ToArray();
                }
            }
        }

        // The timeout of HttpClient ends when the headers are received, and the stream can't be canceled while it waits for data
        private static async Task<int> ReadAsync(Stream stream, byte[] buffer, CancellationToken cancellation)
        {
            Task<int> read = stream.ReadAsync(buffer, 0, buffer.Length, cancellation);
            using (CancellationTokenSource delay = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
            {
                if (await Task.WhenAny(read, Task.Delay(Timeout, delay.Token)).ConfigureAwait(false) != read)
                {
                    _ = read.ContinueWith(task => task.Exception, TaskContinuationOptions.OnlyOnFaulted);
                    cancellation.ThrowIfCancellationRequested();
                    throw new HttpRequestException("The server has stopped sending data.");
                }
                delay.Cancel();
            }
            try
            {
                return await read.ConfigureAwait(false);
            }
            catch (IOException ex)
            {
                throw new HttpRequestException(ex.Message, ex);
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
                throw new IOException(string.Format(Strings.UpdateCloseAllWindows, PublicVar.appName));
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
            if (ex is HttpRequestException || ex is WebException || ex is TaskCanceledException)
            {
                return Strings.UpdateDownloadFailed;
            }
            if (ex is InvalidDataException)
            {
                return Strings.UpdateFileDamaged;
            }
            if (ex is UnauthorizedAccessException)
            {
                return string.Format(Strings.UpdateNoPermission, PublicVar.appName, Path.GetDirectoryName(appPath));
            }
            return string.Format(Strings.UpdateNotInstalled, ex.Message);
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
