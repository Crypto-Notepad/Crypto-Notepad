using Microsoft.Win32;
using System;

namespace Crypto_Notepad
{
    /// <summary>
    /// The name and the number of the installed Windows, for bug reports
    /// </summary>
    static class WindowsVersion
    {
        private const int firstBuildOfWindows11 = 22000;

        public static string Name => GetName(Read("ProductName") as string, Environment.OSVersion.Version.Build);

        public static string Number => GetNumber(Environment.OSVersion.Version, Read("UBR") as int?);

        // Windows 11 has the name of Windows 10 in the registry
        internal static string GetName(string productName, int build)
        {
            if (string.IsNullOrEmpty(productName))
            {
                return "unknown";
            }
            return build >= firstBuildOfWindows11 ? productName.Replace("Windows 10", "Windows 11") : productName;
        }

        /// <param name="update">The number of the installed monthly update, only since Windows 10</param>
        internal static string GetNumber(Version version, int? update)
        {
            return version.ToString(3) + (update == null ? "" : "." + update);
        }

        private static object Read(string name)
        {
            try
            {
                using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Default))
                using (RegistryKey key = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    return key?.GetValue(name);
                }
            }
            catch (Exception ex) when (ex is System.Security.SecurityException || ex is UnauthorizedAccessException || ex is System.IO.IOException)
            {
                return null;
            }
        }
    }
}
