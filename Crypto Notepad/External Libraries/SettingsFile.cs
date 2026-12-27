using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace Crypto_Notepad
{
    /// <summary>
    /// The names and the values of the settings. The format is the same in all versions of the app, so any of them can read the file
    /// </summary>
    sealed class SettingsFile
    {
        private const string rootName = "Settings";
        private const string listName = "Parameters";

        private readonly string path;
        private readonly Dictionary<string, string> values = new Dictionary<string, string>();
        private bool isUnread; // the file exists, but it couldn't be read, so it must not be overwritten
        private string savedText;

        public SettingsFile(string path)
        {
            this.path = path;
            Load();
        }

        /// <summary>
        /// Null: the setting is not saved yet. The settings of newer versions are also kept
        /// </summary>
        public string this[string name]
        {
            get => values.TryGetValue(name, out string value) ? value : null;
            set => values[name] = value ?? "";
        }

        /// <summary>
        /// Returns false if the file can't be written
        /// </summary>
        public bool TrySave()
        {
            if (isUnread)
            {
                return false;
            }
            try
            {
                string text = GetText();
                if (text != savedText || !File.Exists(path))
                {
                    SafeFile.WriteAllText(path, text, Encoding.UTF8);
                    savedText = text;
                }
                return true;
            }
            catch (Exception ex) when (IsFileError(ex) || ex is ArgumentException) // a value has characters that are not allowed in XML
            {
                return false;
            }
        }

        private void Load()
        {
            const int attempts = 10;
            for (int attempt = 1; File.Exists(path); attempt++)
            {
                try
                {
                    Parse(File.ReadAllText(path));
                    return;
                }
                catch (XmlException)
                {
                    values.Clear();
                    KeepDamagedFile();
                    return;
                }
                catch (Exception ex) when (IsFileError(ex))
                {
                    if (attempt == attempts)
                    {
                        isUnread = true;
                        return;
                    }
                    Thread.Sleep(50); // the file can be temporarily used by an antivirus or by another window of the app
                }
            }
        }

        private void Parse(string text)
        {
            XElement root = XDocument.Parse(text, LoadOptions.PreserveWhitespace).Root;
            if (root.Name != rootName)
            {
                throw new XmlException();
            }
            foreach (XElement element in root.Elements(listName).Elements())
            {
                // The previous versions saved an empty value as a line break with spaces
                bool isEmpty = string.IsNullOrWhiteSpace(element.Value) && element.Value.Contains("\n");
                values[element.Name.LocalName] = isEmpty ? "" : element.Value;
            }
        }

        private string GetText()
        {
            StringBuilder text = new StringBuilder();
            XmlWriterSettings format = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true, NewLineHandling = NewLineHandling.Entitize };
            using (XmlWriter writer = XmlWriter.Create(text, format))
            {
                new XElement(rootName, new XElement(listName, values.Select(value => new XElement(value.Key, value.Value)))).Save(writer);
            }
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n" + text;
        }

        // The settings can be restored by hand
        private void KeepDamagedFile()
        {
            try
            {
                if (new FileInfo(path).Length > 0)
                {
                    File.Copy(path, path + ".damaged", true);
                }
            }
            catch (Exception ex) when (IsFileError(ex))
            {
            }
        }

        private static bool IsFileError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException;
        }
    }
}
