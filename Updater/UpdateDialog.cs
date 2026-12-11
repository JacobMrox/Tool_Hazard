using System.Diagnostics;
using Tool_Hazard.UI;

namespace Tool_Hazard.Updater
{
    /// <summary>
    /// Shows an available update with its release notes and a download progress
    /// bar, and performs the one-click update (download, replace, restart).
    /// </summary>
    internal sealed class UpdateDialog : Form
    {
        private readonly ReleaseInfo _release;
        private readonly Label _versionLabel = new();
        private readonly TextBox _notesBox = new();
        private readonly LinkLabel _releaseLink = new();
        private readonly ProgressBar _progressBar = new();
        private readonly Label _statusLabel = new();
        private readonly Button _updateButton = new();
        private readonly Button _laterButton = new();

        private UpdateDialog(ReleaseInfo release)
        {
            _release = release;
            BuildLayout();
            Populate(release);
            FluentTheme.Apply(this);
        }

        /// <summary>Menu path: reports the outcome (up to date, update available, or error).</summary>
        public static async Task CheckManuallyAsync(IWin32Window owner)
        {
            try
            {
                ReleaseInfo? release = await UpdateService.GetLatestReleaseAsync();
                if (release is null)
                {
                    MessageBox.Show(owner,
                        $"No releases have been published yet.\n\n{UpdateService.ReleasesPage}",
                        "Check for Updates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (release.Version is null ||
                    !UpdateService.IsNewer(release.Version, UpdateService.CurrentVersion))
                {
                    MessageBox.Show(owner,
                        $"You are running the latest version ({UpdateService.CurrentVersionText}).\n\n" +
                        $"Latest release: {release.TagName}",
                        "Check for Updates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var dialog = new UpdateDialog(release);
                dialog.ShowDialog(owner);
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner,
                    $"Update check failed:\n\n{ex.Message}",
                    "Check for Updates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Startup path: stays silent unless an update is actually available.</summary>
        public static async Task CheckAtStartupAsync(IWin32Window owner)
        {
            try
            {
                ReleaseInfo? release = await UpdateService.GetLatestReleaseAsync();
                if (release?.Version is null ||
                    !UpdateService.IsNewer(release.Version, UpdateService.CurrentVersion))
                    return;

                using var dialog = new UpdateDialog(release);
                dialog.ShowDialog(owner);
            }
            catch
            {
                // Offline or rate-limited at startup is not something the user needs to see.
            }
        }

        private void BuildLayout()
        {
            Text = "Tool Hazard Update";
            ClientSize = new Size(580, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            var header = new Label
            {
                Text = "An update is available",
                Font = new Font(Font.FontFamily, 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            _versionLabel.AutoSize = true;
            _versionLabel.Location = new Point(16, 44);

            var notesCaption = new Label
            {
                Text = "What's new:",
                AutoSize = true,
                Location = new Point(16, 74)
            };

            _notesBox.Location = new Point(16, 96);
            _notesBox.Size = new Size(548, 220);
            _notesBox.Multiline = true;
            _notesBox.ReadOnly = true;
            _notesBox.ScrollBars = ScrollBars.Vertical;
            _notesBox.WordWrap = true;
            _notesBox.BackColor = SystemColors.Window;
            _notesBox.BorderStyle = BorderStyle.FixedSingle;

            _releaseLink.AutoSize = true;
            _releaseLink.Location = new Point(16, 326);
            _releaseLink.Text = "Open the release page on GitHub";
            _releaseLink.LinkClicked += (_, _) => OpenReleasePage();

            _statusLabel.AutoSize = true;
            _statusLabel.Location = new Point(16, 358);
            _statusLabel.Text = "";

            _progressBar.Location = new Point(16, 382);
            _progressBar.Size = new Size(548, 18);
            _progressBar.Visible = false;

            _laterButton.Text = "Later";
            _laterButton.Size = new Size(110, 32);
            _laterButton.Location = new Point(454, 420);
            _laterButton.DialogResult = DialogResult.Cancel;

            _updateButton.Text = "Update Now";
            _updateButton.Size = new Size(110, 32);
            _updateButton.Location = new Point(334, 420);
            _updateButton.Click += UpdateButton_Click;

            AcceptButton = _updateButton;
            CancelButton = _laterButton;

            Controls.AddRange(new Control[]
            {
                header, _versionLabel, notesCaption, _notesBox, _releaseLink,
                _statusLabel, _progressBar, _updateButton, _laterButton
            });
        }

        private void Populate(ReleaseInfo release)
        {
            _versionLabel.Text =
                $"Installed: {UpdateService.CurrentVersionText}      Latest: {release.DisplayVersion}";
            _notesBox.Text = string.IsNullOrWhiteSpace(release.Body)
                ? "(No release notes were published for this version.)"
                : release.Body;
            _notesBox.SelectionStart = 0;

            if (UpdateService.SelectAsset(release) is null)
                _updateButton.Text = "Open Releases";
        }

        private async void UpdateButton_Click(object? sender, EventArgs e)
        {
            ReleaseAsset? asset = UpdateService.SelectAsset(_release);
            if (asset is null)
            {
                OpenReleasePage();
                return;
            }

            _updateButton.Enabled = false;
            _laterButton.Enabled = false;
            _progressBar.Visible = true;
            _progressBar.Value = 0;
            _statusLabel.Text = $"Downloading {asset.Name}...";

            string archive = Path.Combine(Path.GetTempPath(), "ToolHazard-update", asset.Name);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(archive)!);
                var progress = new Progress<double>(
                    value => _progressBar.Value = Math.Clamp((int)(value * 100), 0, 100));
                await UpdateService.DownloadAsync(asset, archive, progress);

                _statusLabel.Text = "Installing update and restarting Tool Hazard...";
                UpdateService.StartApplyAndRestart(archive, AppContext.BaseDirectory);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"The update could not be installed:\n\n{ex.Message}\n\n" +
                    $"You can download it manually from:\n{UpdateService.ReleasesPage}",
                    "Tool Hazard Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _statusLabel.Text = "Update failed.";
                _progressBar.Visible = false;
                _updateButton.Enabled = true;
                _laterButton.Enabled = true;
            }
        }

        private void OpenReleasePage()
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = _release.HtmlUrl, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to open the release page:\n{ex.Message}",
                    "Tool Hazard Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
