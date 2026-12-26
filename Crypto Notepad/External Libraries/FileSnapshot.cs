using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Crypto_Notepad
{
    enum FileChange
    {
        None,
        Changed,
        Deleted
    }

    /// <summary>
    /// Remembers the content of the opened file to find out if another program has changed it
    /// </summary>
    class FileSnapshot
    {
        private readonly string path;
        private readonly long length;
        private readonly byte[] hash;

        public FileSnapshot(string path, byte[] content)
        {
            this.path = Path.GetFullPath(path);
            length = content.Length;
            using (SHA256 sha = SHA256.Create())
            {
                hash = sha.ComputeHash(content);
            }
        }

        public bool IsSameFile(string otherPath)
        {
            return path.Equals(Path.GetFullPath(otherPath), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The time of the last change is not used, because cloud storage clients can change it without changing the content
        /// </summary>
        public FileChange GetChange()
        {
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (SHA256 sha = SHA256.Create())
                {
                    return stream.Length == length && sha.ComputeHash(stream).SequenceEqual(hash) ? FileChange.None : FileChange.Changed;
                }
            }
            catch (FileNotFoundException)
            {
                return FileChange.Deleted;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return FileChange.None; // the file or its disk is not available, saving shows the reason
            }
        }
    }
}
