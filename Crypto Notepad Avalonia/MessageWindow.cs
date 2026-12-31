using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System.Threading.Tasks;

namespace Crypto_Notepad
{
    /// <summary>
    /// Avalonia has no message box of its own
    /// </summary>
    class MessageWindow : Window
    {
        /// <summary>
        /// Returns the text of the pressed button, or null if the window is closed. The first button is the default one, the last one cancels
        /// </summary>
        public static Task<string> Ask(Window owner, string message, params string[] buttons)
        {
            MessageWindow window = new MessageWindow
            {
                Title = PublicVar.appName,
                SizeToContent = SizeToContent.WidthAndHeight,
                MaxWidth = 460,
                MinWidth = 260,
                CanResize = false,
                ShowInTaskbar = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            StackPanel buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
            for (int i = 0; i < buttons.Length; i++)
            {
                string text = buttons[i];
                Button button = new Button { Content = text, IsDefault = i == 0, IsCancel = i == buttons.Length - 1 };
                if (i == 0)
                {
                    button.Classes.Add("accent");
                }
                button.Click += (sender, e) => window.Close(text);
                buttonPanel.Children.Add(button);
            }
            window.Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 16,
                Children = { new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, buttonPanel }
            };
            return window.ShowDialog<string>(owner);
        }
    }
}
