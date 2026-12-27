using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Keeps the settings next to the app, Windows would keep them in the folder of the user
    /// </summary>
    public class PortableSettingsProvider : SettingsProvider
    {
        private readonly SettingsFile file;

        public PortableSettingsProvider() : this(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), PublicVar.appName + ".settings"))
        {
        }

        internal PortableSettingsProvider(string path)
        {
            file = new SettingsFile(path);
        }

        /// <summary>
        /// False if the last changes couldn't be written to the file
        /// </summary>
        public static bool IsSaved { get; private set; } = true;

        public override string ApplicationName { get; set; } = PublicVar.appName;

        public override void Initialize(string name, NameValueCollection config)
        {
            base.Initialize(nameof(PortableSettingsProvider), config);
        }

        public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties)
        {
            SettingsPropertyValueCollection values = new SettingsPropertyValueCollection();
            foreach (SettingsProperty property in properties)
            {
                values.Add(new SettingsPropertyValue(property) { SerializedValue = file[property.Name] ?? property.DefaultValue, IsDirty = false });
            }
            return values;
        }

        public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values)
        {
            foreach (SettingsPropertyValue value in values)
            {
                file[value.Name] = value.SerializedValue as string;
            }
            IsSaved = file.TrySave();
        }
    }
}
