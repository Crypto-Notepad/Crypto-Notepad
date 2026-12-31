using Crypto_Notepad.Properties;
using System.Configuration;

namespace Crypto_Notepad
{
    /// <summary>
    /// Returns the settings of the settings window to the default values. Themes of the user, recent files and settings of other windows are kept
    /// </summary>
    static class DefaultSettings
    {
        private static readonly string[] names =
        {
            nameof(Settings.autoCheckUpdate), nameof(Settings.openLastFile), nameof(Settings.singleInstance),
            nameof(Settings.trayMenu), nameof(Settings.minimizeToTray), nameof(Settings.closeToTray),
            nameof(Settings.openTxtUnencrypted), nameof(Settings.saveUnencrypted), nameof(Settings.openFromAppFolder),
            nameof(Settings.explorerIntegrate), nameof(Settings.explorerAssociate), nameof(Settings.explorerSendTo),
            nameof(Settings.mainMenuVisible), nameof(Settings.menuIcons), nameof(Settings.shortcutKeys),
            nameof(Settings.toolbarVisible), nameof(Settings.toolbarBorder), nameof(Settings.toolbarCloseButton), nameof(Settings.searchPanelBorder),
            nameof(Settings.statusPanelVisible), nameof(Settings.statusPanelPosition), nameof(Settings.statusPanelLength), nameof(Settings.statusPanelLines), nameof(Settings.statusPanelModified),
            nameof(Settings.statusPanelSize), nameof(Settings.statusPanelReadonly), nameof(Settings.statusPanelWordWrap),
            nameof(Settings.statusPanelPasteboard), nameof(Settings.statusPanelClipboard),
            nameof(Settings.toolbarItems), nameof(Settings.statusPanelItems),
            nameof(Settings.editorFont), nameof(Settings.editorBorder), nameof(Settings.editorPaddingLeft),
            nameof(Settings.editorTabWidth), nameof(Settings.openLinks), nameof(Settings.insertKey),
            nameof(Settings.autoLock), nameof(Settings.lockTimeout), nameof(Settings.clearClipboardAtClose), nameof(Settings.clipboardClearTime),
            nameof(Settings.hideFromScreenshots), nameof(Settings.rememberKeyFile), nameof(Settings.keyFilePath),
            nameof(Settings.HashAlgorithm), nameof(Settings.KeySize), nameof(Settings.PasswordIterations), nameof(Settings.encryptionHint)
        };

        public static void Restore(Settings settings)
        {
            Restore(settings, names);
            settings.iconSet = Icons.Classic;
            Theme.Select(settings, Theme.Light.Name);
        }

        public static void Restore(Settings settings, params string[] names)
        {
            foreach (string name in names)
            {
                settings[name] = new SettingsPropertyValue(settings.Properties[name]).PropertyValue;
            }
        }
    }
}
