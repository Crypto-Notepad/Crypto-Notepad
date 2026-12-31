using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
#if !AVALONIA
using System.Windows.Forms;
#endif

namespace Crypto_Notepad
{
    /// <summary>
    /// A file that is needed together with the password to open an encrypted file
    /// </summary>
    class KeyFile
    {
        const int maxSize = 100 * 1024 * 1024;

        public string FilePath { get; }
        public byte[] Hash { get; }

        public KeyFile(string path)
        {
            FilePath = Path.GetFullPath(path);
            if (Path.GetExtension(FilePath).Equals(".cnp", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("A .cnp file can't be a key file, because it changes every time it is saved.");
            }
            using (FileStream stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (SHA512 sha = SHA512.Create())
            {
                if (stream.Length == 0)
                {
                    throw new InvalidDataException("The key file is empty.");
                }
                if (stream.Length > maxSize)
                {
                    throw new InvalidDataException("The key file is larger than 100 MB.");
                }
                Hash = sha.ComputeHash(stream);
            }
        }

        public bool IsSameFile(string path)
        {
            return FilePath.Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// False if the file is not available, for example on a disconnected disk
        /// </summary>
        public bool IsChanged()
        {
            KeyFile current = TryLoad(FilePath);
            return current != null && !current.Hash.SequenceEqual(Hash);
        }

        /// <summary>
        /// Returns null if the file can't be read
        /// </summary>
        public static KeyFile TryLoad(string path)
        {
            try
            {
                return string.IsNullOrEmpty(path) ? null : new KeyFile(path);
            }
            catch (Exception)
            {
                return null;
            }
        }

#if !AVALONIA
        /// <summary>
        /// Asks for a key file. Returns null if nothing is selected
        /// </summary>
        /// <param name="newKeyFile">The file will be used for encryption, not only to open an encrypted file</param>
        public static KeyFile Select(IWin32Window owner, bool newKeyFile)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Title = "Select a key file", Filter = "All files (*.*)|*.*" })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    return null;
                }
                try
                {
                    KeyFile keyFile = new KeyFile(dialog.FileName);
                    if (newKeyFile)
                    {
                        MsgBox.Show(owner, "Keep a copy of the key file in a safe place.\nIf it is lost or changed, the encrypted text can't be recovered.",
                            PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return keyFile;
                }
                catch (Exception ex)
                {
                    MsgBox.Show(owner, "Unable to use the key file:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
        }
#endif
    }
}
