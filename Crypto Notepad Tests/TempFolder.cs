using System;
using System.IO;

namespace Crypto_Notepad.Tests
{
    sealed class TempFolder : IDisposable
    {
        private readonly string path = Path.Combine(Path.GetTempPath(), "Crypto Notepad Tests " + Guid.NewGuid());

        public TempFolder()
        {
            Directory.CreateDirectory(path);
        }

        public string GetPath(string name)
        {
            return Path.Combine(path, name);
        }

        public string Write(string name, params byte[] bytes)
        {
            File.WriteAllBytes(GetPath(name), bytes);
            return GetPath(name);
        }

        public void Dispose()
        {
            Directory.Delete(path, true);
        }
    }
}
