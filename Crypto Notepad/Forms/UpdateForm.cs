using System;
using System.Threading;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Downloads the new version and shows the progress. OK: it's ready to be installed
    /// </summary>
    public partial class UpdateForm : ScaledForm
    {
        readonly CancellationTokenSource cancellation = new CancellationTokenSource();

        /// <summary>
        /// Why the new version is not downloaded, null if there was no error
        /// </summary>
        public Exception Error { get; private set; }

        public UpdateForm(string version)
        {
            InitializeComponent();
            Text = PublicVar.appName;
            messageLabel.Text = "Downloading version " + version + "...";
        }

        private async void UpdateForm_Shown(object sender, EventArgs e)
        {
            Progress<int> progress = new Progress<int>(value =>
            {
                if (!IsDisposed)
                {
                    progressBar.Value = value;
                }
            });
            try
            {
                await AppUpdate.Download(Application.ExecutablePath, new Version(Application.ProductVersion), progress, cancellation.Token);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                if (!cancellation.IsCancellationRequested)
                {
                    Error = ex;
                    DialogResult = DialogResult.Abort;
                }
            }
        }

        private void UpdateForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
            {
                cancellation.Cancel();
            }
        }
    }
}
