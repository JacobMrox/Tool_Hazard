using Tool_Hazard.Biohazard;
using System.Diagnostics;
using System.Reflection;
using System.Linq;
using System.Media;
using System.Text;
using System.Text.Json;
using Tool_Hazard.Biohazard;
using Tool_Hazard.Biohazard.emd;
using Tool_Hazard.Biohazard.GCA;
using Tool_Hazard.Biohazard.GCA;
using Tool_Hazard.Biohazard.RDT;
using Tool_Hazard.Biohazard.RE4;
using Tool_Hazard.Forms;
using Tool_Hazard.Localization;
using Tool_Hazard.Nintendo;
using Tool_Hazard.Sony_PS1;
using Tool_Hazard.Updater;
using Tool_Hazard.White_Day;
using Tool_Hazard.Biohazard;
using Tool_Hazard.Biohazard.Model;
using Tool_Hazard.Biohazard.RE0;

namespace Tool_Hazard
{
    public partial class Main : Form
    {
        private readonly ushort[] SonnoriLz77Key = { 0xFF21, 0x834F, 0x675F, 0x0034, 0xF237, 0x815F, 0x4765, 0x0233 };
        private readonly Encoding EucKr;
        public static Main Instance { get; private set; }
        //private NopCompression selectedCompression = NopCompression.None;

        //Other C# files to use functions from should be defined here, so we can use them in Form1/Main.cs/Main Window??
        //Rebirth Manager
        private readonly RebirthManager rebirth = new RebirthManager();
        private BioVersion CurrentBioVersion;
        private ToolStripMenuItem? _languageMenu;

