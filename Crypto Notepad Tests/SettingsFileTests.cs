using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class SettingsFileTests
    {
        // Written by version 2.1.0
        private const string oldFile = "\uFEFF<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<Settings>\r\n  <Parameters>\r\n    <singleInstance>True</singleInstance>\r\n"
            + "    <windowLocation>128, 175</windowLocation>\r\n    <editorFont>Arial, 12pt, style=Bold</editorFont>\r\n    <statusPanelBackColor>240, 240, 240</statusPanelBackColor>\r\n"
            + "    <lockTimeout>\r\n    </lockTimeout>\r\n    <recentFiles>C:\\a &amp; b.cnp|C:\\Нотатки &lt;1&gt;.cnp</recentFiles>\r\n"
            + "    <passwordGeneratorSeparator> </passwordGeneratorSeparator>\r\n    <settingOfNewerVersion>5</settingOfNewerVersion>\r\n  </Parameters>\r\n</Settings>";

        [TestMethod]
        public void ReadsOldFile()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.settings");
                File.WriteAllText(path, oldFile, new UTF8Encoding(false));
                SettingsPropertyValueCollection values = Read(path);
                Assert.AreEqual(true, values["singleInstance"].PropertyValue);
                Assert.AreEqual(new Point(128, 175), values["windowLocation"].PropertyValue);
                Font font = (Font)values["editorFont"].PropertyValue;
                Assert.AreEqual("Arial 12 Bold", $"{font.Name} {font.Size} {font.Style}");
                Assert.AreEqual(Color.FromArgb(240, 240, 240), values["statusPanelBackColor"].PropertyValue);
                Assert.AreEqual("", values["lockTimeout"].PropertyValue);
                Assert.AreEqual("C:\\a & b.cnp|C:\\Нотатки <1>.cnp", values["recentFiles"].PropertyValue);
                Assert.AreEqual(" ", values["passwordGeneratorSeparator"].PropertyValue);
                Assert.AreEqual("LMB Click", values["openLinks"].PropertyValue, "not in the file");
            }
        }

        [TestMethod]
        public void NothingIsLostAfterSaving()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.settings");
                File.WriteAllText(path, oldFile, new UTF8Encoding(false));
                SettingsPropertyValueCollection before = Read(path);
                new PortableSettingsProvider(path).SetPropertyValues(null, before);
                Assert.IsTrue(PortableSettingsProvider.IsSaved);
                SettingsPropertyValueCollection after = Read(path);
                Assert.IsTrue(before.Count > 80);
                foreach (SettingsPropertyValue value in before)
                {
                    Assert.AreEqual(value.PropertyValue, after[value.Name].PropertyValue, value.Name);
                }
                Assert.AreEqual("5", new SettingsFile(path)["settingOfNewerVersion"]);

                // The way the previous versions read it
                XmlDocument document = new XmlDocument();
                document.Load(path);
                Assert.AreEqual("", document.SelectSingleNode("Settings/Parameters/lockTimeout").InnerText);
                Assert.AreEqual("C:\\a & b.cnp|C:\\Нотатки <1>.cnp", document.SelectSingleNode("Settings/Parameters/recentFiles").InnerText);
                Assert.AreEqual(1, Directory.GetFiles(Path.GetDirectoryName(path)).Length, "no temporary files");
            }
        }

        [TestMethod]
        [DataRow("<Settings><Parameters><theme>Dark</the", 2)]
        [DataRow("<Other></Other>", 2)]
        [DataRow("\0\0\0\0", 2)]
        [DataRow("", 1)]
        public void DamagedFileIsKept(string text, int files)
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.settings");
                File.WriteAllText(path, text);
                SettingsFile file = new SettingsFile(path);
                Assert.IsNull(file["theme"]);
                file["theme"] = "Light";
                Assert.IsTrue(file.TrySave());
                Assert.AreEqual("Light", new SettingsFile(path)["theme"]);
                Assert.AreEqual(files, Directory.GetFiles(Path.GetDirectoryName(path)).Length);
                if (files > 1)
                {
                    Assert.AreEqual(text, File.ReadAllText(path + ".damaged"));
                }
            }
        }

        [TestMethod]
        public void BusyFileIsNotOverwritten()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.settings");
                File.WriteAllText(path, oldFile, new UTF8Encoding(false));
                SettingsFile file;
                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    file = new SettingsFile(path);
                }
                file["theme"] = "Light";
                Assert.IsFalse(file.TrySave());
                Assert.AreEqual(oldFile.Substring(1), File.ReadAllText(path));
            }
        }

        [TestMethod]
        public void NewFile()
        {
            using (TempFolder folder = new TempFolder())
            {
                string path = folder.GetPath("a.settings");
                SettingsFile file = new SettingsFile(path);
                Assert.IsNull(file["theme"]);
                string[] values = { "", " ", "\t", "a\r\nb", "\"<&>'", "Нотатки 😀" };
                for (int i = 0; i < values.Length; i++)
                {
                    file["value" + i] = values[i];
                }
                Assert.IsTrue(file.TrySave());
                SettingsFile saved = new SettingsFile(path);
                CollectionAssert.AreEqual(values, values.Select((value, i) => saved["value" + i]).ToArray());
            }
        }

        private static SettingsPropertyValueCollection Read(string path)
        {
            return new PortableSettingsProvider(path).GetPropertyValues(null, new Settings().Properties);
        }
    }
}
