using Crypto_Notepad.Properties;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class PasswordGeneratorFrom : PrivateForm
    {
        internal override AppIcon? TitleIcon => AppIcon.PasswordGenerator;

        readonly Settings settings = Settings.Default;
        readonly bool loaded;

        /// <param name="canUse">The window was opened to choose a new password</param>
        public PasswordGeneratorFrom(bool canUse = false)
        {
            InitializeComponent();
            useButton.Visible = canUse;
            if (canUse)
            {
                AcceptButton = useButton;
            }
            uppercaseCheckBox.Checked = settings.passwordGeneratorUppercase;
            // Only the characters that are not used anymore could be selected in the previous versions
            lowercaseCheckBox.Checked = settings.passwordGeneratorLowercase
                || !settings.passwordGeneratorUppercase && !settings.passwordGeneratorNumeric && !settings.passwordGeneratorSpecial;
            numericCheckBox.Checked = settings.passwordGeneratorNumeric;
            specialCheckBox.Checked = settings.passwordGeneratorSpecial;
            ambiguousCheckBox.Checked = settings.passwordGeneratorAvoidAmbiguous;
            SetNumber(lengthUpDown, settings.passwordGeneratorLength);
            SetNumber(minNumericUpDown, settings.passwordGeneratorMinNumeric);
            SetNumber(minSpecialUpDown, settings.passwordGeneratorMinSpecial);
            SetNumber(wordsUpDown, settings.passwordGeneratorWords);
            SetNumber(numberOfStringsUpDown, settings.passwordGeneratorNumberOfStrings);
            separatorTextBox.Text = settings.passwordGeneratorSeparator;
            capitalizeCheckBox.Checked = settings.passwordGeneratorCapitalize;
            addDigitCheckBox.Checked = settings.passwordGeneratorAddDigit;
            passphraseRadioButton.Checked = settings.passwordGeneratorPassphrase;
            passwordRadioButton.Checked = !settings.passwordGeneratorPassphrase;
            loaded = true;
            Generate();
        }

        #region Methods
        /// <summary>
        /// Returns null if the user has not chosen a password
        /// </summary>
        public static string ChoosePassword(Form owner)
        {
            using (PasswordGeneratorFrom passwordGeneratorFrom = new PasswordGeneratorFrom(true))
            {
                return passwordGeneratorFrom.ShowDialog(owner) == DialogResult.OK ? (string)passwordGeneratorFrom.passwordsListBox.SelectedItem : null;
            }
        }

        // Without the Use button the others stand at the right edge, as the last button always does
        private void MoveRowRight(params Button[] row)
        {
            int shift = useButton.Right - row.Last().Right;
            foreach (Button button in row)
            {
                button.Left += shift;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Scaling rounds every position on its own, so the right edges can differ by some pixels
            useButton.Left = passwordsListBox.Right - useButton.Width;
            if (!useButton.Visible)
            {
                MoveRowRight(generateButton, copyButton, copyAllButton);
            }
        }

        private static void SetNumber(NumericUpDown upDown, string value)
        {
            if (int.TryParse(value, out int number))
            {
                upDown.Value = Math.Max(upDown.Minimum, Math.Min(upDown.Maximum, number));
            }
        }

        private IPasswordRules GetRules()
        {
            if (passphraseRadioButton.Checked)
            {
                return new PassphraseRules
                {
                    WordCount = (int)wordsUpDown.Value,
                    Separator = separatorTextBox.Text,
                    CapitalLetters = capitalizeCheckBox.Checked,
                    AddDigit = addDigitCheckBox.Checked
                };
            }
            return new PasswordRules
            {
                Length = (int)lengthUpDown.Value,
                Uppercase = uppercaseCheckBox.Checked,
                Lowercase = lowercaseCheckBox.Checked,
                Digits = numericCheckBox.Checked,
                Special = specialCheckBox.Checked,
                MinDigits = (int)minNumericUpDown.Value,
                MinSpecial = (int)minSpecialUpDown.Value,
                AvoidAmbiguous = ambiguousCheckBox.Checked
            };
        }

        private void Generate()
        {
            if (!loaded)
            {
                return;
            }
            IPasswordRules rules = GetRules();
            bool valid = rules.Error == null;
            passwordsListBox.BeginUpdate();
            passwordsListBox.Items.Clear();
            if (valid)
            {
                passwordsListBox.Items.AddRange(Enumerable.Range(0, (int)numberOfStringsUpDown.Value).Select(i => (object)rules.Generate()).ToArray());
                passwordsListBox.SelectedIndex = 0;
            }
            passwordsListBox.EndUpdate();
            generateButton.Enabled = copyButton.Enabled = copyAllButton.Enabled = useButton.Enabled = valid;
            ShowStrength(rules);
        }

        private void ShowStrength(IPasswordRules rules)
        {
            if (rules.Error != null)
            {
                strengthLabel.ForeColor = WindowTheme.GetReadable(Color.Red);
                strengthLabel.Text = rules.Error;
                return;
            }
            double strength = rules.Strength;
            strengthLabel.ForeColor = WindowTheme.GetReadable(strength < 50 ? Color.Red : strength < 75 ? Color.Chocolate : Color.Green);
            strengthLabel.Text = "Strength: " + (strength < 50 ? "weak" : strength < 75 ? "medium" : strength < 110 ? "strong" : "very strong")
                + " (" + Math.Floor(strength) + " bits)";
        }

        private void Copy(string text, Control button)
        {
            if (!ClipboardHelper.TrySetText(text))
            {
                ClipboardHelper.ShowBusyMessage(this);
                return;
            }
            MainForm.StartClipboardTimer();
            passwordGeneratorToolTip.Show("Copied", button, 0, -button.Height, 1000);
        }
        #endregion


        #region Event Handlers
        private void Rules_Changed(object sender, EventArgs e)
        {
            passwordPanel.Visible = passwordRadioButton.Checked;
            passphrasePanel.Visible = passphraseRadioButton.Checked;
            minNumericUpDown.Enabled = numericCheckBox.Checked;
            minSpecialUpDown.Enabled = specialCheckBox.Checked;
            Generate();
        }

        // The value is changed only when the typing is finished, so a right number is applied at once
        private void UpDown_TextChanged(object sender, EventArgs e)
        {
            NumericUpDown upDown = (NumericUpDown)sender;
            if (loaded && int.TryParse(upDown.Text, out int number) && number >= upDown.Minimum && number <= upDown.Maximum)
            {
                upDown.Value = number;
            }
        }

        // Both buttons change when one of them is pressed
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                Rules_Changed(sender, e);
            }
        }

        private void GenerateButton_Click(object sender, EventArgs e)
        {
            Generate();
        }

        private void CopyButton_Click(object sender, EventArgs e)
        {
            Copy((string)passwordsListBox.SelectedItem, copyButton);
        }

        private void CopyAllButton_Click(object sender, EventArgs e)
        {
            Copy(string.Join(Environment.NewLine, passwordsListBox.Items.Cast<string>()), copyAllButton);
        }

        private void PasswordsListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyData == (Keys.Control | Keys.C) || e.KeyData == (Keys.Control | Keys.Insert)) && copyButton.Enabled)
            {
                CopyButton_Click(sender, e);
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void PasswordGeneratorFrom_FormClosing(object sender, FormClosingEventArgs e)
        {
            settings.passwordGeneratorPassphrase = passphraseRadioButton.Checked;
            settings.passwordGeneratorLength = lengthUpDown.Value.ToString();
            settings.passwordGeneratorUppercase = uppercaseCheckBox.Checked;
            settings.passwordGeneratorLowercase = lowercaseCheckBox.Checked;
            settings.passwordGeneratorNumeric = numericCheckBox.Checked;
            settings.passwordGeneratorSpecial = specialCheckBox.Checked;
            settings.passwordGeneratorMinNumeric = minNumericUpDown.Value.ToString();
            settings.passwordGeneratorMinSpecial = minSpecialUpDown.Value.ToString();
            settings.passwordGeneratorAvoidAmbiguous = ambiguousCheckBox.Checked;
            settings.passwordGeneratorWords = wordsUpDown.Value.ToString();
            settings.passwordGeneratorSeparator = separatorTextBox.Text;
            settings.passwordGeneratorCapitalize = capitalizeCheckBox.Checked;
            settings.passwordGeneratorAddDigit = addDigitCheckBox.Checked;
            settings.passwordGeneratorNumberOfStrings = numberOfStringsUpDown.Value.ToString();
            settings.Save();
        }
        #endregion
    }
}
