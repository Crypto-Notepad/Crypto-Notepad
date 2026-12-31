using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Crypto_Notepad
{
    /// <summary>
    /// Saves a file so that an interrupted saving can't destroy its previous content
    /// </summary>
    static class SafeFile
    {
        const int maxPathLength = 259;
        // In characters in Windows, in bytes in the other systems
        const int maxNameLength = 255;

        /// <summary>
        /// Returns the written content
        /// </summary>
        public static byte[] WriteAllText(string path, string text, Encoding encoding)
        {
            byte[] bytes = encoding.GetPreamble().Concat(encoding.GetBytes(text)).ToArray();
            WriteAllBytes(path, bytes);
            return bytes;
        }

        private static void WriteAllBytes(string path, byte[] bytes)
        {
            path = Path.GetFullPath(path);
            if (!File.Exists(path))
            {
                WriteNew(path, bytes);
                return;
            }
            // Replacing must not bypass the read-only attribute, the permissions and the locks of the file
            using (new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read)) { }

            string tempPath = GetTemporaryPath(path);
            try
            {
                WriteNew(tempPath, bytes);
#if AVALONIA
                // Only Windows keeps the permissions of the replaced file by itself
                if (!OperatingSystem.IsWindows())
                {
                    File.SetUnixFileMode(tempPath, File.GetUnixFileMode(path));
                }
#endif
            }
            catch (UnauthorizedAccessException)
            {
                // The file can be changed, but new files can't be created in its folder
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read))
                {
                    Write(stream, bytes);
                }
                return;
            }

            // Replacing a link would leave the file it points to unchanged
            bool isLink = (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
            if (isLink || !TryReplace(tempPath, path))
            {
                Overwrite(path, bytes, tempPath);
            }
        }

        /// <summary>
        /// Keeps the attributes and the permissions of the file. Returns false if the file is left unchanged
        /// </summary>
        private static bool TryReplace(string newPath, string path)
        {
            string previousPath = GetTemporaryPath(path);
            try
            {
                // Without a backup the file could be lost if the new one can't take its place
                File.Replace(newPath, path, previousPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is PlatformNotSupportedException)
            {
                if (!File.Exists(path) && File.Exists(previousPath))
                {
                    File.Move(previousPath, path);
                }
                return false;
            }
            TryDelete(previousPath);
            return true;
        }

        /// <summary>
        /// The new content is already saved in the temporary file, so it can't be lost
        /// </summary>
        private static void Overwrite(string path, byte[] bytes, string tempPath)
        {
            bool started = false;
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read))
                {
                    started = true;
                    Write(stream, bytes);
                }
            }
            catch (Exception ex) when (started)
            {
                throw new IOException(ex.Message + "\n\nThe file can be damaged. The new content is saved in the file:\n" + tempPath, ex);
            }
            catch
            {
                TryDelete(tempPath);
                throw;
            }
            TryDelete(tempPath);
        }

        private static void WriteNew(string path, byte[] bytes)
        {
            FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
            try
            {
                using (stream)
                {
                    Write(stream, bytes);
                }
            }
            catch
            {
                TryDelete(path);
                throw;
            }
        }

        private static void Write(FileStream stream, byte[] bytes)
        {
            stream.Write(bytes, 0, bytes.Length);
            stream.SetLength(bytes.Length);
            stream.Flush(true);
        }

        // The file has to be on the same disk, otherwise it can't replace the old one
        private static string GetTemporaryPath(string path)
        {
            string directory = Path.GetDirectoryName(path);
            string suffix = "~" + Path.GetRandomFileName().Substring(0, 8) + ".tmp";
            string name = Path.GetFileName(path) + suffix;
            bool tooLong = Encoding.UTF8.GetByteCount(name) > maxNameLength || Path.Combine(directory, name).Length > maxPathLength;
            return Path.Combine(directory, tooLong ? suffix : name);
        }

        private static void TryDelete(string path)
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    File.Delete(path);
                    return;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Thread.Sleep(50); // the file can be temporarily used by an antivirus
                }
            }
        }
    }
}
