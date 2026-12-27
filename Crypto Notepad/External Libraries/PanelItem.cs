using System.Collections.Generic;
using System.Linq;

namespace Crypto_Notepad
{
    /// <summary>
    /// A button of the toolbar or a part of the status bar, the user can hide and move it
    /// </summary>
    sealed class PanelItem
    {
        private const string hiddenSign = "-";

        public PanelItem(string name, bool isVisible)
        {
            Name = name;
            IsVisible = isVisible;
        }

        /// <summary>
        /// The name in the settings
        /// </summary>
        public string Name { get; }

        public bool IsVisible { get; set; }

        /// <summary>
        /// The text for the user
        /// </summary>
        public string Text { get; set; }

        public AppIcon? Icon { get; set; }

        public override string ToString()
        {
            return Text ?? Name;
        }

        /// <param name="standard">The default value of the setting, it has all possible names</param>
        public static List<PanelItem> Parse(string text, string standard)
        {
            List<PanelItem> all = Parse(standard);
            List<PanelItem> items = new List<PanelItem>();
            foreach (PanelItem item in Parse(text))
            {
                if (all.Any(known => known.Name == item.Name) && items.All(other => other.Name != item.Name))
                {
                    items.Add(item);
                }
            }
            // Something new after an update must not change the panel of the user
            foreach (PanelItem item in all.Where(known => items.All(other => other.Name != known.Name)))
            {
                items.Add(new PanelItem(item.Name, false));
            }
            return items;
        }

        private static List<PanelItem> Parse(string text)
        {
            return text.Split(',').Select(part => part.Trim()).Where(part => part.Length > 0)
                .Select(part => new PanelItem(part.TrimStart(hiddenSign[0]), !part.StartsWith(hiddenSign))).ToList();
        }

        public static string ToString(IEnumerable<PanelItem> items)
        {
            return string.Join(",", items.Select(item => (item.IsVisible ? "" : hiddenSign) + item.Name));
        }
    }
}