    private readonly Panel _gameDescriptionPanel = new()
    {
        Dock = DockStyle.Bottom,
        Height = 26,
        Padding = new Padding(8, 4, 8, 4),
        BackColor = SystemColors.ControlLight
    };
    private readonly Label _gameDescriptionLabel = new() { AutoSize = true, Text = "Hover over a game menu for details." };
    private readonly System.Windows.Forms.Timer _gameDescriptionTimer = new() { Interval = 40 };
    private int _gameDescriptionOffset;
    private string _gameDescriptionText = "Hover over a game menu for details.";
    private string _descriptionSource = "Hover over a game menu for details.";
    private bool _descriptionScroll;
    private bool _hoveringGameMenu;
    private string _lastStatusText = "Ready";
        public Main()
        {
            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                EucKr = Encoding.GetEncoding("EUC-KR");
            }
            catch
            {
                // fallback to UTF-8 if EUC-KR not available
                EucKr = Encoding.UTF8;
                MessageBox.Show("EUC-KR encoding not available. Using UTF-8 instead. Korean filenames may appear incorrect.",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            InitializeComponent();
            UpdateStatus("Ready");

            // Remove tooltips from main game menus and show a scrolling description instead.
            menuStrip1.ShowItemToolTips = false;
            statusStrip1.Visible = false;
            foreach (var m in new[] { toolStripMenuItem1, bIO151997ToolStripMenuItem, bIO2RE21998ToolStripMenuItem, bIORE31999ToolStripMenuItem, rESURVVBIOGUNSURVToolStripMenuItem, rECVBIOCV2000ToolStripMenuItem, whiteDayToolStripMenuItem, rEmake2002ToolStripMenuItem, rE42005ToolStripMenuItem })
            {
                m.AutoToolTip = false;
                m.ToolTipText = string.Empty;
            }

            _gameDescriptionPanel.Controls.Add(_gameDescriptionLabel);
            Controls.Add(_gameDescriptionPanel);
            _gameDescriptionTimer.Tick += (_, _) => ScrollGameDescription();

            var gameDescriptions = new (ToolStripMenuItem menu, string text)[]
            {
                (fileToolStripMenuItem, "File operations such as exit."),
                (toolStripMenuItem1, "Handle and manage file formats utilized by Biohazard / Resident Evil (1996) and its subsequent releases Directors Cut and Dual Shock (1998)."),
                (bIO151997ToolStripMenuItem, "Handle and manage file formats utilized by Biohazard 1.5 (1997 prototype)."),
                (bIO2RE21998ToolStripMenuItem, "Handle and manage file formats utilized by Biohazard 2 / Resident Evil 2 (1998) and its subsequent releases such as Dual Shock (1998) and Sourcenext (2006)."),
                (bIORE31999ToolStripMenuItem, "Handle and manage file formats utilized by Biohazard 3 / Resident Evil 3 (1999)."),
                (rESURVVBIOGUNSURVToolStripMenuItem, "Handle and manage file formats utilized by Resident Evil Survivor / Biohazard Gun Survivor (2000)."),
                (rECVBIOCV2000ToolStripMenuItem, "Handle and manage file formats utilized by Resident Evil CODE: Veronica / Biohazard CODE: Veronica (2000)."),
                (whiteDayToolStripMenuItem, "Handle and manage file formats utilized by White Day: A Labyrinth Named School (2001)."),
                (rEmake2002ToolStripMenuItem, "Handle and manage file formats utilized by Resident Evil (REmake) (2002)."),
                (rE42005ToolStripMenuItem, "Handle and manage file formats utilized by Resident Evil 4 / Biohazard 4 (2005)."),
                (toolStripMenuItem2, "Extra tools and utilities."),
                (helpToolStripMenuItem, "Settings and application options."),
            };
            foreach (var (menu, text) in gameDescriptions)
            {
                menu.MouseEnter += (_, _) => { _hoveringGameMenu = true; SetDescription(text, true); };
                menu.MouseLeave += (_, _) => { _hoveringGameMenu = false; SetDescription(_lastStatusText, false); };
            }
            SetDescription("Hover over a game menu for details.", false);

            // Unified RE audio tools.
            xWBToolStripMenuItem.Enabled = true;
            xWBToolStripMenuItem.Text = "Tool Hazard Sound Player (SAP / VH-VB / XWB)";
            xWBToolStripMenuItem.Click += (_, _) => new ToolHazardSoundPlayerForm().Show(this);

            // Enable Sourcenext 1.1.0 patch installers (open official download pages).
            installPatch110ToolStripMenuItem.Click += (_, _) =>
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://classicrebirth.com/index.php/download/biohazard-2-sourcenext-1-1-0-patch/",
                    UseShellExecute = true
                });
            installPatch110ToolStripMenuItem1.Click += (_, _) =>
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://classicrebirth.com/index.php/download/biohazard-3-sourcenext-1-1-0-patch/",
                    UseShellExecute = true
                });

            // Resident Evil Survivor PC stores enemies in paired NAB/NAC files,
            // while scene characters/NPCs use PlayStation HMD containers.
            nACNABPCToolStripMenuItem.Enabled = true;
            nACNABPCToolStripMenuItem.Text = "NAB / NAC / HMD Model Viewer";
            nACNABPCToolStripMenuItem.Click += (_, _) => new BiohazardModelViewerForm().Show(this);

            // The PC release ships its game data in InstallShield cabinets on the
            // disc image. Extract them so the viewers above have files to open.
            var survivorDiscExtractorMenuItem = new ToolStripMenuItem("Extract Game Data from Disc Image (.BIN/.ISO)...");
            survivorDiscExtractorMenuItem.Click += SurvivorDiscExtractorMenuItem_Click;
            rESURVVBIOGUNSURVToolStripMenuItem.DropDownItems.Add(survivorDiscExtractorMenuItem);

            var tplExplorerMenuItem = new ToolStripMenuItem("TPL Explorer (UHD refs / GC-Wii)");
            tplExplorerMenuItem.Click += (_, _) => new TplExplorerForm().Show(this);
            rE42005ToolStripMenuItem.DropDownItems.Add(tplExplorerMenuItem);

            // RE4 BIN/TPL/PACK viewer.
            // The BIN menu item was previously disabled; enable it and route it
            // to the unified Model Viewer, which now dispatches RE4 formats.
            bINPC2014ToolStripMenuItem.Enabled = true;
            bINPC2014ToolStripMenuItem.Text = "BIN / TPL / PACK Model Viewer";
            bINPC2014ToolStripMenuItem.Click += (_, _) => new BiohazardModelViewerForm().Show(this);

            // Resident Evil 0 (GameCube / Wii) archive and compression tools.
            var re0Menu = new ToolStripMenuItem("RE0 (GC/Wii)");
            var re0ArcExtract = new ToolStripMenuItem("Extract ARC...");
            re0ArcExtract.Click += Re0ArcExtract_Click;
            var re0ArcExtractAlz = new ToolStripMenuItem("Extract ARC (decompress ALZ entries)...");
            re0ArcExtractAlz.Click += Re0ArcExtractAlz_Click;
            var re0ArcPack = new ToolStripMenuItem("Repack ARC...");
            re0ArcPack.Click += Re0ArcPack_Click;
            var re0MhpExtract = new ToolStripMenuItem("Extract MHP Background Images...");
            re0MhpExtract.Click += Re0MhpExtract_Click;
            var re0AlzDecompress = new ToolStripMenuItem("Decompress ALZ / LZ...");
            re0AlzDecompress.Click += Re0AlzDecompress_Click;
            var re0AlzCompress = new ToolStripMenuItem("Compress ALZ / LZ...");
            re0AlzCompress.Click += Re0AlzCompress_Click;
            re0Menu.DropDownItems.AddRange(new ToolStripItem[]
            {
                re0ArcExtract, re0ArcExtractAlz, re0ArcPack,
                new ToolStripSeparator(),
                re0MhpExtract,
                new ToolStripSeparator(),
                re0AlzDecompress, re0AlzCompress
            });
            int remakeIndex = menuStrip1.Items.IndexOf(rEmake2002ToolStripMenuItem);
            menuStrip1.Items.Insert(
                remakeIndex < 0 ? menuStrip1.Items.Count : remakeIndex + 1, re0Menu);

            // Game Boost — PC performance & gaming optimizer (user + elevated PowerShell scripts).
            var gameBoostMenuItem = new ToolStripMenuItem("Game Boost");
            var gameBoostOpen = new ToolStripMenuItem("Open Game Boost Panel...");
            gameBoostOpen.Click += (_, _) => new GameBoostForm().Show(this);
            var gameBoostClean = new ToolStripMenuItem("Clean Temp Files");
            gameBoostClean.Click += async (_, _) =>
            {
                var (freed, _) = await Task.Run(Tool_Hazard.GameBoost.GameBoostService.CleanTemp);
                UpdateStatus($"Game Boost: cleaned {(freed / 1024 / 1024):N0} MB of temp files");
            };
            var gameBoostRevert = new ToolStripMenuItem("Revert Everything");
            gameBoostRevert.Click += async (_, _) =>
            {
                var result = await Tool_Hazard.GameBoost.GameBoostService.RevertAllAsync();
                UpdateStatus(result.Applied.Count == 0
                    ? "Game Boost: nothing recorded to revert"
                    : $"Game Boost: reverted {result.Applied.Count} change(s)");
            };
            var gameBoostReport = new ToolStripMenuItem("Save System Report...");
            gameBoostReport.Click += (_, _) =>
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "Text (*.txt)|*.txt|All files (*.*)|*.*",
                    FileName = $"tool-hazard-gameboost-{DateTime.Now:yyyyMMdd-HHmm}.txt"
                };
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                File.WriteAllText(dialog.FileName, Tool_Hazard.GameBoost.GameBoostService.BuildReport());
                UpdateStatus($"Game Boost: report saved to {Path.GetFileName(dialog.FileName)}");
            };
            var gameBoostScripts = new ToolStripMenuItem("Export PowerShell Scripts to Desktop");
            gameBoostScripts.Click += (_, _) =>
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ToolHazard-GameBoost");
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "Apply-GameBoost.ps1"), Tool_Hazard.GameBoost.GameBoostService.ExportUserScript());
                File.WriteAllText(Path.Combine(folder, "Apply-GameBoost-Elevated.ps1"), Tool_Hazard.GameBoost.GameBoostService.ExportElevatedScript());
                File.WriteAllText(Path.Combine(folder, "Revert-GameBoost-Elevated.ps1"), Tool_Hazard.GameBoost.GameBoostService.ExportRevertElevatedScript());
                MessageBox.Show(this, $"Exported to:\n{folder}\n\nApply-GameBoost.ps1 needs no admin; the Elevated script handles HAGS, the power plan, throttling and the telemetry service.", "Game Boost", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            gameBoostMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gameBoostOpen, gameBoostClean, gameBoostRevert, gameBoostReport, gameBoostScripts });
            toolStripMenuItem2.DropDownItems.Add(gameBoostMenuItem);

            // Sync menu check state from saved setting
            playStartupSoundToolStripMenuItem.Checked = Properties.Settings.Default.PlayStartupSound;

            playStartupSoundToolStripMenuItem.CheckedChanged += (_, __) =>
            {
                Properties.Settings.Default.PlayStartupSound = playStartupSoundToolStripMenuItem.Checked;
                Properties.Settings.Default.Save();
            };

            // Settings -> Check for Updates on Startup
            var checkUpdatesOnStartupMenuItem = new ToolStripMenuItem("Check for Updates on Startup")
            {
                CheckOnClick = true,
                Checked = Properties.Settings.Default.CheckForUpdatesOnStartup
            };
            checkUpdatesOnStartupMenuItem.CheckedChanged += (_, __) =>
            {
                Properties.Settings.Default.CheckForUpdatesOnStartup = checkUpdatesOnStartupMenuItem.Checked;
                Properties.Settings.Default.Save();
            };
            int startupSoundIndex = helpToolStripMenuItem.DropDownItems.IndexOf(playStartupSoundToolStripMenuItem);
            helpToolStripMenuItem.DropDownItems.Insert(
                startupSoundIndex < 0 ? helpToolStripMenuItem.DropDownItems.Count : startupSoundIndex,
                checkUpdatesOnStartupMenuItem);

            // Settings -> Language: switch the UI language live, no restart required.
            BuildLanguageMenu();
            LocalizationManager.LanguageChanged += RefreshDynamicText;

            // Capture the designer/default English text as translation source and apply
            // the persisted language to this window (including all menus built above).
            LocalizationManager.Apply(this);

            // White Day PET model viewer — opens the unified Model Viewer with a PET file prompt.
            pETToolStripMenuItem.Click += pETToolStripMenuItem_Click;
        }

        // --------------------------------------------------------------------
        // Localization helpers
        // --------------------------------------------------------------------

        /// <summary>Translates a dynamic English string with the active language.</summary>
        private static string L(string text) => LocalizationManager.Translate(text);

        /// <summary>
        /// Builds the Settings → Language submenu. Each language is discovered from the
        /// embedded Localization/*.json files, so adding a file needs no code changes.
        /// </summary>
        private void BuildLanguageMenu()
        {
            _languageMenu = new ToolStripMenuItem("Language");
            foreach (LanguageInfo language in LocalizationManager.AvailableLanguages)
            {
                var item = new ToolStripMenuItem(language.DisplayName)
                {
                    Tag = language.Code
                };
                item.Click += (_, _) => LocalizationManager.SetLanguage(language.Code);
                _languageMenu.DropDownItems.Add(item);
            }

            helpToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            helpToolStripMenuItem.DropDownItems.Add(_languageMenu);

            LocalizationManager.LanguageChanged += UpdateLanguageMenuChecks;
            UpdateLanguageMenuChecks();
        }

        private void UpdateLanguageMenuChecks()
        {
            if (_languageMenu is null)
                return;

            foreach (ToolStripItem item in _languageMenu.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is string code)
                    menuItem.Checked = string.Equals(code, LocalizationManager.CurrentLanguage, StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Refreshes text that is assigned at runtime (status label and scrolling menu
        /// description) after a language switch, since their captured source is dynamic.
        /// </summary>
        private void RefreshDynamicText()
        {
            if (IsDisposed)
                return;

            toolStripStatusLabel1.Text = L(_lastStatusText);
            SetDescription(_descriptionSource, _descriptionScroll);
        }

        // --------------------------------------------------------------------
        // Helpers
        // --------------------------------------------------------------------

        //Rebirth Status Bar Update Helper
        private void UpdateRebirthStatus(string status)
        {
            _lastStatusText = status;
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetDescription(status, false)));
            }
            else
            {
                SetDescription(status, false);
            }
        }

        // Play the embedded WAV at startupPlays a .wav sound embedded as a resource in the assembly.
        // The resource name is the full namespace path to the .wav file.
        public static void PlayEmbeddedWav(string resourceName)
        {
            var asm = Assembly.GetExecutingAssembly();
            using Stream? s = asm.GetManifestResourceStream(resourceName);
            if (s == null) return;

            using var player = new SoundPlayer(s);
            player.Play();
        }

        //Update Status Bar Text
        public void UpdateStatus(string text)
        {
            //Just as a fail safe
            try
            {
                //toolStripStatusLabel1.Text = text;
                //statusStrip1.Refresh();
                if (InvokeRequired)
                {
                    Invoke(new Action(() => toolStripStatusLabel1.Text = L(text)));
                }
                else
                {
                    toolStripStatusLabel1.Text = L(text);
                }
                _lastStatusText = text;
                if (!_hoveringGameMenu)
                {
                    if (InvokeRequired)
                        Invoke(new Action(() => SetDescription(text, false)));
                    else
                        SetDescription(text, false);
                }
            }
            //Fail safe/exeption message triggered if a exception is caught
            catch (Exception ex)
            {
                MessageBox.Show($"Error Updating Status Bar to '{text}'.\n\nThe error is: {ex}", "UpdateStatus Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDescription(string text, bool scroll)
        {
            _descriptionScroll = scroll;
            _descriptionSource = text;
            string baseText = string.IsNullOrWhiteSpace(text) ? " " : text;
            _gameDescriptionText = baseText + (scroll ? "     " : "");
            // Translate the source before adding the scrolling padding so the key matches.
            _gameDescriptionLabel.Text = L(baseText) + (scroll ? "     " : "");
            _gameDescriptionOffset = _gameDescriptionPanel.ClientSize.Width;
            _gameDescriptionLabel.Left = _gameDescriptionOffset;
            if (!_gameDescriptionTimer.Enabled)
                _gameDescriptionTimer.Start();
        }

        private void ScrollGameDescription()
        {
            if (!_descriptionScroll || _gameDescriptionLabel.Width <= _gameDescriptionPanel.ClientSize.Width)
            {
                _gameDescriptionLabel.Left = 0;
                return;
            }
            _gameDescriptionOffset -= 2;
            if (_gameDescriptionOffset < -_gameDescriptionLabel.Width)
                _gameDescriptionOffset = _gameDescriptionPanel.ClientSize.Width;
            _gameDescriptionLabel.Left = _gameDescriptionOffset;
        }

        //UDAS Extraction helper (for RE4 UHD UDAS Tool)

        private async Task<List<string>> RunUdasToolAsync(
            string mode,
            IEnumerable<string> inputFiles,
            string outputDirectory)
        {
            string workDirectory = Path.Combine(
                Path.GetTempPath(),
                "ToolHazard_UDAS_" + Guid.NewGuid().ToString("N")
            );

            Directory.CreateDirectory(workDirectory);
            Directory.CreateDirectory(outputDirectory);

            try
            {
                // Extract embedded executable.
                Assembly assembly = Assembly.GetExecutingAssembly();

                string? resourceName = assembly
                    .GetManifestResourceNames()
                    .FirstOrDefault(n =>
                        n.EndsWith(
                            "RE4_UHD_UDAS_Tool.exe",
                            StringComparison.OrdinalIgnoreCase));

                if (resourceName == null)
                    throw new FileNotFoundException(
                        "Embedded RE4_UHD_UDAS_Tool.exe was not found.");

                string exePath = Path.Combine(
                    workDirectory, "RE4_UHD_UDAS_Tool.exe");

                using (Stream resource =
                    assembly.GetManifestResourceStream(resourceName)
                    ?? throw new FileNotFoundException(resourceName))
                using (FileStream output = File.Create(exePath))
                {
                    await resource.CopyToAsync(output);
                }

                // Copy inputs beside the executable.
                var stagedFiles = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

                foreach (string sourceFile in inputFiles)
                {
                    string fileName = Path.GetFileName(sourceFile);
                    string stagedPath = Path.Combine(workDirectory, fileName);

                    if (!stagedFiles.Add(fileName))
                        throw new IOException(
                            $"Duplicate input filename: {fileName}");

                    File.Copy(sourceFile, stagedPath, true);
                }

                // Run the tool in batch mode, with no file arguments.
                var startInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    WorkingDirectory = workDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                startInfo.ArgumentList.Add(mode);

                using Process process = new Process
                {
                    StartInfo = startInfo
                };

                process.Start();

                Task<string> stdout =
                    process.StandardOutput.ReadToEndAsync();
                Task<string> stderr =
                    process.StandardError.ReadToEndAsync();

                using var timeout = new CancellationTokenSource(
                    TimeSpan.FromMinutes(3));

                try
                {
                    await process.WaitForExitAsync(timeout.Token);
                }
                catch (OperationCanceledException)
                {
                    process.Kill(entireProcessTree: true);
                    throw new TimeoutException(
                        "UDAS tool did not finish within 3 minutes.");
                }

                string outputText = await stdout;
                string errorText = await stderr;

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        $"UDAS tool exited with code {process.ExitCode}.\n" +
                        errorText + "\n" + outputText);
                }

                // Collect generated files, excluding the executable
                // and the original staged input files.
                var generatedFiles = new List<string>();

                foreach (string file in Directory.GetFiles(
                    workDirectory, "*", SearchOption.AllDirectories))
                {
                    string name = Path.GetFileName(file);

                    if (name.Equals("RE4_UHD_UDAS_Tool.exe",
                        StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (stagedFiles.Contains(name) &&
                        Path.GetDirectoryName(file) == workDirectory)
                        continue;

                    string relativePath = Path.GetRelativePath(
                        workDirectory, file);

                    string destination = Path.Combine(
                        outputDirectory, relativePath);

                    Directory.CreateDirectory(
                        Path.GetDirectoryName(destination)!);

                    File.Copy(file, destination, true);
                    generatedFiles.Add(destination);
                }

                return generatedFiles;
            }
            finally
            {
                if (Directory.Exists(workDirectory))
                    Directory.Delete(workDirectory, true);
            }
        }


        // --------------------------------------------------------------------
        // Menu Hooks
        // --------------------------------------------------------------------

        //White Day (2001) NOP Unpack
        private async void unpackToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "NOP Files (*.nop)|*.nop";
                openDialog.Multiselect = true;

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    System.Windows.Forms.ProgressBar progressBar = new System.Windows.Forms.ProgressBar
                    {
                        Dock = DockStyle.Bottom,
                        Minimum = 0,
                        Maximum = openDialog.FileNames.Length
                    };
                    Label statusLabel = new Label
                    {
                        Dock = DockStyle.Bottom,
                        Text = "Starting...",
                        AutoSize = true
                    };

                    this.Controls.Add(progressBar);
                    this.Controls.Add(statusLabel);

                    unpackToolStripMenuItem1.Enabled = false;

                    StringBuilder errorLog = new StringBuilder();

                    await Task.Run(() =>
                    {
                        int progress = 0;
                        foreach (string filePath in openDialog.FileNames)
                        {
                            try
                            {
                                string outputDir = Path.Combine(Path.GetDirectoryName(filePath), Path.GetFileNameWithoutExtension(filePath) + "_unpacked");
                                Directory.CreateDirectory(outputDir);

                                // Update UI safely
                                this.Invoke(new Action(() =>
                                {
                                    statusLabel.Text = $"Unpacking: {Path.GetFileName(filePath)}";
                                    progressBar.Value = progress;
                                }));

                                var archive = new SonnoriArchive();
                                archive.UnpackNopFile(filePath, outputDir);
                            }
                            catch (Exception ex)
                            {
                                errorLog.AppendLine($"Error unpacking {Path.GetFileName(filePath)}: {ex.Message}");
                            }

                            progress++;
                        }
                    });

                    statusLabel.Text = "Completed";
                    progressBar.Value = progressBar.Maximum;

                    if (errorLog.Length > 0)
                    {
                        string logPath = Path.Combine(System.Windows.Forms.Application.StartupPath, "UnpackErrors.log");
                        File.WriteAllText(logPath, errorLog.ToString());
                        MessageBox.Show($"Unpacking finished with some errors.\nSee log: {logPath}", "Finished", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("All files unpacked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    this.Controls.Remove(progressBar);
                    this.Controls.Remove(statusLabel);
                    unpackToolStripMenuItem1.Enabled = true;
                }
            }
        }

        //File -> Exit
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void repackToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //NOP Repack Code Here
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder to repack into a .nop file";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    string nopFilePath = Path.Combine(Path.GetDirectoryName(sourceDir), Path.GetFileName(sourceDir) + ".nop");

                    SaveFileDialog saveDialog = new SaveFileDialog
                    {
                        Filter = "NOP Files (*.nop)|*.nop",
                        FileName = Path.GetFileName(nopFilePath)
                    };

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        nopFilePath = saveDialog.FileName;

                        // Ask user for compression
                        var result = MessageBox.Show("Choose compression:\nYes = LZ77\nNo = Sonnori\nCancel = None",
                                                     "Compression Method",
                                                     MessageBoxButtons.YesNoCancel,
                                                     MessageBoxIcon.Question);

                        SonnoriArchive.NopCompression method = SonnoriArchive.NopCompression.None;
                        if (result == DialogResult.Yes)
                            method = SonnoriArchive.NopCompression.Lz77;
                        else if (result == DialogResult.No)
                            method = SonnoriArchive.NopCompression.Sonnori;

                        var archive = new SonnoriArchive();
                        archive.RepackNopFile(sourceDir, nopFilePath, method);
                        MessageBox.Show($"Repacking complete: {nopFilePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

        }

        //White Day Font Editor
        private void fontEditorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Open Font Editor form
            using (var fontEditor = new WhiteDayFontEditor())
            {
                fontEditor.ShowDialog();
            }
        }

        //White Day PET Model Viewer
        private void pETToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Open White Day PET model",
                Filter = "White Day PET (*.pet)|*.pet|All files (*.*)|*.*",
                Multiselect = false
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var viewer = new BiohazardModelViewerForm(dialog.FileName);
                viewer.Show(this);
            }
        }

        //Clasic Rebirth Installers Menu Hooks

        //RE1 Classic Rebirth Installer Menu Hook
        private async void menuInstallRE1CR_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Exclamation.Play();//Play sound to grab attention

            DialogResult ask_setup = MessageBox.Show(
                $"Classic Rebirth is a fan-patch.\n\n" +
                $"This patch for the Mediakite version of Resident Evil/Biohazard fixes common compatibility issues on modern systems, " +
                $"and includes several other enhancements such as raw and native xinput controller support, higher resolution display options, " +
                $"and forcefeedback (vibration), among other things.\n\n" +
                $"Would you like to proceed with install?",
                "Classic Rebirth Installer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ask_setup == DialogResult.Yes)
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select Resident Evil 1 directory"
                };

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    UpdateRebirthStatus("Preparing Resident Evil 1 Classic Rebirth...");

                    var rebirth = new RebirthManager(UpdateRebirthStatus);

                    await rebirth.Install(
                        BioVersion.Biohazard1,
                        dlg.SelectedPath
                    );

                    UpdateRebirthStatus("Resident Evil 1 Classic Rebirth operation finished.");
                }
            }
        }


        //RE2 Classic Rebirth Installer Menu Hook
        private async void menuInstallRE2CR_Click_1(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Exclamation.Play();//Play sound to grab attention

            DialogResult ask_setup = MessageBox.Show(
                $"Classic Rebirth is a fan-patch.\n\n" +
                $"This patch for Resident Evil/Biohazard 2 Sourcenext fix common compatibility issues on modern systems, " +
                $"and includes several other enhancements such as raw and native xinput controller support, higher resolution display options, " +
                $"and forcefeedback (vibration), among other things.\n\n" +
                $"Would you like to proceed with install?",
                "Classic Rebirth Installer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ask_setup == DialogResult.Yes)
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select Resident Evil 2 directory"
                };

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string bio2Exe = Path.Combine(dlg.SelectedPath, "bio2.exe");
                    if (!File.Exists(bio2Exe))
                    {
                        MessageBox.Show(
                            "bio2.exe was not found in the selected directory.\n\n" +
                            "Please select a Resident Evil 2 (Sourcenext) installation containing bio2.exe.",
                            "Classic Rebirth Installer",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    string bio2Hash;
                    using (var sha = System.Security.Cryptography.SHA256.Create())
                    using (var stream = File.OpenRead(bio2Exe))
                    {
                        bio2Hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
                    }

                    const string bio2V11Hash = "21B2A647CBEDDAC1EC389BE847F22A434A0264A18020589DE91CB2824DCB1BF5";
                    if (!string.Equals(bio2Hash, bio2V11Hash, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            "The selected bio2.exe does not match the supported Resident Evil 2 1.1 executable.\n\n" +
                            "Classic Rebirth for RE2 requires the 1.1 (Sourcenext) version of bio2.exe.\n" +
                            "Please update your installation to 1.1 before installing Classic Rebirth.",
                            "Classic Rebirth Installer",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    UpdateRebirthStatus("Preparing Resident Evil 2 Classic Rebirth...");
                    var rebirth = new RebirthManager(UpdateRebirthStatus);

                    await rebirth.Install(
                        BioVersion.Biohazard2,
                        dlg.SelectedPath
                    );

                    UpdateRebirthStatus("Resident Evil 2 Classic Rebirth operation finished.");
                }
            }
        }


        //RE3 Classic Rebirth Installer Menu Hook
        private async void menuInstallRE3CR_Click_1(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Exclamation.Play();//Play sound to grab attention

            DialogResult ask_setup = MessageBox.Show(
                $"Classic Rebirth is a fan-patch.\n\n" +
                $"This patch for Resident Evil/Biohazard 3 Sourcenext ver 1.1.0 fixes common compatibility issues on modern systems, " +
                $"and includes several other enhancements and features.\n\n" +
                $"These features include fixing wobbly polygons, crash issues, controller support, a PC friendly version of the PS1's options menu restored and upgraded, " +
                $"Mercenaries launch-able through the main executable, among other things.\n\n" +
                $"Would you like to proceed with install?",
                "Classic Rebirth Installer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ask_setup == DialogResult.Yes)
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select Resident Evil 3 directory"
                };

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string re3Exe = Path.Combine(dlg.SelectedPath, "BIOHAZARD(R) 3 PC.exe");
                    if (!File.Exists(re3Exe))
                    {
                        MessageBox.Show(
                            "BIOHAZARD(R) 3 PC.exe was not found in the selected directory.\n\n" +
                            "Please select a Resident Evil 3 installation containing the main executable.",
                            "Classic Rebirth Installer",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    string re3Hash;
                    using (var sha = System.Security.Cryptography.SHA256.Create())
                    using (var stream = File.OpenRead(re3Exe))
                    {
                        re3Hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
                    }

                    const string re3V11Hash = "EACF04458882B5BA24D6C8F2D48DC657F55210BFC8F7466FD05DD51B06D051A1";
                    if (!string.Equals(re3Hash, re3V11Hash, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            "The selected BIOHAZARD(R) 3 PC.exe does not match the supported Resident Evil 3 1.1 executable.\n\n" +
                            "Classic Rebirth for RE3 requires the 1.1 (Sourcenext) version.\n" +
                            "Please update your installation to 1.1 before installing Classic Rebirth.",
                            "Classic Rebirth Installer",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    UpdateRebirthStatus("Preparing Resident Evil 3 Classic Rebirth...");

                    var rebirth = new RebirthManager(UpdateRebirthStatus);

                    await rebirth.Install(
                        BioVersion.Biohazard3,
                        dlg.SelectedPath
                    );

                    UpdateRebirthStatus("Resident Evil 3 Classic Rebirth operation finished.");
                }
            }
        }

        private void classicModelViewerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new BiohazardModelViewerForm().Show(this);
        }

        // Gun Survivor Classic Rebirth Installer Menu Hook
        private async void menuInstallSurvivorCR_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Exclamation.Play();

            DialogResult askSetup = MessageBox.Show(
                "Gun Survivor Classic Rebirth is a fan patch for the PC version of " +
                "Resident Evil Survivor / Biohazard Gun Survivor.\n\n" +
                "Tool Hazard will download the latest release from the " +
                "mehrqarox/Gun-Survivor-Classic-Rebirth-Release GitHub repository and can " +
                "also update an existing installation.\n\n" +
                "Would you like to proceed?",
                "Gun Survivor Classic Rebirth Installer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (askSetup != DialogResult.Yes)
                return;

            DialogResult language = MessageBox.Show(
                "Which release package would you like to install?\n\n" +
                "Yes = English translation\n" +
                "No = Original-language version\n" +
                "Cancel = Abort",
                "Choose Release Package",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (language == DialogResult.Cancel)
                return;

            using var dlg = new FolderBrowserDialog
            {
                Description = "Select Resident Evil Survivor / Biohazard Gun Survivor directory"
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            bool installEnglishPackage = language == DialogResult.Yes;
            UpdateRebirthStatus("Preparing Gun Survivor Classic Rebirth...");

            var rebirth = new RebirthManager(UpdateRebirthStatus);
            await rebirth.Install(
                BioVersion.BiohazardSurvivor,
                dlg.SelectedPath,
                installEnglishPackage);

            UpdateRebirthStatus("Gun Survivor Classic Rebirth operation finished.");
        }

        //Classic Rebirth Website launcher menu hook
        private void websiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //visit Classic Rebirth website
            string url = "https://classicrebirth.com/";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open documentation URL:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //
        //VH/BH VAB Tool menu hook
        //this is a tool to extract and repack VH/BH VAB files
        //for the PS1 versions of Biohazard 1-3
        //
        private void vBVHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Just create and show the form. 
                // The SampleManagerForm will handle prompting for files in its Shown event.
                ToolHazardSoundPlayerForm managerForm = new ToolHazardSoundPlayerForm();
                managerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Sample Manager: {ex.Message}", "Form Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void vHVBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Just create and show the form. 
                // The SampleManagerForm will handle prompting for files in its Shown event.
                ToolHazardSoundPlayerForm managerForm = new ToolHazardSoundPlayerForm();
                managerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Sample Manager: {ex.Message}", "Form Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------ Biohazard 1-3 RDT Unpack/Repack Menu Hooks -----------------
        private void unpackToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            //Bio1 RDT Unpack (RdtUnpacker.cs)
            using var ofd = new OpenFileDialog
            {
                Filter = "RDT Files (*.rdt)|*.rdt",
                Title = "Select Bio1 .rdt to Unpack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            using var fbd = new FolderBrowserDialog { Description = "Select Output Folder" };
            if (fbd.ShowDialog() != DialogResult.OK) return;

            string rdtName = Path.GetFileNameWithoutExtension(ofd.FileName);
            string outputDir = Path.Combine(fbd.SelectedPath, rdtName);
            Directory.CreateDirectory(outputDir);

            var unpacker = new RdtUnpacker(BioVersion.Biohazard1, ofd.FileName, outputDir);
            if (unpacker.Unpack())
                UpdateStatus("Bio1 RDT unpacked successfully!");

        }
        private void repackToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            // Bio1 RDT Repack (RdtPacker.cs)
            using var ofd = new OpenFileDialog
            {
                Filter = "INI Files (*.ini)|*.ini",
                Title = "Select Bio1 header.ini to Repack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string? folder = Path.GetDirectoryName(ofd.FileName);
            if (string.IsNullOrEmpty(folder))
            {
                MessageBox.Show("Could not determine the folder of the selected INI.", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var packer = new RdtPacker(BioVersion.Biohazard1, folder);
            if (packer.Pack())
                UpdateStatus("Bio1 RDT repacked successfully!");
        }
        private void Bio2RDTunpackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Bio2 RDT Unpack (RdtUnpacker.cs)
            using var ofd = new OpenFileDialog
            {
                Filter = "RDT Files (*.rdt)|*.rdt",
                Title = "Select Bio2 .rdt to Unpack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            using var fbd = new FolderBrowserDialog { Description = "Select Output Folder" };
            if (fbd.ShowDialog() != DialogResult.OK) return;

            string rdtName = Path.GetFileNameWithoutExtension(ofd.FileName);
            string outputDir = Path.Combine(fbd.SelectedPath, rdtName);

            Directory.CreateDirectory(outputDir);

            var unpacker = new RdtUnpacker(BioVersion.Biohazard2, ofd.FileName, outputDir);
            if (unpacker.Unpack())
                UpdateStatus("Bio2 RDT unpacked successfully!");
        }

        private void Bio2RDTrepackToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            // Bio2 RDT Repack (RdtPacker.cs)
            using var ofd = new OpenFileDialog
            {
                Filter = "INI Files (*.ini)|*.ini",
                Title = "Select Bio2 header.ini to Repack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string? folder = Path.GetDirectoryName(ofd.FileName);
            if (string.IsNullOrEmpty(folder))
            {
                MessageBox.Show("Could not determine the folder of the selected INI.", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var packer = new RdtPacker(BioVersion.Biohazard2, folder);
            if (packer.Pack())
                UpdateStatus("Bio2 RDT repacked successfully!");
        }

        //Bio3 RDT Unpack (RdtUnpacker.cs)
        private void Bio3RDTunpackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "RDT Files (*.rdt)|*.rdt",
                Title = "Select Bio3 .rdt to Unpack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            using var fbd = new FolderBrowserDialog { Description = "Select Output Folder" };
            if (fbd.ShowDialog() != DialogResult.OK) return;

            string rdtName = Path.GetFileNameWithoutExtension(ofd.FileName);
            string outputDir = Path.Combine(fbd.SelectedPath, rdtName);

            Directory.CreateDirectory(outputDir);

            var unpacker = new RdtUnpacker(BioVersion.Biohazard3, ofd.FileName, outputDir);
            if (unpacker.Unpack())
                UpdateStatus("Bio3 RDT unpacked successfully!");
        }

        private void Bio3RDTrepackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Bio3 RDT Repack (RdtPacker.cs)
            using var ofd = new OpenFileDialog
            {
                Filter = "INI Files (*.ini)|*.ini",
                Title = "Select Bio3 header.ini to Repack"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string? folder = Path.GetDirectoryName(ofd.FileName);
            if (string.IsNullOrEmpty(folder))
            {
                MessageBox.Show("Could not determine the folder of the selected INI.", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var packer = new RdtPacker(BioVersion.Biohazard3, folder);
            if (packer.Pack())
                UpdateStatus("Bio3 RDT repacked successfully!");
        }

        //RDT Conversion menu hooks

        private void convertToBIO3ToolStripMenuItem_Click(object sender, EventArgs e)
            => ConvertRdtBetweenVersions(BioVersion.Biohazard2, BioVersion.Biohazard3, "BIO3");

        private void convertToBIO2ToolStripMenuItem_Click(object sender, EventArgs e)
            => ConvertRdtBetweenVersions(BioVersion.Biohazard3, BioVersion.Biohazard2, "BIO2");

        // Experimental RE2 <-> RE3 RDT conversion: unpack with the source version's
        // RdtUnpacker, then rebuild the folder with the target version's RdtPacker.
        private void ConvertRdtBetweenVersions(BioVersion sourceVersion, BioVersion targetVersion, string targetLabel)
        {
            using var ofd = new OpenFileDialog
            {
                Title = $"Select a {sourceVersion} RDT file",
                Filter = "RDT files (*.rdt)|*.rdt|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            using var fbd = new FolderBrowserDialog
            {
                Description = "Select a working folder for the conversion"
            };

            if (fbd.ShowDialog(this) != DialogResult.OK)
                return;

            string name = Path.GetFileNameWithoutExtension(ofd.FileName);
            string workDir = Path.Combine(fbd.SelectedPath, name + "_to" + targetLabel);

            try
            {
                Directory.CreateDirectory(workDir);
                UpdateStatus($"Converting {name}.rdt to {targetLabel}...");

                var unpacker = new RdtUnpacker(sourceVersion, ofd.FileName, workDir, showDialogs: false);
                if (!unpacker.Unpack())
                    return;

                // The source-preserving repack only works when source and target share a
                // chunk layout (RE2 and RE3 do not), so rebuild from the decomposed blocks.
                File.Delete(Path.Combine(workDir, "_source.RDT"));

                var packer = new RdtPacker(
                    targetVersion,
                    workDir,
                    showDialogs: false,
                    sourceVersion: sourceVersion);
                if (!packer.Pack())
                    return;

                using var sfd = new SaveFileDialog
                {
                    Title = "Save the converted RDT",
                    Filter = "RDT files (*.rdt)|*.rdt",
                    FileName = name + "_" + targetLabel + ".rdt",
                    InitialDirectory = fbd.SelectedPath
                };

                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                File.Move(packer.TargetPath, sfd.FileName, overwrite: true);
                UpdateStatus($"Converted to {targetLabel}: {Path.GetFileName(sfd.FileName)}");

                MessageBox.Show(this,
                    $"Conversion finished.\n\n{sourceVersion} -> {targetLabel}\n\n{sfd.FileName}\n\n" +
                    "Note: RDT conversion is experimental - always verify the result in-game.",
                    "RDT conversion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateStatus("RDT conversion failed.");
                MessageBox.Show(this,
                    $"Conversion error:\n\n{ex.Message}",
                    "RDT conversion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --- SCD script recompilation (.S -> .SCD) ----------------------------

        private void RecompileScd_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select a decompiled script (.s)",
                Filter = "Decompiled scripts (*.s)|*.s|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            using var fbd = new FolderBrowserDialog
            {
                Description = "Select the output folder for the compiled .scd file(s)"
            };

            if (fbd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var written = ScdService.CompileScd(ofd.FileName, fbd.SelectedPath);
                UpdateStatus($"Recompiled {Path.GetFileName(ofd.FileName)} -> {written.Length} SCD file(s)");
                MessageBox.Show(this,
                    $"Compiled script written to:\n\n{string.Join("\n", written)}",
                    "Recompile .S to .SCD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    ex.Message,
                    "Recompile failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --- PLW weapon model export -----------------------------------------

        private void PlwExportRe1_Click(object sender, EventArgs e) => ExportPlw(BioVersion.Biohazard1);
        private void PlwExportRe2_Click(object sender, EventArgs e) => ExportPlw(BioVersion.Biohazard2);
        private void PlwExportRe3_Click(object sender, EventArgs e) => ExportPlw(BioVersion.Biohazard3);

        private void ExportPlw(BioVersion version)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Open a PLW weapon model",
                Filter = "PLW weapon models (*.plw;*.emw)|*.plw;*.emw|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var model = new PlwFile(version, ofd.FileName);

                using var sfd = new SaveFileDialog
                {
                    Title = "Export weapon model as OBJ",
                    Filter = "Wavefront OBJ (*.obj)|*.obj",
                    FileName = Path.ChangeExtension(Path.GetFileName(ofd.FileName), ".obj")
                };

                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                new ObjExporter().Export(model.GetMesh(0), sfd.FileName, 3);

                // RE2/RE3 PLW files carry an embedded TIM texture.
                try
                {
                    model.GetTim(0).Save(Path.ChangeExtension(sfd.FileName, ".tim"));
                }
                catch
                {
                    // No embedded texture in this file.
                }

                UpdateStatus($"PLW exported: {Path.GetFileName(sfd.FileName)}");
                MessageBox.Show(this,
                    $"Exported weapon model:\n\n{sfd.FileName}",
                    "PLW export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    ex.ToString(),
                    "PLW export failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --- AFS explorer (PS2 / Dreamcast / Code Veronica) ------------------

        private void AfsExplorer_Click(object sender, EventArgs e)
        {
            new AfsExplorerForm().Show(this);
        }

        // --- RE4 2007 PMD -> SMD ----------------------------------------------

        private void PmdToSmd_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Open an RE4 (2007) PMD mesh",
                Filter = "RE4 2007 PMD meshes (*.pmd)|*.pmd|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var model = Re4PmdModel.Load(ofd.FileName);

                using var sfd = new SaveFileDialog
                {
                    Title = "Export PMD as StudioMDL Data",
                    Filter = "StudioMDL Data (*.smd)|*.smd",
                    FileName = Path.ChangeExtension(Path.GetFileName(ofd.FileName), ".smd")
                };

                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                Re4MeshIo.ExportSmd(model.Parts, sfd.FileName);
                UpdateStatus($"PMD exported: {Path.GetFileName(sfd.FileName)}");
                MessageBox.Show(this,
                    $"Exported SMD:\n\n{sfd.FileName}",
                    "PMD To SMD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    ex.ToString(),
                    "PMD To SMD failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --- Survivor HMD model viewer ----------------------------------------

        private void HmdViewer_Click(object sender, EventArgs e)
        {
            new BiohazardModelViewerForm().Show(this);
        }

        // --- Update checker ---------------------------------------------------

        private async void CheckForUpdates_Click(object sender, EventArgs e)
        {
            await UpdateDialog.CheckManuallyAsync(this);
        }


        //Biohazard RDT Script Data (SCD) Menu hooks

        private void decompiletoSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Dcompile Bio2 RDT Script Data to .s
        }

        private void recompiletoRDTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Recompile Decompiled (.s) Script Data to Bio2 RDT
        }

        private void decompiletoSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Bio3 RDT Script Data to .S
        }

        private void recompiletoRDTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Bio2 Recompile Decompiled (.s) Script Data to .RDT
        }

        //RE3 ROFS Tool Menu Hooks

        private void ROFSunpackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "RE3 ROFS (*.dat)|*.dat|All Files (*.*)|*.*"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            string inputPath = ofd.FileName;
            string outputDir = Path.Combine(
                Path.GetDirectoryName(inputPath)!,
                Path.GetFileNameWithoutExtension(inputPath)
            );

            try
            {
                using var archive = new RE3Archive(inputPath);
                archive.Extract(outputDir);

                MessageBox.Show(
                    $"Extracted to:\n{outputDir}",
                    "ROFS Unpack",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "ROFS Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Biohazard 1-3 SCD decompiler/compiler/extractor menu hooks
        private void decompiletoSToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            //Decompile SCD from a Bio3 RDT to .S editable script
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "RDT files (*.rdt)|*.rdt|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rdtPath = openFileDialog.FileName;
                    string outputPath = Path.ChangeExtension(rdtPath, ".s");
                    //Finish this off / To be added
                }
            }
        }

        private void decompileSCDToSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Diassemble/Decompile Bio3 SCD to .S/.LST
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Script Data files (*.scd)|*.scd|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string scdPath = openFileDialog.FileName;
                    string outputPath = Path.ChangeExtension(scdPath, ".s");
                    //Execute our SCD to .S/.LST Decompile function from ScdService.cs
                    ScdService.DecompileScd(scdPath, BioVersion.Biohazard3);
                }
            }
        }
        private void extractSCDFromRDTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Extract SCD/Script Data from a Bio2/RE2 RDT
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "RDT files (*.rdt)|*.rdt|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rdtPath = openFileDialog.FileName;
                    string outputPath = Path.ChangeExtension(rdtPath, ".scd");
                    //Execute our ScdService.cs Extract SCD function and set path, outputpath and global version
                    ScdService.ExtractScdFromRdt(rdtPath, outputPath, BioVersion.Biohazard2);
                }
            }
        }

        private void extractSCDFromRDTToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Filter = "RDT files (*.rdt)|*.rdt|All files (*.*)|*.*",
                Title = "Select a BIO1 RDT"
            };
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            var outputPath = Path.ChangeExtension(openFileDialog.FileName, ".scd");
            ScdService.ExtractScdFromRdt(
                openFileDialog.FileName,
                outputPath,
                BioVersion.Biohazard1);
        }

        private void extractSCDFromRDTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Extract SCD from a Bio3/RE3 RDT
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "RDT files (*.rdt)|*.rdt|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rdtPath = openFileDialog.FileName;
                    string outputPath = Path.ChangeExtension(rdtPath, ".scd");
                    //Execute our ScdService.cs Extract SCD function and set path, outputpath and global version
                    ScdService.ExtractScdFromRdt(rdtPath, outputPath, BioVersion.Biohazard3);
                }
            }
        }

        private void decompileSCDToSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Diassemble/Decompile Bio2 SCD to .S/.LST
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Script Data files (*.scd)|*.scd|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string scdPath = openFileDialog.FileName;
                    string outputPath = Path.ChangeExtension(scdPath, ".s");
                    //Execute our SCD to .S/.LST Decompile function from ScdService.cs
                    ScdService.DecompileScd(scdPath, BioVersion.Biohazard2);
                }
            }
        }

        //Load SCD Editor with selected game version
        private void sCDOpCodeEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardOpcodeEditorForm(BioVersion.Biohazard3);
            editor.Show(this);
        }
        private void sCDOpCodeEditorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardOpcodeEditorForm(BioVersion.Biohazard2);
            editor.Show(this);
        }
        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardOpcodeEditorForm(BioVersion.Biohazard1);
            editor.Show(this);
        }

        // --- Version select/set based on selected menu strip item --- 

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.Biohazard1;
        }
        private void bIO151997ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.Biohazard1_5;
        }
        private void bIO2RE21998ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.Biohazard2;
        }

        private void bIORE31999ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.Biohazard3;
        }
        private void rESURVVBIOGUNSURVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.BiohazardSurvivor;
        }

        /// <summary>
        /// Extracts the InstallShield cabinets from a Biohazard Gun Survivor PC
        /// disc image so the Survivor viewers can open the game's real files.
        /// </summary>
        private async void SurvivorDiscExtractorMenuItem_Click(object? sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Title = "Open Biohazard Gun Survivor disc image",
                Filter = "Disc images (*.bin;*.iso;*.img)|*.bin;*.iso;*.img|All files (*.*)|*.*",
                CheckFileExists = true
            };
            if (openDialog.ShowDialog(this) != DialogResult.OK)
                return;

            using var folderDialog = new FolderBrowserDialog
            {
                Description = "Choose where to extract the game data",
                UseDescriptionForTitle = true
            };
            if (folderDialog.ShowDialog(this) != DialogResult.OK)
                return;

            string imagePath = openDialog.FileName;
            string outputDir = Path.Combine(folderDialog.SelectedPath, "Biohazard Gun Survivor Game Data");

            UpdateStatus("Extracting game data from disc image...");
            try
            {
                int lastPercent = -1;
                int fileCount = await Task.Run(() =>
                    Tool_Hazard.Biohazard.Survivor.SurvivorIsoExtractor.Extract(
                        imagePath,
                        outputDir,
                        (message, percent) =>
                        {
                            if (percent != lastPercent)
                            {
                                lastPercent = percent;
                                UpdateStatus($"{message} - {percent}%");
                            }
                        }));

                MessageBox.Show(this,
                    $"Extracted {fileCount} file entries to:\n{outputDir}",
                    "Survivor Disc Extractor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UpdateStatus($"Extracted {fileCount} Survivor game data files");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Failed to extract the disc image:\n\n" + ex.Message,
                    "Survivor Disc Extractor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                UpdateStatus("Survivor disc extraction failed");
            }
        }

        private void rECVBIOCV2000ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CurrentBioVersion = BioVersion.BiohazardCv;
        }

        // --- Resident Evil EMD/PLD Unpack/Repack Menu Hooks ---

        private void unpackOriginalToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //RE3 EMD [MD2 + TIM ONLY] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as Original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard3, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackOriginalToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //RE3 EMD [MD2 + TIM ONLY] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (MD2 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard3, EmdTool.Format.Original, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackEditableToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //RE3 EMD [OBJ, MTL + PNG ONLY] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;
                    //try catch errors
                    try
                    {
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard3, EmdTool.Format.Editable);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackEditableToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //RE3 EMD [OBJ, MTL + PNG ONLY] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (MD2 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard3, EmdTool.Format.Editable, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackOriginalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RE3 PLD Original [MD2 + TIM ONLY] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Player Data (*.pld)|*.PLD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as original format
                        EmdTool.Unpack(selectedFile, CurrentBioVersion, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void repackOriginalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RE3 PLD Original [MD2 + TIM ONLY] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked PLD files (MD2 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, CurrentBioVersion, EmdTool.Format.Original, "pld");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void unpackEditableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RE3 PLD Editable [OBJ + PNG ONLY] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Player Data (*.pld)|*.PLD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        EmdTool.Unpack(selectedFile, CurrentBioVersion, EmdTool.Format.Editable);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void repackEditableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RE3 PLD Editable [OBJ + PNG ONLY] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked PLD files (OBJ + PNG)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, CurrentBioVersion, EmdTool.Format.Editable, "pld");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //RE2 EMD [MD1 + TIM] Unpack 
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as Original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard2, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            //RE2 EMD [MD1 + TIM] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (MD1 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard2, EmdTool.Format.Original, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackEditableToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            //RE2 EMD [OBJ + PNG] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as Original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard2, EmdTool.Format.Editable);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackEditableToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            //RE2 EMD [OBJ + PNG] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (OBJ + PNG)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard2, EmdTool.Format.Editable, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackOriginalToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //RE2 PLD [MD1 + TIM]  Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Player Data (*.pld)|*.PLD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;
                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard2, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackOriginalToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //RE2 PLD [MD1 + TIM] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked PLD files (MD1 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard2, EmdTool.Format.Original, "pld");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackEditableToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //RE2 PLD [OBJ + PNG] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Player Data (*.pld)|*.PLD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;
                    //try catch errors
                    try
                    {
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard2, EmdTool.Format.Editable);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackEditableToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //RE2 PLD [OBJ + PNG] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked PLD files (OBJ + PNG)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard2, EmdTool.Format.Editable, "pld");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void unpackOriginalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //RE1 EMD [MD1 + TIM] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as Original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard1, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackOriginalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //RE1 EMD [MD1 + TIM] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (MD1 + TIM)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard1, EmdTool.Format.Original, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void unpackEditableToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //RE1 EMD [OBJ + PNG] Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil Enemy Data (*.emd)|*.EMD|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        //Call EMD tool and pass our paths and version to unpack as Original format
                        EmdTool.Unpack(selectedFile, BioVersion.Biohazard1, EmdTool.Format.Editable);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void repackEditableToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //RE1 EMD [OBJ + PNG] Repack
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select the folder containing the unpacked EMD files (OBJ + PNG)";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceDir = folderDialog.SelectedPath;
                    //try catch errors
                    try
                    {
                        EmdTool.RepackFromFolder(sourceDir, BioVersion.Biohazard1, EmdTool.Format.Editable, "emd");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "EMD Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- Nintendo LZ77 Decompressor Tool Menu Hook ---
        private void decompressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select a Nintendo LZ77-compressed file (0x10/0x11)",
                Filter = "All files (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };
            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            byte[] input;
            try { input = File.ReadAllBytes(ofd.FileName); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Read failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Try-decompress with validation
            if (!NdsLz77Wii.TryDecompress(input, out var output) || output.Length == 0)
            {
                MessageBox.Show(this,
                    "This file is not a standalone Nintendo LZ77 stream.\n\n" +
                    "It likely starts with 0x10 by coincidence (e.g., container header like FILES=0x10).\n" +
                    "Use: Nintendo DS -> Container Scanner.",
                    "Not a raw LZ stream",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Save decompressed output as...",
                Filter = "All files (*.*)|*.*",
                FileName = Path.GetFileNameWithoutExtension(ofd.FileName) + ".dec"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                File.WriteAllBytes(sfd.FileName, output);
                MessageBox.Show(this,
                    $"Decompressed OK.\n\nInput:  {input.Length:N0} bytes\nOutput: {output.Length:N0} bytes",
                    "Done",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.ToString(), "Write failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Nintendo DS Container Scanner/Extractor Tool Menu Hook ---
        private void containerScannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select NDS container (Deadly Silence style)",
                Filter = "All files (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            using var fbd = new FolderBrowserDialog
            {
                Description = "Select output folder",
                UseDescriptionForTitle = true
            };

            if (fbd.ShowDialog(this) != DialogResult.OK)
                return;

            string outputRoot = fbd.SelectedPath;

            try
            {
                using var fs = File.OpenRead(ofd.FileName);

                // 1) Scan container
                var entries = ResidentEvilDeadlySilenceExtractor.Scan(fs);

                if (entries.Count == 0)
                {
                    MessageBox.Show(this, "No entries found.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 2) Extract with proper extension detection
                foreach (var entry in entries)
                {
                    byte[] bytes = ResidentEvilDeadlySilenceExtractor.ExtractEntry(fs, entry);

                    var parts = entry.Name.Split('/', StringSplitOptions.RemoveEmptyEntries);

                    string relPath;
                    if (parts.Length >= 3)
                    {
                        relPath = Path.Combine(parts[0], parts[1], parts[2].TrimEnd('.'));
                    }
                    else
                    {
                        relPath = entry.Name.Replace('/', Path.DirectorySeparatorChar).TrimEnd('.');
                    }

                    string basePath = Path.Combine(outputRoot, relPath);
                    Directory.CreateDirectory(Path.GetDirectoryName(basePath)!);

                    string ext = NintendoMagic.GuessExtension(bytes);
                    if (string.IsNullOrEmpty(ext))
                        ext = entry.IsCompressed ? ".dec" : ".bin";

                    File.WriteAllBytes(basePath + ext, bytes);
                }

                MessageBox.Show(this,
                    $"Extraction complete.\n\nEntries: {entries.Count}",
                    "Done",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.ToString(),
                    "Extraction failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // PlayStation TIM Tool - Export TIM to PNG 
        private void tIMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Open TIM",
                Filter = "PlayStation TIM (*.tim)|*.tim|All files (*.*)|*.*"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            using var sfd = new SaveFileDialog
            {
                Title = "Save PNG",
                Filter = "PNG Image (*.png)|*.png",
                FileName = Path.ChangeExtension(Path.GetFileName(ofd.FileName), ".png")
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                TimPng.ExportTimToPng(ofd.FileName, sfd.FileName);
                MessageBox.Show(this, "Exported PNG successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.ToString(), "TIM → PNG failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //PNG to Sony PS1 TIM Tool - Import PNG to TIM
        private void pNG2TIMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Open PNG",
                Filter = "PNG Image (*.png)|*.png|All files (*.*)|*.*"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            using var sfd = new SaveFileDialog
            {
                Title = "Save TIM",
                Filter = "PlayStation TIM (*.tim)|*.tim",
                FileName = Path.ChangeExtension(Path.GetFileName(ofd.FileName), ".tim")
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                TimPng.ImportPngToTimFile(ofd.FileName, sfd.FileName);
                MessageBox.Show(this, "Imported TIM successfully (8bpp).");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.ToString(), "PNG → TIM failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Classic Resident Evil MSG Tool (Bio1/Bio2/Bio3)
        private void mSGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new ClassicREmsgTool();
            editor.Show(this);
        }

        private void mSGToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new ClassicREmsgTool();
            editor.Show(this);
        }

        private void mSGToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var editor = new ClassicREmsgTool();
            editor.Show(this);
        }

        //Classic Rebirth BGM XML Editor Menu Hooks
        private void bGMXMLEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new RebirthBgmXmlEditorForm();
            editor.Show(this);
        }

        private void bGMXMLEditorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new RebirthBgmXmlEditorForm();
            editor.Show(this);
        }

        private void bGMXMLEditorToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var editor = new RebirthBgmXmlEditorForm();
            editor.Show(this);
        }
        private void bGMXMLEditorToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var editor = new RebirthBgmXmlEditorForm();
            editor.Show(this);
        }

        //PIX/TIM viewer menu hooks
        private void pIXToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        private void pIXToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        private void tIMToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        private void tIMToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        private void tIMToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }
        private void tIMViewerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        private void tIMToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            //Survivor
            var editor = new Biohazard_PIX_Viewer();
            editor.Show(this);
        }

        //BSS Manager/Viewer Hookers
        private void bSSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new BssViewerForm();
            editor.Show(this);
        }

        private void bSSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new BssViewerForm();
            editor.Show(this);
        }

        private void bSSToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var editor = new BssViewerForm();
            editor.Show(this);
        }

        //File Editor Menu Hooks
        private void fileEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //BiohazardFileEditor
            var editor = new BiohazardFileEditor();
            editor.Show(this);
        }

        private void fileEditorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardFileEditor();
            editor.Show(this);
        }

        private void fileEditorToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardFileEditor();
            editor.Show(this);
        }

        private void fileEditorToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var editor = new BiohazardFileEditor();
            editor.Show(this);
        }

        //Biohazard 2 SAP Viewer Menu Hook
        private void sAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editor = new ToolHazardSoundPlayerForm();
            editor.Show(this);

        }

        private void versionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string aboutMessage = $"Tool Hazard {UpdateService.CurrentVersionText}\n\n" +
                "A modern, all-in-one modding and research utility designed for classic survival horror titles " +
                "such as Biohazard / Resident Evil 1–3, White Day (2001), and legacy console formats.\n\n" +
                "Originally evolved from the White Day Mod Tool.\n\n" +
                "@Mehrqarox";

            MessageBox.Show(aboutMessage, "About Tool Hazard", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void documentationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Open GitHub documentation in default browser
            string url = "https://github.com/mehrqarox/Tool_Hazard/wiki";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open documentation URL:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //RE4 (2007) GCA Unpack & Menu Hook
        private void extractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RE4 (2007) GCA Unpack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil 4 (2007) (*.gca)|*.DAT|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        UpdateStatus("Extracting...");
                        Biohazard.GCA.Extract.ExtractFile(selectedFile);
                        //EmdTool.Unpack(selectedFile, BioVersion.Biohazard1, EmdTool.Format.Original);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error:\n{ex.Message}", "GCA Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                UpdateStatus("Extracted");
            }
        }

        private void repackToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //Repack.RepackFile(filePath);
            //RE4 (2007) GCA Repack
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Resident Evil 4 (2007) GCA Index (*.idxgca)|*.IDXGCA|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    //try catch errors
                    try
                    {
                        UpdateStatus("Repacking...");
                        Biohazard.GCA.Repack.RepackFile(selectedFile);
                    }
                    catch (Exception ex)
                    {
                        UpdateStatus($"Error:\n{ex.Message}");
                        MessageBox.Show($"Error:\n{ex.Message}", "GCA Tool",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                UpdateStatus("Repacked.");
            }
        }


        private void decompressToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Title = "Select RE4 UHD LFS File";
                open.Filter = "RE4 LFS Files (*.lfs)|*.lfs|All Files (*.*)|*.*";

                if (open.ShowDialog() != DialogResult.OK)
                    return;

                using (SaveFileDialog save = new SaveFileDialog())
                {
                    save.Title = "Save Decompressed File";
                    save.FileName = Path.GetFileNameWithoutExtension(open.FileName);
                    save.Filter = "All Files (*.*)|*.*";

                    if (save.ShowDialog() != DialogResult.OK)
                        return;

                    try
                    {
                        Tool_Hazard.Biohazard.RE4.LFS.Decompress(
                            open.FileName,
                            save.FileName);

                        MessageBox.Show(
                            "LFS decompression completed successfully.",
                            "RE4 UHD LFS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"LFS decompression failed:\n\n{ex.Message}",
                            "RE4 UHD LFS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void compressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Title = "Select File to Compress";
                open.Filter = "All Files (*.*)|*.*";

                if (open.ShowDialog() != DialogResult.OK)
                    return;

                using (SaveFileDialog save = new SaveFileDialog())
                {
                    save.Title = "Save RE4 UHD LFS File";
                    save.FileName = Path.GetFileName(open.FileName) + ".lfs";
                    save.Filter = "RE4 LFS Files (*.lfs)|*.lfs|All Files (*.*)|*.*";

                    if (save.ShowDialog() != DialogResult.OK)
                        return;

                    try
                    {
                        Tool_Hazard.Biohazard.RE4.LFS.Compress(
                            open.FileName,
                            save.FileName);

                        MessageBox.Show(
                            "LFS compression completed successfully.",
                            "RE4 UHD LFS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"LFS compression failed:\n\n{ex.Message}",
                            "RE4 UHD LFS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }
        // RE4 (2005) DAT-family archive extract (auto-detects byte order)
        private async void extractToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // DAT/UDAS/MAP/DAS: little endian (2007/UHD) and big endian (GC/Wii/X360/PS3).
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select RE4 DAT-family Archive (auto endian)";
                ofd.Filter = "RE4 Archives (*.dat;*.udas;*.map;*.das)|*.dat;*.udas;*.map;*.das|All Files (*.*)|*.*";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    string outputDirectory = Path.Combine(
                        Path.GetDirectoryName(filePath) ?? string.Empty,
                        Path.GetFileNameWithoutExtension(filePath) + "_" + Path.GetExtension(filePath).TrimStart('.').ToUpper() + "_extracted"
                    );

                    try
                    {
                        toolStripStatusLabel1.Text = "Extracting archive...";

                        int totalFiles = await Task.Run(() =>
                            Re4BigEndianArchive.Extract(filePath, outputDirectory, (statusMessage, percent) =>
                            {
                                this.Invoke((Action)(() =>
                                {
                                    toolStripStatusLabel1.Text = $"[{percent}%] {statusMessage}";
                                }));
                            })
                        );

                        toolStripStatusLabel1.Text = $"Extracted {totalFiles} file(s) to: {Path.GetFileName(outputDirectory)}";
                        MessageBox.Show($"Extraction completed successfully!\n\nExtracted {totalFiles} files to:\n{outputDirectory}",
                                        "RE4 Extractor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        toolStripStatusLabel1.Text = "Extraction failed.";
                        MessageBox.Show($"Extraction error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // RE4 (2005) DAT-family archive repack
        private async void repackToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            // Repack using the archive type and byte order stored in repack_index.txt.
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select an extracted RE4 archive folder containing repack_index.txt";
                fbd.ShowNewFolderButton = false;

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string selectedFolder = fbd.SelectedPath;
                    string parentFolder = Path.GetDirectoryName(selectedFolder) ?? string.Empty;
                    string folderName = Path.GetFileName(selectedFolder);

                    string archiveExtension = ".dat";
                    string indexPath = Path.Combine(selectedFolder, "repack_index.txt");
                    if (File.Exists(indexPath))
                    {
                        string? typeLine = File.ReadLines(indexPath)
                            .FirstOrDefault(line => line.StartsWith("ArchiveType=", StringComparison.OrdinalIgnoreCase));
                        string archiveType = typeLine?.Substring("ArchiveType=".Length).Trim().ToLowerInvariant() ?? "dat";
                        if (archiveType is "dat" or "udas" or "map" or "das")
                            archiveExtension = "." + archiveType;
                    }

                    string defaultOutputName = folderName.Replace("_extracted", "") + archiveExtension;

                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Title = "Save Repacked RE4 Archive";
                        sfd.Filter = "RE4 Archives (*.dat;*.udas;*.map;*.das)|*.dat;*.udas;*.map;*.das|All Files (*.*)|*.*";
                        sfd.InitialDirectory = parentFolder;
                        sfd.FileName = defaultOutputName;

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            string targetFile = sfd.FileName;

                            try
                            {
                                toolStripStatusLabel1.Text = "Repacking archive...";

                                int repackedCount = await Task.Run(() =>
                                    Re4BigEndianArchive.Repack(selectedFolder, targetFile, (statusMessage, percent) =>
                                    {
                                        this.Invoke((Action)(() =>
                                        {
                                            toolStripStatusLabel1.Text = $"[{percent}%] {statusMessage}";
                                        }));
                                    })
                                );

                                toolStripStatusLabel1.Text = $"Repacked {repackedCount} file(s) into: {Path.GetFileName(targetFile)}";
                                MessageBox.Show($"Repack completed successfully!\n\nPacked {repackedCount} files into:\n{targetFile}",
                                                "RE4 Repacker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                toolStripStatusLabel1.Text = "Repack failed.";
                                MessageBox.Show($"Repack error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void bSSToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var editor = new BssViewerForm();
            editor.Show(this);
        }

        private void vHVBToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                // Just create and show the form. 
                // The SampleManagerForm will handle prompting for files in its Shown event.
                ToolHazardSoundPlayerForm managerForm = new ToolHazardSoundPlayerForm();
                managerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Sample Manager: {ex.Message}", "Form Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Resident Evil 0 (GameCube / Wii) ---------------------------------

        private void Re0ArcExtract_Click(object? sender, EventArgs e) => ExtractRe0Arc(decompressAlz: false);

        private void Re0ArcExtractAlz_Click(object? sender, EventArgs e) => ExtractRe0Arc(decompressAlz: true);

        private void ExtractRe0Arc(bool decompressAlz)
        {
            using var open = new OpenFileDialog
            {
                Title = "Open an RE0 ARC archive",
                Filter = "RE0 archive (*.arc)|*.arc|All files (*.*)|*.*"
            };
            if (open.ShowDialog(this) != DialogResult.OK)
                return;

            using var folder = new FolderBrowserDialog
            {
                Description = "Choose a folder to extract the archive into"
            };
            if (folder.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using FileStream stream = File.OpenRead(open.FileName);
                int count = Re0Arc.ExtractAll(stream, folder.SelectedPath, decompressAlz);
                UpdateStatus(
                    $"RE0 ARC: extracted {count} file(s){(decompressAlz ? " (ALZ entries decompressed)" : "")} to {folder.SelectedPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not extract the archive:\n\n{ex.Message}",
                    "RE0 ARC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Re0ArcPack_Click(object? sender, EventArgs e)
        {
            using var folder = new FolderBrowserDialog
            {
                Description = "Choose the folder with the files to pack"
            };
            if (folder.ShowDialog(this) != DialogResult.OK)
                return;

            using var save = new SaveFileDialog
            {
                Title = "Save RE0 ARC archive",
                Filter = "RE0 archive (*.arc)|*.arc",
                FileName = new DirectoryInfo(folder.SelectedPath).Name + ".arc"
            };
            if (save.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                IReadOnlyList<Re0ArcFile> files = Re0Arc.ReadDirectory(folder.SelectedPath);
                using FileStream stream = File.Create(save.FileName);
                Re0Arc.Write(stream, files);
                UpdateStatus($"RE0 ARC: packed {files.Count} file(s) into {Path.GetFileName(save.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not pack the archive:\n\n{ex.Message}",
                    "RE0 ARC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Re0MhpExtract_Click(object? sender, EventArgs e)
        {
            using var open = new OpenFileDialog
            {
                Title = "Open RE0 MHP background file(s)",
                Filter = "RE0 backgrounds (*.mhp)|*.mhp|All files (*.*)|*.*",
                Multiselect = true
            };
            if (open.ShowDialog(this) != DialogResult.OK)
                return;

            using var folder = new FolderBrowserDialog
            {
                Description = "Choose a folder to extract the background images into"
            };
            if (folder.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                int totalFrames = 0;
                foreach (string fileName in open.FileNames)
                {
                    string outputDir = Path.Combine(
                        folder.SelectedPath, Path.GetFileNameWithoutExtension(fileName));
                    Directory.CreateDirectory(outputDir);

                    IReadOnlyList<MhpFrame> frames = MhpFile.ExtractFrames(File.ReadAllBytes(fileName));
                    foreach (MhpFrame frame in frames)
                    {
                        string framePath = Path.Combine(outputDir, $"frame_{frame.Index:D3}");
                        File.WriteAllBytes(framePath + ".jpg", frame.Data);

                        // Stored JPEGs are often malformed in small ways; GDI+ decodes them
                        // anyway, so also write a clean lossless PNG copy for editing.
                        try
                        {
                            using var stream = new MemoryStream(frame.Data);
                            using Image image = Image.FromStream(stream);
                            image.Save(framePath + ".png", System.Drawing.Imaging.ImageFormat.Png);
                        }
                        catch
                        {
                            // Keep the original JPEG even when GDI+ cannot decode it.
                        }
                        totalFrames++;
                    }
                }

                UpdateStatus(
                    $"RE0 MHP: extracted {totalFrames} background image(s) to {folder.SelectedPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not extract the background images:\n\n{ex.Message}",
                    "RE0 MHP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Re0AlzDecompress_Click(object? sender, EventArgs e)
        {
            using var open = new OpenFileDialog
            {
                Title = "Open an ALZ / LZ file",
                Filter = "ALZ / LZ (*.alz;*.lz)|*.alz;*.lz|All files (*.*)|*.*"
            };
            if (open.ShowDialog(this) != DialogResult.OK)
                return;

            using var save = new SaveFileDialog
            {
                Title = "Save the decompressed file",
                Filter = "All files (*.*)|*.*",
                FileName = Path.GetFileNameWithoutExtension(open.FileName)
            };
            if (save.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                byte[] data = AlzCodec.Decompress(File.ReadAllBytes(open.FileName));
                File.WriteAllBytes(save.FileName, data);
                UpdateStatus($"ALZ: decompressed {data.Length:N0} bytes to {Path.GetFileName(save.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not decompress the file:\n\n{ex.Message}",
                    "ALZ / LZ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Re0AlzCompress_Click(object? sender, EventArgs e)
        {
            using var open = new OpenFileDialog
            {
                Title = "Open a file to compress",
                Filter = "All files (*.*)|*.*"
            };
            if (open.ShowDialog(this) != DialogResult.OK)
                return;

            using var save = new SaveFileDialog
            {
                Title = "Save the compressed file",
                Filter = "ALZ (*.alz)|*.alz|All files (*.*)|*.*",
                FileName = Path.GetFileName(open.FileName) + ".alz"
            };
            if (save.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                byte[] source = File.ReadAllBytes(open.FileName);
                byte[] data = AlzCodec.Compress(source, 2);
                File.WriteAllBytes(save.FileName, data);
                double ratio = source.Length == 0 ? 100 : data.Length * 100.0 / source.Length;
                UpdateStatus($"ALZ: compressed {source.Length:N0} -> {data.Length:N0} bytes ({ratio:N0}%)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not compress the file:\n\n{ex.Message}",
                    "ALZ / LZ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
