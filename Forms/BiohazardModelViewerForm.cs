#nullable enable
using System.Numerics;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Tool_Hazard.Biohazard.Model;
using Tool_Hazard.Biohazard;
using Tool_Hazard.Biohazard.Model;
using Tool_Hazard.Biohazard.RE4;
using Tool_Hazard.White_Day;

namespace Tool_Hazard.Forms;

public sealed class BiohazardModelViewerForm : Form
{
    private readonly ModelViewport _viewport = new() { Dock = DockStyle.Fill };
    private readonly ComboBox _mesh = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    // PartListBox keeps checking tied to the check box itself, so clicking a row
    // only selects (and highlights) that part.
    private readonly PartListBox _parts = new() { Dock = DockStyle.Fill };
    private readonly Label _details = new() { AutoSize = false, Dock = DockStyle.Bottom, Height = 124, Padding = new Padding(6) };
    private readonly Label _partInfo = new() { AutoSize = false, Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(6) };
    private readonly ComboBox _animation = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly Button _playPause = new() { Text = "Play", AutoSize = true };
    private readonly TrackBar _timeline = new() { Minimum = 0, Maximum = 0, TickStyle = TickStyle.None, Width = 330, AutoSize = false, Height = 28 };
    private readonly Label _frameLabel = new() { Text = "0 / 0", AutoSize = true, Padding = new Padding(4, 6, 0, 0) };
    private readonly NumericUpDown _speed = new() { Minimum = 10, Maximum = 400, Value = 100, Increment = 10, Width = 62 };
    private readonly System.Windows.Forms.Timer _animationTimer = new() { Interval = 33 };
    private ModelFile? _model;
    private SurvivorNab? _survivor;
    private SurvivorHmd? _survivorHmd;
    private Re4BinModel? _re4Bin;
    private Re4PmdModel? _re4Pmd;
    private Re4ScenarioSmd? _re4Scenario;
    private Re4TplDocument? _re4Tpl;
    private Re4PackDocument? _re4Pack;
    private readonly Dictionary<string, Bitmap> _re4PackTextures = new(StringComparer.OrdinalIgnoreCase);
    private List<Re4MeshPart>? _re4GenericParts;
    private string? _re4KindLabel;
    private WhiteDayPetModel? _petModel;
    private string? _petKindLabel;
    private readonly Dictionary<string, Bitmap> _petTextures = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<int> _petPartMeshes = new();
    private readonly List<int> _petPartBones = new();
    private readonly Dictionary<string, string> _petTexturePaths = new(StringComparer.OrdinalIgnoreCase);
    private TimFile? _texture;
    private string? _texturePath;
    private string? _path;
    private IEdd? _edd;
    private Emr? _skeleton;
    private Re3VertexBindData? _re3VertexBind;
    private readonly List<AnimationChoice> _animations = new();
    private List<RenderPart> _renderParts = new();
    private int _animationTime;
    private bool _updatingTimeline;

    public BiohazardModelViewerForm(string? initialPath = null)
    {
        Text = "Tool Hazard Model Viewer - RE1 / RE2 / RE3 / Survivor PC / RE4 / White Day";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 500);
        Size = new Size(1050, 720);
        var menu = new MenuStrip();
        var file = new ToolStripMenuItem("File");
        var open = new ToolStripMenuItem("Open...", null, (_, _) => PromptOpen()) { ShortcutKeys = Keys.Control | Keys.O };
        var saveAs = new ToolStripMenuItem("Save model as...", null, (_, _) => SaveModelAs()) { ShortcutKeys = Keys.Control | Keys.Shift | Keys.S };
        var exit = new ToolStripMenuItem("Exit", null, (_, _) => Close());
        file.DropDownItems.AddRange(new ToolStripItem[] { open, saveAs, new ToolStripSeparator(), exit });
        var view = new ToolStripMenuItem("View");
        var smooth = new ToolStripMenuItem("Smooth shading") { CheckOnClick = true, Checked = true };
        smooth.CheckedChanged += (_, _) => _viewport.SmoothShading = smooth.Checked;
        var textures = new ToolStripMenuItem("Show textures") { CheckOnClick = true, Checked = true };
        textures.CheckedChanged += (_, _) => _viewport.TexturesVisible = textures.Checked;
        view.DropDownItems.AddRange(new ToolStripItem[] { smooth, textures, new ToolStripSeparator() });
        view.DropDownItems.Add(new ToolStripMenuItem("Reset camera", null, (_, _) => _viewport.ResetCamera()) { ShortcutKeys = Keys.Control | Keys.R });
        view.DropDownItems.Add(new ToolStripMenuItem("Toggle wireframe", null, (_, _) => _viewport.Wireframe = !_viewport.Wireframe) { ShortcutKeys = Keys.Control | Keys.W });
        // No ShortcutKeys here: WinForms rejects a bare numpad key as an invalid menu
        // shortcut and throws InvalidEnumArgumentException at construction.
        view.DropDownItems.Add(new ToolStripMenuItem("Front view", null, (_, _) => _viewport.SetViewPreset(0f, 0f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Right view", null, (_, _) => _viewport.SetViewPreset(-MathF.PI / 2f, 0f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Back view", null, (_, _) => _viewport.SetViewPreset(MathF.PI, 0f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Left view", null, (_, _) => _viewport.SetViewPreset(MathF.PI / 2f, 0f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Top view", null, (_, _) => _viewport.SetViewPreset(0f, 1.5f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Bottom view", null, (_, _) => _viewport.SetViewPreset(0f, -1.5f)));
        view.DropDownItems.Add(new ToolStripMenuItem("Isometric view", null, (_, _) => _viewport.SetViewPreset(-0.55f, 0.25f)));
        var grid = new ToolStripMenuItem("Show grid") { CheckOnClick = true, Checked = true };
        grid.CheckedChanged += (_, _) => _viewport.ShowGrid = grid.Checked;
        view.DropDownItems.Add(grid);
        var bones = new ToolStripMenuItem("Show bones") { CheckOnClick = true, Checked = false };
        bones.CheckedChanged += (_, _) => _viewport.ShowBones = bones.Checked;
        bones.ShortcutKeys = Keys.Control | Keys.B;
        view.DropDownItems.Add(bones);
        var meshMenu = new ToolStripMenuItem("Mesh");
        var exportMenu = new ToolStripMenuItem("Export");
        exportMenu.DropDownItems.AddRange(new ToolStripItem[] {
            new ToolStripMenuItem("Whole mesh (OBJ, native vertex order)...", null, (_, _) => ExportMesh(false, false)),
            new ToolStripMenuItem("Selected part (OBJ, native vertex order)...", null, (_, _) => ExportMesh(true, false)),
            new ToolStripSeparator(),
            new ToolStripMenuItem("Whole mesh (native)...", null, (_, _) => ExportMesh(false, true)),
            new ToolStripMenuItem("Selected part (native)...", null, (_, _) => ExportMesh(true, true))
        });
        var importMenu = new ToolStripMenuItem("Import");
        importMenu.DropDownItems.AddRange(new ToolStripItem[] {
            new ToolStripMenuItem("Whole mesh from OBJ...", null, (_, _) => ReplaceMesh(false, false)),
            new ToolStripMenuItem("Selected part from OBJ...", null, (_, _) => ReplaceMesh(true, false)),
            new ToolStripSeparator(),
            new ToolStripMenuItem("Whole mesh positions only (morph-safe OBJ)...", null, (_, _) => ReplaceMorphSafeMesh(false)),
            new ToolStripMenuItem("Selected part positions only (morph-safe OBJ)...", null, (_, _) => ReplaceMorphSafeMesh(true)),
            new ToolStripSeparator(),
            new ToolStripMenuItem("Whole mesh from native...", null, (_, _) => ReplaceMesh(false, true)),
            new ToolStripMenuItem("Selected part from native...", null, (_, _) => ReplaceMesh(true, true))
        });
        var scaleMenu = new ToolStripMenuItem("Scale");
        scaleMenu.DropDownItems.AddRange(new ToolStripItem[] {
            new ToolStripMenuItem("Selected part...", null, (_, _) => ScaleMesh(true)),
            new ToolStripMenuItem("Whole mesh...", null, (_, _) => ScaleMesh(false))
        });
        meshMenu.DropDownItems.AddRange(new ToolStripItem[] { exportMenu, importMenu, new ToolStripSeparator(), scaleMenu,
            new ToolStripMenuItem("Fit selected part to size...", null, (_, _) => FitSelectedPart()),
            new ToolStripMenuItem("Adjust selected part UVs...", null, (_, _) => AdjustPartUvs()),
            new ToolStripMenuItem("Weld vertices by distance + recalculate normals (outside)...", null, (_, _) => WeldSurvivorNormals()) });
        var textureMenu = new ToolStripMenuItem("Texture");
        textureMenu.DropDownItems.AddRange(new ToolStripItem[] {
            new ToolStripMenuItem("Load texture...", null, (_, _) => PromptTexture()),
            new ToolStripMenuItem("Clear texture", null, (_, _) => { _texture = null; _texturePath = null; LoadSelectedMesh(); }),
            new ToolStripSeparator(),
            new ToolStripMenuItem("View texture...", null, (_, _) => ViewTexture()),
            new ToolStripMenuItem("Export texture image...", null, (_, _) => ExportTexture()),
            new ToolStripMenuItem("Replace/import texture image...", null, (_, _) => ReplaceTextureImage())
        });
        var animationMenu = new ToolStripMenuItem("Animation");
        animationMenu.DropDownItems.AddRange(new ToolStripItem[] {
            new ToolStripMenuItem("Export current animation for Blender (BVH)...", null, (_, _) => ExportBvhAnimation()),
            new ToolStripMenuItem("Export current animation (skeletal JSON)...", null, (_, _) => ExportSkeletalAnimation()),
            new ToolStripMenuItem("Export current native animation bank...", null, (_, _) => ExportNativeAnimationBank()),
            new ToolStripSeparator(),
            new ToolStripMenuItem("Replace classic native animation bank...", null, (_, _) => ReplaceClassicAnimationBank()),
            new ToolStripMenuItem("Replace compatible Survivor NAC bank...", null, (_, _) => ReplaceSurvivorAnimationBank())
        });
        menu.Items.AddRange(new ToolStripItem[] { file, view, meshMenu, textureMenu, animationMenu });
        MainMenuStrip = menu;

        var sidebar = new Panel { Dock = DockStyle.Right, Width = 230, Padding = new Padding(8) };
        var playback = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(6, 5, 6, 4), WrapContents = false };
        var previous = new Button { Text = "◀", AutoSize = true };
        var next = new Button { Text = "▶", AutoSize = true };
        playback.Controls.AddRange(new Control[] { new Label { Text = "Animation", AutoSize = true, Padding = new Padding(0, 7, 0, 0) }, _animation, previous, _playPause, next, _timeline, _frameLabel, new Label { Text = "Speed %", AutoSize = true, Padding = new Padding(8, 7, 0, 0) }, _speed });
        var meshLabel = new Label { Text = "Mesh", Dock = DockStyle.Top, Height = 22 };
        _mesh.Dock = DockStyle.Top;
        var partsLabel = new Label { Text = "Visible parts", Dock = DockStyle.Top, Height = 28, Padding = new Padding(0, 7, 0, 0) };
        sidebar.Controls.Add(_parts);
        sidebar.Controls.Add(partsLabel);
        sidebar.Controls.Add(_mesh);
        sidebar.Controls.Add(meshLabel);
        sidebar.Controls.Add(_partInfo);
        sidebar.Controls.Add(_details);

        Controls.Add(_viewport);
        Controls.Add(sidebar);
        Controls.Add(playback);
        Controls.Add(menu);

        _mesh.SelectedIndexChanged += (_, _) => LoadSelectedMesh();
        _parts.ItemCheck += (_, e) => BeginInvoke(new Action(() =>
        {
            _viewport.SetPartVisible(e.Index, e.NewValue == CheckState.Checked);
        }));
        _parts.SelectedIndexChanged += (_, _) =>
        {
            _viewport.SelectPart(_parts.SelectedIndex);
            UpdatePartInfo();
        };
        _animation.SelectedIndexChanged += (_, _) => SelectAnimation();
        _playPause.Click += (_, _) => SetPlaying(!_animationTimer.Enabled);
        previous.Click += (_, _) => StepAnimation(-1);
        next.Click += (_, _) => StepAnimation(1);
        _timeline.ValueChanged += (_, _) =>
        {
            if (_updatingTimeline) return;
            _animationTime = _timeline.Value;
            ApplyCurrentPose();
        };
        _animationTimer.Tick += (_, _) => StepAnimation(1);

        Shown += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(initialPath)) Open(initialPath);
            else PromptOpen();
        };
    }

    private void PromptOpen()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open Biohazard model (classic or RE4 / White Day PET)",
            Filter = "All supported models (*.emd;*.pld;*.nab;*.hmd;*.bin;*.pmd;*.smx;*.smd;*.obj;*.pet)|*.emd;*.pld;*.nab;*.hmd;*.bin;*.pmd;*.smx;*.smd;*.obj;*.pet|Biohazard models (*.emd;*.pld;*.nab;*.hmd)|*.emd;*.pld;*.nab;*.hmd|RE4 models (*.bin;*.pmd;*.smx)|*.bin;*.pmd;*.smx|Scenario / generic (*.smd;*.obj)|*.smd;*.obj|White Day PET (*.pet)|*.pet|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) Open(dialog.FileName);
    }

    private void Open(string path)
    {
        try
        {
            // Clear any PET state so the mesh-dropdown dispatch below can't
            // accidentally rebuild a stale PET mesh (SelectedIndexChanged fires
            // LoadSelectedMesh() synchronously).
            ClearPetState();
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".bin" || ext == ".pmd" || ext == ".smx" || ext == ".obj" || (ext == ".smd" && Re4Detect.IsTextSmd(path)))
            {
                OpenRe4(path);
                return;
            }
            if (Path.GetExtension(path).Equals(".pet", StringComparison.OrdinalIgnoreCase))
            {
                OpenPet(path);
                return;
            }
            if (ext == ".smd" && Re4ScenarioSmd.IsScenarioSmd(File.ReadAllBytes(path)))
            {
                OpenRe4(path);
                return;
            }
            if (Path.GetExtension(path).Equals(".nab", StringComparison.OrdinalIgnoreCase))
            {
                OpenSurvivor(path);
                return;
            }
            if (Path.GetExtension(path).Equals(".hmd", StringComparison.OrdinalIgnoreCase))
            {
                OpenSurvivorHmd(path);
                return;
            }
            ClearRe4State();
            // Classic Biohazard 1-3 models are authored facing +X.
            _viewport.ForwardYaw = MathF.PI / 2f;
            ModelFile model = ModelFile.FromFile(path);
            _model = model;
            _survivor = null;
            _survivorHmd = null;
            _path = path;
            SetPlaying(false);
            LoadAnimations(model);
            LoadDefaultTexture(model, path);
            _mesh.BeginUpdate();
            _mesh.Items.Clear();
            int number = 0;
            int firstContentMesh = -1;
            for (int i = 0; i < model.NumChunks; i++)
            {
                if (model.GetChunkKind(i) != ModelFile.ChunkKind.Mesh) continue;
                bool empty = IsEmptyMeshChunk(model, number);
                _mesh.Items.Add(empty ? $"Mesh {number} (empty)" : $"Mesh {number}");
                if (!empty && firstContentMesh < 0) firstContentMesh = number;
                number++;
            }
            _mesh.EndUpdate();
            if (_mesh.Items.Count == 0) throw new InvalidDataException("The model contains no mesh chunks.");
            // RE3 EMDs routinely carry an empty first mesh chunk (chunk 13) and keep
            // the body in the second one, so selecting index 0 opened a blank view.
            _mesh.SelectedIndex = firstContentMesh >= 0 ? firstContentMesh : 0;
            Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Open failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenSurvivor(string path)
    {
        SurvivorNab survivor = SurvivorNab.FromFile(path);
        _viewport.ForwardYaw = MathF.PI;
        _survivor = survivor;
        _survivorHmd = null;
        _model = null;
        _path = path;
        _texture = null;
        _texturePath = "Embedded NAB texture";
        SetPlaying(false);
        _animations.Clear();
        _animation.Items.Clear();
        if (survivor.HasAnimations)
        {
            for (int i = 0; i < survivor.SelectorCount; i++)
                _animation.Items.Add($"Selector {i:X2} ({survivor.GetAnimationDuration(i)} frames)");
        }
        _animation.Enabled = _playPause.Enabled = _timeline.Enabled = _animation.Items.Count != 0;
        if (_animation.Items.Count != 0) _animation.SelectedIndex = 0;
        else UpdateTimeline(0, 0);
        _mesh.Items.Clear();
        _mesh.Items.Add("Survivor PC mesh");
        _mesh.SelectedIndex = 0;
        LoadSurvivorMesh();
        if (survivor.HasAnimations) ApplyCurrentPose();
        Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
    }

    private void OpenSurvivorHmd(string path)
    {
        SurvivorHmd hmd = SurvivorHmd.FromFile(path);
        _viewport.ForwardYaw = MathF.PI;
        _survivorHmd = hmd;
        _survivor = null;
        _model = null;
        _path = path;
        _texture = null;
        _texturePath = null;
        SetPlaying(false);
        _animations.Clear();
        _animation.Items.Clear();
        _animation.Enabled = _playPause.Enabled = _timeline.Enabled = false;
        UpdateTimeline(0, 0);
        _mesh.Items.Clear();
        _mesh.Items.Add("HMD scene / actor data");
        _mesh.SelectedIndex = 0;
        LoadSurvivorHmd();
        Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
    }

    // ---- RE4 integration ----
    // Decoders live in Biohazard/RE4/*.cs (MIT). The viewer renders via the
    // existing software ModelViewport by mapping RE4 parts onto RenderPart and
    // RE4 PACK textures onto a single BitmapTexture atlas (UVs pre-scaled).

    private void ClearRe4State()
    {
        _re4Bin = null; _re4Pmd = null; _re4Scenario = null; _re4GenericParts = null;
        _re4KindLabel = null;
    }

    private static class Re4Detect
    {
        public static bool IsTextSmd(string path)
        {
            try
            {
                using var r = File.OpenText(path);
                for (int i = 0; i < 8; i++)
                {
                    string? line = r.ReadLine();
                    if (line == null) return false;
                    string t = line.Trim();
                    if (t.Length == 0 || t.StartsWith("//")) continue;
                    return t.ToLowerInvariant().StartsWith("version");
                }
            }
            catch { }
            return false;
        }
    }

    private void OpenRe4(string path)
    {
        ClearRe4State();
        _viewport.ForwardYaw = 0f;
        _model = null; _survivor = null; _survivorHmd = null;
        _texture = null; _texturePath = null;
        _path = path;
        SetPlaying(false);
        _animations.Clear(); _animation.Items.Clear();
        _animation.Enabled = _playPause.Enabled = _timeline.Enabled = false;
        UpdateTimeline(0, 0);
        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext == ".bin")
        {
            _re4Bin = Re4BinModel.Load(path);
            _re4KindLabel = _re4Bin.Description;
            _re4Tpl = TryAutoLoadTpl(path);
        }
        else if (ext == ".pmd")
        {
            _re4Pmd = Re4PmdModel.Load(path);
            _re4KindLabel = $"RE4 2007 PMD - {Path.GetFileName(path)}";
            TryAutoLoadPackTexturesForPmd(path);
        }
        else if (ext == ".smx")
        {
            var entries = Re4SmxModel.Load(path);
            _re4GenericParts = new List<Re4MeshPart>();
            _re4KindLabel = $"RE4 SMX - {Path.GetFileName(path)} ({entries.Count} entries)";
            ShowRe4Info($"SMX opened: {entries.Count} entries.\r\nMode values: {string.Join(", ", entries.Select(e => e.Mode))}\r\nThis is a metadata-only preview; load a BIN/PMD for geometry.");
            _mesh.Items.Clear();
            _mesh.Items.Add("SMX metadata (no geometry)");
            _mesh.SelectedIndex = 0;
            _details.Text = $"Game: Resident Evil 4\r\nType: SMX metadata\r\nEntries: {entries.Count:N0}\r\nFirst entry: Model={entries.FirstOrDefault()?.UseSmxId} Mode={entries.FirstOrDefault()?.Mode}";
            _renderParts = new List<RenderPart>();
            _viewport.SetModel(new List<RenderPart>(), null);
            Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
            return;
        }
        else if (ext == ".obj")
        {
            _re4GenericParts = Re4MeshIo.ImportObj(path);
            _re4KindLabel = $"OBJ - {Path.GetFileName(path)}";
        }
        else if (ext == ".smd")
        {
            if (Re4Detect.IsTextSmd(path))
            {
                _re4GenericParts = Re4MeshIo.ImportSmd(path);
                _re4KindLabel = $"Text SMD - {Path.GetFileName(path)}";
            }
            else
            {
                _re4Scenario = Re4ScenarioSmd.Load(path);
                _re4KindLabel = $"Scenario SMD - {Path.GetFileName(path)} ({_re4Scenario.Lines.Count} lines, BINs: {string.Join(",", _re4Scenario.Bins.Keys)})";
                // Show first embedded BIN if present.
                if (_re4Scenario.Bins.Count > 0) _re4Bin = _re4Scenario.Bins.OrderBy(k => k.Key).First().Value;
                else throw new InvalidDataException("Scenario SMD contains no embedded BINs.");
            }
        }
        else
        {
            throw new InvalidDataException($"Unsupported RE4 file: {ext}");
        }
        _mesh.BeginUpdate();
        _mesh.Items.Clear();
        var parts = CurrentRe4Parts();
        for (int i = 0; i < parts.Count; i++) _mesh.Items.Add(parts[i].Name);
        if (parts.Count == 0) _mesh.Items.Add("(no parts)");
        _mesh.EndUpdate();
        if (parts.Count > 0) _mesh.SelectedIndex = 0;
        else LoadRe4SelectedMesh();
        Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
    }

    private List<Re4MeshPart> CurrentRe4Parts()
    {
        if (_re4Bin != null) return _re4Bin.Parts;
        if (_re4Pmd != null) return _re4Pmd.Parts;
        if (_re4GenericParts != null) return _re4GenericParts;
        return new List<Re4MeshPart>();
    }

    private Re4TplDocument? TryAutoLoadTpl(string binPath)
    {
        string dir = Path.GetDirectoryName(binPath) ?? ".";
        string baseName = Path.GetFileNameWithoutExtension(binPath);
        foreach (string cand in new[] { Path.Combine(dir, baseName + ".TPL"), Path.Combine(dir, baseName + ".tpl") })
        {
            if (File.Exists(cand))
            {
                try { return Re4TplModel.Load(cand); } catch { }
            }
        }
        // Any .tpl in the folder as fallback.
        try
        {
            string? any = Directory.GetFiles(dir, "*.tpl").FirstOrDefault();
            if (any != null) return Re4TplModel.Load(any);
        }
        catch { }
        return null;
    }

    private void TryAutoLoadPackTexturesForPmd(string pmdPath)
    {
        string dir = Path.GetDirectoryName(pmdPath) ?? ".";
        if (_re4Pmd == null) return;
        foreach (string name in _re4Pmd.Materials.Select(m => m.TextureName).Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            string full = Path.IsPathRooted(name) ? name : Path.Combine(dir, name);
            if (!File.Exists(full)) continue;
            try
            {
                byte[] bytes = File.ReadAllBytes(full);
                var bmp = Re4TextureCodec.DecodeToBitmap(bytes, out _);
                if (bmp != null) _re4PackTextures[Path.GetFileName(name).ToLowerInvariant()] = bmp;
            }
            catch { }
        }
    }

    private void PromptRe4Open(string kind)
    {
        using var dialog = new OpenFileDialog
        {
            Title = kind switch { "bin" => "Open RE4 BIN", "pmd" => "Open RE4 2007 PMD", "smd" => "Open scenario SMD / text SMD", "tpl" => "Load RE4 TPL", _ => "Open RE4 file" },
            Filter = kind switch
            {
                "bin" => "RE4 BIN (*.bin)|*.bin|All files (*.*)|*.*",
                "pmd" => "RE4 PMD (*.pmd)|*.pmd|All files (*.*)|*.*",
                "smd" => "Scenario SMD (*.smd)|*.smd|Text SMD / OBJ (*.smd;*.obj)|*.smd;*.obj|All files (*.*)|*.*",
                "tpl" => "RE4 TPL (*.tpl)|*.tpl|All files (*.*)|*.*",
                _ => "All files (*.*)|*.*"
            },
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (kind == "tpl")
            {
                _re4Tpl = Re4TplModel.Load(dialog.FileName);
                _details.Text = $"Game: Resident Evil 4\r\nType: TPL\r\n{_re4Tpl.Description}\r\nEntries: {_re4Tpl.Entries.Count:N0}";
                MessageBox.Show(this, $"Loaded TPL: {_re4Tpl.Entries.Count} entries.\r\nOpen the matching BIN to view textured mesh.", "RE4 TPL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenRe4(dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 open failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PromptRe4Pack()
    {
        using var dialog = new OpenFileDialog { Title = "Load RE4 PACK textures", Filter = "RE4 PACK (*.pack)|*.pack|All files (*.*)|*.*", Multiselect = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            foreach (string f in dialog.FileNames)
            {
                var pack = Re4PackDocument.Load(f);
                _re4Pack = pack;
                foreach (var ent in pack.Entries)
                {
                    var bmp = Re4TextureCodec.DecodeToBitmap(ent.ImageBytes, out _);
                    if (bmp != null) _re4PackTextures[ent.TextureKey] = bmp;
                }
            }
            MessageBox.Show(this, $"Loaded {_re4PackTextures.Count} PACK textures from {_re4Pack?.Description}.", "RE4 PACK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null) LoadRe4SelectedMesh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PACK load failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PromptRe4Smx()
    {
        using var dialog = new OpenFileDialog { Title = "Inspect RE4 SMX", Filter = "SMX (*.smx)|*.smx" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var entries = Re4SmxModel.Load(dialog.FileName);
            MessageBox.Show(this, $"SMX entries: {entries.Count}\nFirst: Model={entries[0].UseSmxId} Mode={entries[0].Mode}", "RE4 SMX", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"SMX failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowRe4Info(string text) => MessageBox.Show(this, text, "RE4", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void LoadRe4SelectedMesh()
    {
        if (_mesh.SelectedIndex < 0) return;
        try
        {
            var parts = CurrentRe4Parts();
            if (parts.Count == 0) return;
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, parts.Count - 1);
            // Show all parts, highlight selection in details (viewport shows full mesh).
            var (renderParts, texture) = BuildRe4RenderParts(parts);
            _renderParts = renderParts;
            _parts.Items.Clear();
            for (int i = 0; i < renderParts.Count; i++) _parts.Items.Add($"Part {i:D2} {(i == sel ? "(selected)" : "")}", true);
            _viewport.SetModel(renderParts, texture);
            string matInfo = "";
            if (_re4Bin != null)
            {
                matInfo = $"\r\nMaterials: {_re4Bin.Materials.Count}  TexCount: {_re4Bin.TexCount}  Flags: 0x{_re4Bin.BinFlags:X8}";
                if (_re4Bin.Materials.Count > sel)
                {
                    var mat = _re4Bin.Materials[sel];
                    matInfo += $"\r\nSelected material: diffuse_map={mat.DiffuseMap} alpha={mat.AlphaTextured}";
                }
            }
            int tris = parts.Sum(p => p.TriangleCount);
            string texInfo = ResolveRe4TextureDescription(parts);
            _details.Text = $"Game: Resident Evil 4\r\nType: {_re4KindLabel}\r\nParts: {parts.Count:N0}  Triangles: {tris:N0}  Bones: {(_re4Bin?.Bones.Count ?? 0):N0}{matInfo}\r\nTexture: {texInfo}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 mesh load failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string ResolveRe4TextureDescription(List<Re4MeshPart> parts)
    {
        if (_re4PackTextures.Count == 0) return "None (load PACK textures)";
        if (_re4Pmd != null)
        {
            var names = _re4Pmd.Materials.Select(m => m.TextureName).Distinct().ToList();
            return $"PMD TGA ({string.Join(", ", names)})";
        }
        if (_re4Bin != null)
        {
            var keys = parts.Select(p =>
            {
                int tplIndex = p.MaterialIndex;
                if (_re4Tpl != null && tplIndex < _re4Tpl.Entries.Count) return _re4Tpl.Entries[tplIndex].TextureKey;
                return $"material {p.MaterialIndex}";
            }).Distinct().ToList();
            return $"PACK atlas ({string.Join(", ", keys)})";
        }
        return $"PACK ({_re4PackTextures.Count} in memory)";
    }

    private (List<RenderPart> Parts, IViewerTexture? Texture) BuildRe4RenderParts(List<Re4MeshPart> parts)
    {
        // Build a side-by-side atlas: each material's texture at its own X offset.
        var materialBitmaps = BuildMaterialBitmaps(parts);
        int totalW = materialBitmaps.Sum(b => b.Width);
        int maxH = materialBitmaps.Count == 0 ? 1 : materialBitmaps.Max(b => b.Height);
        if (materialBitmaps.Count == 0 || totalW == 0)
        {
            return (BuildFlatRe4Parts(parts), null);
        }
        var atlas = new Bitmap(Math.Max(1, totalW), Math.Max(1, maxH), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var offsets = new int[materialBitmaps.Count];
        int cursorX = 0;
        for (int i = 0; i < materialBitmaps.Count; i++)
        {
            offsets[i] = cursorX;
            using var g = System.Drawing.Graphics.FromImage(atlas);
            g.DrawImage(materialBitmaps[i], cursorX, 0);
            cursorX += materialBitmaps[i].Width;
        }
        var tex = new Re4BitmapTexture(atlas, offsets, materialBitmaps.Select(b => b.Width).ToArray(), materialBitmaps.Select(b => b.Height).ToArray());
        var renderParts = new List<RenderPart>();
        for (int pi = 0; pi < parts.Count; pi++)
        {
            var part = parts[pi];
            int mat = Math.Clamp(part.MaterialIndex, 0, materialBitmaps.Count - 1);
            var localVerts = new System.Numerics.Vector3[part.VertexCount];
            for (int i = 0; i < part.VertexCount; i++)
                localVerts[i] = new System.Numerics.Vector3(part.Vertices[i * 3], part.Vertices[i * 3 + 1], part.Vertices[i * 3 + 2]);
            var normals = new System.Numerics.Vector3[part.VertexCount];
            for (int i = 0; i < part.VertexCount; i++)
                normals[i] = new System.Numerics.Vector3(part.UniqueNormals[i * 3], part.UniqueNormals[i * 3 + 1], part.UniqueNormals[i * 3 + 2]);
            var faces = new List<RenderFace>();
            for (int t = 0; t < part.Indices.Length; t += 3)
            {
                int a = (int)part.Indices[t], b = (int)part.Indices[t + 1], c = (int)part.Indices[t + 2];
                if ((uint)a >= (uint)part.VertexCount || (uint)b >= (uint)part.VertexCount || (uint)c >= (uint)part.VertexCount) continue;
                faces.Add(new RenderFace(new[] { a, b, c }, new[]
                {
                    new Vector2(offsets[mat] + part.UniqueUvs[a * 2] * materialBitmaps[mat].Width, part.UniqueUvs[a * 2 + 1] * maxH),
                    new Vector2(offsets[mat] + part.UniqueUvs[b * 2] * materialBitmaps[mat].Width, part.UniqueUvs[b * 2 + 1] * maxH),
                    new Vector2(offsets[mat] + part.UniqueUvs[c * 2] * materialBitmaps[mat].Width, part.UniqueUvs[c * 2 + 1] * maxH),
                }, 0, 0));
            }
            var rp = new RenderPart(localVerts, faces, normals);
            if (part.UniqueColors.Length >= 4 && part.UniqueColors.Any(v => v != 1f))
            {
                // Bake vertex colors into faces via VtColors; rasterizer already modulates.
                var colored = new List<RenderFace>();
                for (int t = 0; t < part.Indices.Length; t += 3)
                {
                    int a = (int)part.Indices[t], b = (int)part.Indices[t + 1], c = (int)part.Indices[t + 2];
                    if ((uint)a >= (uint)part.VertexCount || (uint)b >= (uint)part.VertexCount || (uint)c >= (uint)part.VertexCount) continue;
                    Color ca = Re4Color(part, a), cb = Re4Color(part, b), cc = Re4Color(part, c);
                    colored.Add(new RenderFace(new[] { a, b, c }, new[]
                    {
                        new Vector2(offsets[mat] + part.UniqueUvs[a * 2] * materialBitmaps[mat].Width, part.UniqueUvs[a * 2 + 1] * maxH),
                        new Vector2(offsets[mat] + part.UniqueUvs[b * 2] * materialBitmaps[mat].Width, part.UniqueUvs[b * 2 + 1] * maxH),
                        new Vector2(offsets[mat] + part.UniqueUvs[c * 2] * materialBitmaps[mat].Width, part.UniqueUvs[c * 2 + 1] * maxH),
                    }, 0, 0, new[] { ca, cb, cc }));
                }
                rp = new RenderPart(localVerts, colored, normals);
            }
            rp.ApplyTransform(System.Numerics.Matrix4x4.Identity);
            renderParts.Add(rp);
        }
        return (renderParts, tex);
    }

    private static Color Re4Color(Re4MeshPart part, int vi)
    {
        if (vi * 4 + 3 >= part.UniqueColors.Length) return Color.White;
        return Color.FromArgb(255,
            (int)Math.Clamp(part.UniqueColors[vi * 4] * 255, 0, 255),
            (int)Math.Clamp(part.UniqueColors[vi * 4 + 1] * 255, 0, 255),
            (int)Math.Clamp(part.UniqueColors[vi * 4 + 2] * 255, 0, 255));
    }

    private List<RenderPart> BuildFlatRe4Parts(List<Re4MeshPart> parts)
    {
        var renderParts = new List<RenderPart>();
        foreach (var part in parts)
        {
            var localVerts = new System.Numerics.Vector3[part.VertexCount];
            for (int i = 0; i < part.VertexCount; i++)
                localVerts[i] = new System.Numerics.Vector3(part.Vertices[i * 3], part.Vertices[i * 3 + 1], part.Vertices[i * 3 + 2]);
            var normals = new System.Numerics.Vector3[part.VertexCount];
            for (int i = 0; i < part.VertexCount; i++)
                normals[i] = new System.Numerics.Vector3(part.UniqueNormals[i * 3], part.UniqueNormals[i * 3 + 1], part.UniqueNormals[i * 3 + 2]);
            var faces = new List<RenderFace>();
            for (int t = 0; t < part.Indices.Length; t += 3)
            {
                int a = (int)part.Indices[t], b = (int)part.Indices[t + 1], c = (int)part.Indices[t + 2];
                if ((uint)a >= (uint)part.VertexCount || (uint)b >= (uint)part.VertexCount || (uint)c >= (uint)part.VertexCount) continue;
                faces.Add(new RenderFace(new[] { a, b, c }, new[] { Vector2.Zero, Vector2.Zero, Vector2.Zero }, 0, -1));
            }
            var rp = new RenderPart(localVerts, faces, normals);
            rp.ApplyTransform(System.Numerics.Matrix4x4.Identity);
            renderParts.Add(rp);
        }
        return renderParts;
    }

    private List<Bitmap> BuildMaterialBitmaps(List<Re4MeshPart> parts)
    {
        var list = new List<Bitmap>();
        if (_re4Pmd != null)
        {
            foreach (var part in parts)
            {
                int idx = part.MaterialIndex;
                string? name = idx >= 0 && idx < _re4Pmd.Materials.Count ? Path.GetFileName(_re4Pmd.Materials[idx].TextureName).ToLowerInvariant() : null;
                if (name != null && _re4PackTextures.TryGetValue(name, out var bmp)) list.Add(new Bitmap(bmp));
                else list.Add(new Bitmap(1, 1));
            }
            return list;
        }
        foreach (var part in parts)
        {
            string? key = null;
            if (_re4Tpl != null && part.MaterialIndex < _re4Tpl.Entries.Count) key = _re4Tpl.Entries[part.MaterialIndex].TextureKey;
            if (key != null && _re4PackTextures.TryGetValue(key, out var bmp)) list.Add(new Bitmap(bmp));
            else if (_re4PackTextures.Count > 0 && key == null) list.Add(new Bitmap(_re4PackTextures.Values.First()));
            else list.Add(new Bitmap(1, 1));
        }
        return list;
    }

    private void ExportRe4Mesh(string format)
    {
        try
        {
            if (_re4Scenario != null && _re4Scenario.Bins.Count > 0)
            {
                using var dlg = new SaveFileDialog { Title = "Export scenario as placed OBJ", Filter = "Wavefront OBJ (*.obj)|*.obj", FileName = Path.GetFileNameWithoutExtension(_path ?? "scenario") + "_placed.obj" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Scenario.ExportPlacedObj(dlg.FileName);
                return;
            }
            if (_re4Bin != null)
            {
                using var dlg = new SaveFileDialog { Title = $"Export RE4 mesh ({format.ToUpperInvariant()})", Filter = format == "obj" ? "Wavefront OBJ (*.obj)|*.obj" : "StudioMDL Data (*.smd)|*.smd", FileName = Path.GetFileNameWithoutExtension(_path ?? "re4") + "." + format };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (format == "obj") { Re4MeshIo.ExportObj(_re4Bin, dlg.FileName); Re4MeshIo.ExportMtl(_re4Bin, dlg.FileName); }
                else Re4MeshIo.ExportSmd(_re4Bin, dlg.FileName);
                return;
            }
            if (_re4Pmd != null)
            {
                using var dlg = new SaveFileDialog { Title = "Export PMD mesh (OBJ)", Filter = "Wavefront OBJ (*.obj)|*.obj", FileName = Path.GetFileNameWithoutExtension(_path ?? "pmd") + ".obj" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Pmd.ExportObj(dlg.FileName);
                return;
            }
            MessageBox.Show(this, "Open an RE4 BIN, 2007 PMD, or scenario SMD first.", "RE4", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 mesh export failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ImportRe4Mesh()
    {
        using var dialog = new OpenFileDialog { Title = "Import OBJ / SMD mesh", Filter = "Wavefront OBJ (*.obj)|*.obj|StudioMDL Data (*.smd)|*.smd|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            var imported = ext == ".smd" ? Re4MeshIo.ImportSmd(dialog.FileName) : Re4MeshIo.ImportObj(dialog.FileName);
            if (_re4Bin != null && _re4Bin.CanSaveNative)
            {
                // Native in-place patch (same counts only). This is the "textures only
                // native" path: geometry round-trips losslessly; new geometry with
                // different counts becomes a generic view instead.
                try
                {
                    _re4Bin.ReplaceGeometry(imported.ToArray());
                    _re4KindLabel = _re4Bin.Description + " (patched from OBJ/SMD)";
                    LoadRe4SelectedMesh();
                    MessageBox.Show(this, "Native BIN geometry patched in place. Use File > Save model as... to write the BIN.", "RE4 import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                catch (InvalidDataException ex)
                {
                    MessageBox.Show(this, $"{ex.Message}\n\nShowing as a generic mesh view instead (native BIN left unchanged).\n\nTip: export the current BIN to OBJ, edit in Blender, and re-import without changing vertex/triangle counts for a native patch.", "RE4 import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            if (_re4Bin != null && !_re4Bin.CanSaveNative)
                MessageBox.Show(this, "PS2 VIF BIN is read-only; showing imported mesh as a generic view.", "RE4 import", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _re4Bin = null; _re4Pmd = null;
            _re4GenericParts = imported;
            _re4KindLabel = $"Imported {Path.GetFileName(dialog.FileName)}";
            _mesh.BeginUpdate(); _mesh.Items.Clear();
            foreach (var p in imported) _mesh.Items.Add(p.Name);
            _mesh.EndUpdate();
            if (imported.Count > 0) _mesh.SelectedIndex = 0;
            else LoadRe4SelectedMesh();
            Text = $"Tool Hazard Model Viewer - {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 mesh import failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportRe4Texture()
    {
        try
        {
            if (_re4PackTextures.Count == 0)
            {
                MessageBox.Show(this, "No PACK textures loaded. Use RE4 > Load RE4 PACK textures first.", "RE4", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, Math.Max(0, CurrentRe4Parts().Count - 1));
            var parts = CurrentRe4Parts();
            var bitmaps = BuildMaterialBitmaps(parts);
            Bitmap? bmp = sel < bitmaps.Count ? bitmaps[sel] : _re4PackTextures.Values.First();
            using var dlg = new SaveFileDialog { Title = "Export RE4 texture", Filter = "PNG image (*.png)|*.png|Bitmap image (*.bmp)|*.bmp", FileName = $"re4_material_{sel}.png" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            bmp.Save(dlg.FileName, Path.GetExtension(dlg.FileName).Equals(".bmp", StringComparison.OrdinalIgnoreCase) ? System.Drawing.Imaging.ImageFormat.Bmp : System.Drawing.Imaging.ImageFormat.Png);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 texture export failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReplaceRe4PackTexture()
    {
        using var dialog = new OpenFileDialog { Title = "Replace PACK texture from PNG/BMP", Filter = "Images (*.png;*.bmp)|*.png;*.bmp|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (_re4Pack == null)
            {
                MessageBox.Show(this, "No PACK loaded. Load a PACK first; standalone PNG textures cannot be played back as native PACK entries.", "RE4", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var bmp = new Bitmap(dialog.FileName);
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, Math.Max(0, CurrentRe4Parts().Count - 1));
            var parts = CurrentRe4Parts();
            Re4PackEntry? target = null;
            if (_re4Bin != null && _re4Tpl != null && sel < parts.Count)
            {
                int tplIndex = parts[sel].MaterialIndex;
                if (tplIndex < _re4Tpl.Entries.Count)
                {
                    string key = _re4Tpl.Entries[tplIndex].TextureKey;
                    target = _re4Pack.Entries.FirstOrDefault(e => e.TextureKey.Equals(key, StringComparison.OrdinalIgnoreCase));
                }
            }
            target ??= _re4Pack.Entries.FirstOrDefault();
            if (target == null) throw new InvalidOperationException("PACK contains no entries.");
            byte[] encoded = target.Format == "TGA" ? Re4TextureCodec.EncodeTgaUncompressed(bmp) : Re4TextureCodec.EncodeDdsUncompressed(bmp);
            if (target.Format == "GNF")
                throw new NotSupportedException("GNF textures are raw passthrough (Scarlet decode not vendored). Replace the GNF bytes in a hex editor or use the upstream RE4_PS4NS viewer.");
            target.ImageBytes = encoded;
            target.Format = Re4PackDocument.DetectFormat(encoded);
            _re4PackTextures[target.TextureKey] = new Bitmap(bmp);
            if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null) LoadRe4SelectedMesh();
            MessageBox.Show(this, $"Replaced {target.TextureKey} (now {encoded.Length} bytes, {target.Format}). Use Save RE4 as... to write the PACK.", "RE4 texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 texture replacement failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveRe4As()
    {
        try
        {
            if (_re4Bin != null)
            {
                using var dlg = new SaveFileDialog { FileName = Path.GetFileName(_path ?? "model.bin"), Filter = "RE4 BIN (*.bin)|*.bin|All files (*.*)|*.*" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Bin.Save(dlg.FileName);
                if (_re4Tpl != null) Re4TplModel.Save(_re4Tpl, Path.ChangeExtension(dlg.FileName, ".tpl"));
                return;
            }
            if (_re4Pmd != null)
            {
                using var dlg = new SaveFileDialog { FileName = Path.GetFileName(_path ?? "model.pmd"), Filter = "RE4 PMD (*.pmd)|*.pmd" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Pmd.Save(dlg.FileName);
                return;
            }
            if (_re4Pack != null)
            {
                using var dlg = new SaveFileDialog { FileName = Path.GetFileName(_re4Pack.SourcePath), Filter = "RE4 PACK (*.pack)|*.pack" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Pack.Save(dlg.FileName);
                return;
            }
            if (_re4Scenario != null)
            {
                using var dlg = new SaveFileDialog { FileName = Path.GetFileName(_path ?? "scenario.smd"), Filter = "Scenario SMD (*.smd)|*.smd" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _re4Scenario.Save(dlg.FileName);
                return;
            }
            MessageBox.Show(this, "No RE4 asset open.", "RE4", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"RE4 save failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---- White Day PET integration ----
    // PET files use the Ntreev PangYa .mpet/.pet block format (TEXT/BONE/MESH/...)
    // decoded by WhiteDayPetModel in Tool_Hazard.White_Day. Textures are separate
    // .jpg/.bmp files referenced by name, loaded from the PET file's folder.

    private void OpenPet(string path)
    {
        try
        {
            ClearPetState();
            _viewport.ForwardYaw = 0f;
            _model = null; _survivor = null; _survivorHmd = null;
            _re4Bin = null; _re4Pmd = null; _re4GenericParts = null; _re4Scenario = null;
            _texture = null; _texturePath = null;
            _re4PackTextures.Clear();
            _path = path;
            SetPlaying(false);
            _animations.Clear(); _animation.Items.Clear();
            _animation.Enabled = _playPause.Enabled = _timeline.Enabled = false;
            UpdateTimeline(0, 0);

            _petModel = WhiteDayPetModel.Load(path);
            _petKindLabel = $"White Day PET - {Path.GetFileName(path)}";
            LoadPetTextures(path);

            _mesh.BeginUpdate();
            _mesh.Items.Clear();
            for (int i = 0; i < _petModel.Meshes.Count; i++) _mesh.Items.Add(_petModel.Meshes[i].Name);
            if (_petModel.Meshes.Count == 0) _mesh.Items.Add("(no meshes)");
            _mesh.EndUpdate();
            if (_petModel.Meshes.Count > 0)
            {
                _mesh.SelectedIndex = 0;
                LoadPetSelectedMesh();
            }
            else
            {
                LoadPetSelectedMesh();
            }
            Text = $"Tool Hazard Model Viewer - {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET open failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearPetState()
    {
        _petModel = null;
        _petKindLabel = null;
        _petTextures.Clear();
        _petTexturePaths.Clear();
        _petPartMeshes.Clear();
        _petPartBones.Clear();
    }

    // White Day's engine resolves texture names globally across the data
    // tree (a PET references bare filenames only). Building a name->path
    // index of the data folder once per install is cheap and gets every
    // texture the model asks for, wherever it was shipped.
    private static Dictionary<string, string>? _petDataTextureIndex;
    private static string? _petDataTextureIndexRoot;

    private static Dictionary<string, string>? GetPetDataTextureIndex(string petPath)
    {
        try
        {
            DirectoryInfo? root = null;
            for (var dir = new DirectoryInfo(Path.GetDirectoryName(petPath) ?? "."); dir != null; dir = dir.Parent)
                if (string.Equals(dir.Name, "data", StringComparison.OrdinalIgnoreCase)) { root = dir; break; }
            if (root == null) return null;
            if (_petDataTextureIndex != null && string.Equals(_petDataTextureIndexRoot, root.FullName, StringComparison.OrdinalIgnoreCase))
                return _petDataTextureIndex;
            var index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var exts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".bmp", ".png", ".tga" };
            foreach (string file in Directory.EnumerateFiles(root.FullName, "*.*", SearchOption.AllDirectories))
            {
                if (!exts.Contains(Path.GetExtension(file))) continue;
                string key = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
                if (!index.ContainsKey(key)) index[key] = file;
                if (index.Count > 100_000) break;
            }
            _petDataTextureIndex = index;
            _petDataTextureIndexRoot = root.FullName;
            return index;
        }
        catch { return null; }
    }

    private void LoadPetTextures(string petPath)
    {
        if (_petModel == null) return;
        string dir = Path.GetDirectoryName(petPath) ?? ".";
        var index = GetPetDataTextureIndex(petPath);
        foreach (string name in _petModel.Textures)
        {
            if (string.IsNullOrWhiteSpace(name)) continue;
            string full = Path.IsPathRooted(name) ? name : Path.Combine(dir, name);
            if (!File.Exists(full))
            {
                string? found = Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault(f => string.Equals(Path.GetFileName(f), name, StringComparison.OrdinalIgnoreCase));
                if (found == null && index != null &&
                    index.TryGetValue(Path.GetFileNameWithoutExtension(name).ToLowerInvariant(), out string? indexed))
                    found = indexed;
                if (found == null) continue;
                full = found;
            }
            try
            {
                using var bmp = new Bitmap(full);
                string key = PetTextureKey(name);
                _petTextures[key] = new Bitmap(bmp);
                _petTexturePaths[key] = full;
            }
            catch { /* skip unreadable textures */ }
        }
    }

    private List<RenderPart> BuildPetRenderParts(List<WhiteDayPetMesh> meshes)
    {
        var renderParts = new List<RenderPart>();
        foreach (var mesh in meshes)
        {
            if (mesh.Vertices.Count == 0 || mesh.Polygons.Count == 0) continue;

            // PET vertices are stored in each bone's LOCAL frame. Skin them into
            // the world bind pose by parent-chained bone matrices (all weights),
            // then negate Y because this viewport maps model +Y to screen +Y
            // (the figure would otherwise render upside-down).
            var worldBones = _petModel!.ComputeWorldBoneMatrices();
            var localVerts = new Vector3[mesh.Vertices.Count];
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                var skinned = _petModel.SkinVertex(new Vector3(v.Position.X, v.Position.Y, v.Position.Z), v.BoneWeights, worldBones);
                localVerts[i] = new Vector3(skinned.X, -skinned.Y, skinned.Z);
            }

            // Skin the polygon corner normals the same way and accumulate per-vertex
            // (proper smooth vertex normals instead of a placeholder).
            var normalAccum = new Vector3[mesh.Vertices.Count];
            foreach (var poly in mesh.Polygons)
            {
                if (poly.Indices.Length != 3) continue;
                for (int c = 0; c < 3; c++)
                {
                    uint vi = poly.Indices[c].Index;
                    if (vi >= (uint)mesh.Vertices.Count) continue;
                    var v = mesh.Vertices[(int)vi];
                    normalAccum[vi] += _petModel.SkinDirection(Vector3.Normalize(poly.Indices[c].Normal), v.BoneWeights, worldBones);
                }
            }
            var localNormals = new Vector3[mesh.Vertices.Count];
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                Vector3 n = normalAccum[i];
                if (n.LengthSquared() < 1e-8f) n = Vector3.UnitY; else n = Vector3.Normalize(n);
                localNormals[i] = new Vector3(n.X, -n.Y, n.Z);
            }

            // One MESH block per PET holds a single skinned mesh, so the model's
            // "parts" are its dominant-bone groups: every bone that actually paints
            // polygons becomes one entry in the part list (visibility, highlight and
            // per-part scaling all work per bone group).
            var dominant = new int[mesh.Vertices.Count];
            for (int i = 0; i < mesh.Vertices.Count; i++) dominant[i] = DominantBone(mesh.Vertices[i]);
            var facesByBone = new SortedDictionary<int, List<RenderFace>>();
            var faceTexCache = new Dictionary<int, IViewerTexture?>();
            IViewerTexture? TexForPoly(int polyIndex)
            {
                byte texIndex = polyIndex < mesh.TexMap.Length ? mesh.TexMap[polyIndex] : (byte)0;
                if (!faceTexCache.TryGetValue(texIndex, out var t))
                {
                    t = ResolvePetTextureIndex(texIndex);
                    faceTexCache[texIndex] = t;
                }
                return t;
            }
            int polyIdx = 0;
            foreach (var poly in mesh.Polygons)
            {
                if (poly.Indices.Length < 3) continue;
                int firstCorner = (int)poly.Indices[0].Index;
                int bone = (uint)firstCorner < (uint)dominant.Length ? dominant[firstCorner] : -1;
                if (!facesByBone.TryGetValue(bone, out var faces))
                {
                    faces = new List<RenderFace>();
                    facesByBone[bone] = faces;
                }
                var faceIndices = new int[3];
                var faceUvs = new Vector2[3];
                for (int c = 0; c < 3; c++)
                {
                    faceIndices[c] = (int)poly.Indices[c].Index;
                    // PET UVs are top-left origin (D3D convention) — no flip.
                    faceUvs[c] = new Vector2(poly.Indices[c].Uv.X, poly.Indices[c].Uv.Y);
                }
                var faceTex = TexForPoly(polyIdx);
                if (faceTex != null)
                {
                    // PET UVs are normalized 0..1, but the rasterizer works in
                    // texel pixels (the RE4/PSX atlas convention), so scale to
                    // this texture's dimensions.
                    for (int c = 0; c < 3; c++)
                        faceUvs[c] = new Vector2(faceUvs[c].X * faceTex.Width, faceUvs[c].Y * faceTex.Height);
                }
                faces.Add(new RenderFace(faceIndices, faceUvs, 0, 0) { Texture = faceTex });
                polyIdx++;
                // If quad, add second triangle.
                if (poly.Indices.Length == 4)
                {
                    var quadUvs = new[] { faceUvs[2], faceUvs[1], faceUvs[3] };
                    faces.Add(new RenderFace(
                        new[] { (int)poly.Indices[2].Index, (int)poly.Indices[1].Index, (int)poly.Indices[3].Index },
                        quadUvs, 0, 0) { Texture = faceTex });
                }
            }

            foreach (var (bone, boneFaces) in facesByBone)
            {
                // Each group gets its own vertex copy so a scale preview moves only
                // the part being scaled.
                var rp = new RenderPart((Vector3[])localVerts.Clone(), boneFaces, (Vector3[])localNormals.Clone())
                {
                    Group = bone
                };
                rp.ApplyTransform(Matrix4x4.Identity);
                renderParts.Add(rp);
            }
        }
        return renderParts;
    }

    private static int DominantBone(WhiteDayPetVertex vertex)
    {
        int bone = -1;
        byte best = 0;
        foreach (var (weight, boneId) in vertex.BoneWeights)
        {
            if (weight <= best) continue;
            best = weight;
            bone = boneId;
        }
        return bone;
    }

    // A PET keeps one MESH block per object, so every mesh of the model is listed
    // as a part and shown together instead of only the mesh picked in the dropdown;
    // the dropdown then just focuses (highlights) the mesh it names.
    private void LoadPetSelectedMesh()
    {
        if (_petModel == null) return;
        var meshes = _petModel.Meshes;
        _petPartMeshes.Clear();
        _petPartBones.Clear();
        if (meshes.Count == 0) return;
        int sel = Math.Clamp(_mesh.SelectedIndex, 0, meshes.Count - 1);
        var parts = new List<RenderPart>();
        for (int i = 0; i < meshes.Count; i++)
        {
            foreach (var part in BuildPetRenderParts(new List<WhiteDayPetMesh> { meshes[i] }))
            {
                parts.Add(part);
                _petPartMeshes.Add(i);
                _petPartBones.Add(part.Group);
            }
        }
        _renderParts = parts;
        _parts.Items.Clear();
        for (int i = 0; i < parts.Count; i++)
            _parts.Items.Add($"{GetPetBoneName(_petPartBones[i])} ({parts[i].Faces.Count:N0} tris)", true);
        var tex = ResolvePetTexture(meshes[sel]);
        _viewport.SetModel(parts, tex);
        int focus = _petPartMeshes.IndexOf(sel);
        if (focus >= 0) _parts.SelectedIndex = focus;
        int tris = parts.Sum(p => p.Faces.Count);
        int verts = parts.Sum(p => p.LocalVertices.Length);
        var meshTextures = GetPetMeshTextures(meshes[sel]);
        string texDesc = meshTextures.Count == 0
            ? "None"
            : string.Join(", ", meshTextures.Take(4).Select(DescribeTexture))
                + (meshTextures.Count > 4 ? $", +{meshTextures.Count - 4} more" : "");
        if (_petModel != null)
        {
            // Skeleton overlay: bind-pose joints (PET parts are Y-negated).
            var worldBones = _petModel.ComputeWorldBoneMatrices();
            var joints = worldBones.Select(t => new Vector3(t.M41, -t.M42, t.M43)).ToList();
            var parents = _petModel.Bones.Select(b => b.Parent == 255 ? -1 : (int)b.Parent).ToList();
            _viewport.SetSkeleton(joints, parents);
        }
        _details.Text = $"Game: White Day (2001)\r\nType: PET model\r\n{_petKindLabel}\r\nMeshes: {meshes.Count:N0}  Vertices: {verts:N0}  Triangles: {tris:N0}  Bones: {_petModel.Bones.Count:N0}\r\nTextures: {meshTextures.Count:N0} ({texDesc})";
    }

    private string GetPetBoneName(int bone)
    {
        if (bone < 0) return "Unweighted";
        if (_petModel == null || bone >= _petModel.Bones.Count) return $"Bone {bone}";
        string name = _petModel.Bones[bone].Name;
        return string.IsNullOrWhiteSpace(name) ? $"Bone {bone}" : $"Bone {bone} {name}";
    }

    private IViewerTexture? ResolvePetTexture(WhiteDayPetMesh mesh)
    {
        byte texIndex = mesh.TexMap.Length > 0 ? mesh.TexMap[0] : (byte)0;
        return ResolvePetTextureIndex(texIndex);
    }

    private IViewerTexture? ResolvePetTextureIndex(int texIndex)
    {
        if (_petModel == null || _petTextures.Count == 0) return null;
        if (texIndex < 0 || texIndex >= _petModel.Textures.Count) return null;
        string key = _petModel.Textures[texIndex];
        if (_petTextures.TryGetValue(PetTextureKey(key), out var bmp))
            return new PetBitmapTexture(bmp) { Description = key };
        return null;
    }

    // Textures are stored by bare filename; keep the lookup key the same everywhere
    // so TEXT entries that carry a folder prefix still resolve.
    private static string PetTextureKey(string name) => Path.GetFileName(name).ToLowerInvariant();

    private sealed class TextureListEntry
    {
        public int Index;
        public string Name = "";
        public int Used;
        public int Total;
        public Bitmap? Bitmap;
        public string DisplayName => string.IsNullOrWhiteSpace(Name) ? "(unnamed)" : Path.GetFileName(Name);
    }

    private static string DescribeTexture(TextureListEntry entry)
    {
        Bitmap? bitmap = entry.Bitmap;
        return $"[{entry.Index}] {entry.DisplayName}" + (bitmap == null ? " (missing)" : $" {bitmap.Width}x{bitmap.Height}");
    }

    // Every texture the selected mesh's texture map references, with usage counts
    // and a preview. PET models routinely use several images per mesh, so one
    // texture per model was never enough to see (or replace) what is on screen.
    private List<TextureListEntry> GetPetMeshTextures(WhiteDayPetMesh mesh)
    {
        var entries = new List<TextureListEntry>();
        if (_petModel == null) return entries;
        var usage = new SortedDictionary<int, int>();
        foreach (byte index in mesh.TexMap)
        {
            usage.TryGetValue(index, out int count);
            usage[index] = count + 1;
        }
        // List every texture in the model, not just the ones this mesh paints with,
        // so the list also exposes textures of parts the mesh does not reference.
        int textureCount = _petModel.Textures.Count;
        if (usage.Count > 0) textureCount = Math.Max(textureCount, usage.Keys.Max() + 1);
        for (int index = 0; index < textureCount; index++)
        {
            string name = index < _petModel.Textures.Count ? _petModel.Textures[index] : $"texture {index}";
            usage.TryGetValue(index, out int polygons);
            _petTextures.TryGetValue(PetTextureKey(name), out Bitmap? bitmap);
            entries.Add(new TextureListEntry
            {
                Index = index,
                Name = name,
                Used = polygons,
                Total = mesh.TexMap.Length,
                Bitmap = bitmap
            });
        }
        return entries;
    }

    private void ViewPetTexture()
    {
        if (_petModel == null) return;
        try
        {
            if (_petModel.Meshes.Count == 0)
            {
                MessageBox.Show(this, "This PET contains no meshes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, _petModel.Meshes.Count - 1);
            var entries = GetPetMeshTextures(_petModel.Meshes[sel]);
            if (entries.Count == 0)
            {
                MessageBox.Show(this, _petModel.Textures.Count == 0
                    ? "This PET references no textures (its TEXT block is empty)."
                    : "No texture is bound to the selected mesh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // The browser carries the per-texture export/replace actions, so the
            // texture list is where multi-texture PET models are managed.
            using var browser = new TextureListBrowserForm(entries, false,
                $"PET texture{(entries.Count == 1 ? "" : $"s ({entries.Count})")} - {Path.GetFileName(_path ?? "model")}",
                "polygons", null,
                entry => ExportPetTextureEntry(entry, entries.Count == 1),
                ReplacePetTextureEntry);
            browser.ShowDialog(this);
            if (entries.All(e => e.Bitmap == null))
                MessageBox.Show(this, $"None of the {entries.Count} image file(s) this mesh uses were found. White Day resolves texture names across its data folder; copy the images beside the PET or open a model from the installed game folder.",
                    "PET texture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Texture view failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportPetTexture()
    {
        if (_petModel == null) return;
        try
        {
            if (_petModel.Meshes.Count == 0)
            {
                MessageBox.Show(this, "This PET contains no meshes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, _petModel.Meshes.Count - 1);
            var entries = GetPetMeshTextures(_petModel.Meshes[sel]);
            if (entries.Count == 0)
            {
                MessageBox.Show(this, "No texture is bound to the selected mesh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TextureListEntry? entry = entries.Count == 1 ? entries[0] : ChoosePetTexture(entries, "Select the PET texture to export");
            if (entry != null) ExportPetTextureEntry(entry, entries.Count == 1);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET texture export failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportPetTextureEntry(TextureListEntry entry, bool singleTexture)
    {
        if (entry.Bitmap == null)
        {
            MessageBox.Show(this, $"The image file '{entry.DisplayName}' was not found next to the PET.", "PET texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string fileName = singleTexture
            ? Path.GetFileNameWithoutExtension(_path ?? "pet") + "_texture.png"
            : Path.GetFileNameWithoutExtension(entry.DisplayName) + ".png";
        using var dialog = new SaveFileDialog { Title = $"Export PET texture [{entry.Index}] {entry.DisplayName}", Filter = "PNG image (*.png)|*.png|Bitmap image (*.bmp)|*.bmp", FileName = fileName };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        using var copy = new Bitmap(entry.Bitmap);
        copy.Save(dialog.FileName, Path.GetExtension(dialog.FileName).Equals(".bmp", StringComparison.OrdinalIgnoreCase)
            ? System.Drawing.Imaging.ImageFormat.Bmp : System.Drawing.Imaging.ImageFormat.Png);
    }

    private void ReplacePetTextureEntry(TextureListEntry entry)
    {
        using var dialog = new OpenFileDialog
        {
            Title = $"Replace PET texture [{entry.Index}] {entry.DisplayName}",
            Filter = "Images (*.png;*.bmp;*.jpg;*.jpeg)|*.png;*.bmp;*.jpg;*.jpeg|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var bitmap = new Bitmap(dialog.FileName);
            ApplyPetTexture(entry, bitmap);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET texture replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReplacePetTexture(Bitmap bitmap)
    {
        if (_petModel == null) return;
        try
        {
            if (_petModel.Meshes.Count == 0)
            {
                MessageBox.Show(this, "This PET contains no meshes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int sel = Math.Clamp(_mesh.SelectedIndex, 0, _petModel.Meshes.Count - 1);
            var entries = GetPetMeshTextures(_petModel.Meshes[sel]);
            if (entries.Count == 0)
            {
                MessageBox.Show(this, "No texture is bound to the selected mesh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TextureListEntry? entry = entries.Count == 1 ? entries[0] : ChoosePetTexture(entries, "Select the PET texture to replace");
            if (entry == null) return;
            ApplyPetTexture(entry, bitmap);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET texture replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyPetTexture(TextureListEntry entry, Bitmap bitmap)
    {
        if (_petModel == null) return;
        try
        {
            string key = PetTextureKey(entry.Name);
            _petTextures[key] = new Bitmap(bitmap);
            entry.Bitmap = _petTextures[key];
            LoadPetSelectedMesh();
            if (!_petTexturePaths.TryGetValue(key, out string? targetPath) || !File.Exists(targetPath))
            {
                MessageBox.Show(this, $"Replaced texture [{entry.Index}] '{entry.DisplayName}' in memory. Its image file was not found, so nothing was written to disk.",
                    "PET texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, $"Replaced texture [{entry.Index}] '{entry.DisplayName}' in memory.\r\n\r\nWhite Day reads PET textures as separate image files. Overwrite '{targetPath}' with the new image? A one-time .bak backup of the original is kept.",
                    "PET texture", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            string extension = Path.GetExtension(targetPath).ToLowerInvariant();
            if (!File.Exists(targetPath + ".bak")) File.Copy(targetPath, targetPath + ".bak");
            using var image = new Bitmap(bitmap);
            image.Save(targetPath, extension switch
            {
                ".bmp" => System.Drawing.Imaging.ImageFormat.Bmp,
                ".jpg" or ".jpeg" => System.Drawing.Imaging.ImageFormat.Jpeg,
                _ => System.Drawing.Imaging.ImageFormat.Png
            });
            MessageBox.Show(this, $"Wrote {image.Width}x{image.Height} to {targetPath}.", "PET texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET texture replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private TextureListEntry? ChoosePetTexture(IReadOnlyList<TextureListEntry> entries, string caption)
    {
        using var browser = new TextureListBrowserForm(entries, true, caption);
        if (browser.ShowDialog(this) != DialogResult.OK) return null;
        int index = browser.SelectedTextureIndex ?? -1;
        return entries.FirstOrDefault(e => e.Index == index);
    }

    // One entry per material used by the current RE4 mesh. BIN models name their
    // materials through the TPL (pack texture key); 2007 PMD models carry the TGA
    // filename. Generic imported meshes have neither, so the entry shows the
    // material index only.
    private List<TextureListEntry> GetRe4MaterialTextures(List<Re4MeshPart> parts)
    {
        var entries = new List<TextureListEntry>();
        var triangles = new Dictionary<int, int>();
        var order = new List<int>();
        foreach (var part in parts)
        {
            int material = part.MaterialIndex;
            if (!triangles.ContainsKey(material))
            {
                triangles[material] = 0;
                order.Add(material);
            }
            triangles[material] += part.TriangleCount;
        }
        int totalTriangles = triangles.Values.Sum();
        foreach (int material in order)
        {
            string? name = null;
            Bitmap? bitmap = null;
            if (_re4Pmd != null && material >= 0 && material < _re4Pmd.Materials.Count)
            {
                name = Path.GetFileName(_re4Pmd.Materials[material].TextureName);
                if (!string.IsNullOrWhiteSpace(name))
                    _re4PackTextures.TryGetValue(name.ToLowerInvariant(), out bitmap);
            }
            else if (_re4Tpl != null && material >= 0 && material < _re4Tpl.Entries.Count)
            {
                name = _re4Tpl.Entries[material].TextureKey;
                if (!string.IsNullOrWhiteSpace(name))
                    _re4PackTextures.TryGetValue(name, out bitmap);
            }
            if (name == null && _re4PackTextures.Count > 0)
            {
                // Unnamed materials render with the first PACK texture (BuildMaterialBitmaps
                // fallback), so list that image under its real key instead of "missing".
                var first = _re4PackTextures.First();
                name = first.Key;
                bitmap = first.Value;
            }
            entries.Add(new TextureListEntry
            {
                Index = material,
                Name = name ?? $"material {material}",
                Used = triangles[material],
                Total = totalTriangles,
                Bitmap = bitmap
            });
        }
        return entries;
    }

    private void ViewRe4Texture()
    {
        try
        {
            var parts = CurrentRe4Parts();
            var entries = GetRe4MaterialTextures(parts);
            if (entries.Count == 0 || entries.All(e => e.Bitmap == null))
            {
                MessageBox.Show(this, "No PACK textures are bound to this mesh. Load matching PACK textures first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // The viewport allocates one texture slot per part and draws them side by
            // side (see BuildRe4RenderParts), so report that layout alongside the list.
            var bitmaps = BuildMaterialBitmaps(parts);
            int totalW, maxH;
            try
            {
                totalW = bitmaps.Sum(b => b.Width);
                maxH = bitmaps.Count == 0 ? 0 : bitmaps.Max(b => b.Height);
            }
            finally
            {
                foreach (var b in bitmaps) b.Dispose();
            }
            string summary = $"Viewport atlas: {parts.Count} part slot(s) side by side, {totalW}x{maxH} px. "
                + $"{entries.Count} material(s), {_re4PackTextures.Count} PACK texture(s) in memory.";
            using var browser = new TextureListBrowserForm(entries, false,
                $"RE4 textures - {Path.GetFileName(_path ?? "model")}", "triangles", summary);
            browser.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Texture view failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowTexturePreview(string title, Bitmap bitmap, string info)
    {
        var preview = new Form
        {
            Text = title,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(Math.Clamp(bitmap.Width * 2, 480, 1100), Math.Clamp(bitmap.Height * 2, 420, 800))
        };
        var picture = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(32, 32, 32),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = new Bitmap(bitmap)
        };
        var infoLabel = new Label { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(6), Text = info };
        preview.FormClosed += (_, _) => picture.Image?.Dispose();
        preview.Controls.Add(picture);
        preview.Controls.Add(infoLabel);
        preview.Show(this);
    }

    // Classic TIM models share one texture page layout, but a model usually uses
    // several CLUTs (and sometimes several 128px pages) inside that single image.
    // Describe the exported atlas so the numbers in the preview make sense.
    private string DescribeTimTextureLayout()
    {
        if (_texture == null) return "";
        string size = $"{_texture.Width}x{_texture.Height}";
        if (!_texture.HasCluts) return $"{size}, 16-bit direct colour";
        var pages = GetTimAtlasPages(_texture);
        int cluts = pages.Select(p => p.Clut).Distinct().Count();
        return $"{size}, indexed - atlas is {pages.Count} slice(s) of 128 px side by side, using {cluts} of {_texture.ClutCount} CLUT(s); export and import both use this layout";
    }

    // Shared texture/material browser: a list of textures with usage counts on the
    // left, a preview on the right, and a summary line describing the atlas layout
    // the viewport actually renders from. Used by the White Day PET and RE4 paths.
    private sealed class TextureListBrowserForm : Form
    {
        private readonly ListBox _list = new() { Dock = DockStyle.Left, Width = 300, IntegralHeight = false };
        private readonly PictureBox _picture = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 32, 32), SizeMode = PictureBoxSizeMode.Zoom };
        private readonly Label _info = new() { Dock = DockStyle.Bottom, Height = 66, Padding = new Padding(6) };
        private readonly Label _summary = new() { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6), Visible = false };
        private readonly List<TextureListEntry> _entries;
        private readonly string _usageNoun;
        private readonly Action<TextureListEntry>? _exportEntry;
        private readonly Action<TextureListEntry>? _replaceEntry;
        private Bitmap? _shown;

        public int? SelectedTextureIndex { get; private set; }

        public TextureListBrowserForm(IReadOnlyList<TextureListEntry> entries, bool selectable, string caption,
            string usageNoun = "polygons", string? summary = null,
            Action<TextureListEntry>? exportEntry = null, Action<TextureListEntry>? replaceEntry = null)
        {
            _entries = entries.ToList();
            _usageNoun = usageNoun;
            _exportEntry = exportEntry;
            _replaceEntry = replaceEntry;
            Text = caption;
            if (!string.IsNullOrWhiteSpace(summary))
            {
                _summary.Text = summary;
                _summary.Visible = true;
            }
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 560);
            MinimumSize = new Size(620, 380);

            foreach (var entry in _entries)
                _list.Items.Add(DescribeTexture(entry));

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
            var close = new Button { Text = selectable ? "Cancel" : "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(close);
            if (selectable)
            {
                var ok = new Button { Text = "OK", AutoSize = true, DialogResult = DialogResult.OK };
                buttons.Controls.Add(ok);
                AcceptButton = ok;
                FormClosing += (_, _) =>
                {
                    if (DialogResult == DialogResult.OK && _list.SelectedIndex >= 0)
                        SelectedTextureIndex = _entries[_list.SelectedIndex].Index;
                };
            }
            CancelButton = close;

            // Optional per-entry actions (used by the White Day PET path, where a
            // model carries several separate image files).
            if (_replaceEntry != null)
            {
                var replace = new Button { Text = "Replace image...", AutoSize = true };
                replace.Click += (_, _) => InvokeEntry(_replaceEntry);
                buttons.Controls.Add(replace);
            }
            if (_exportEntry != null)
            {
                var export = new Button { Text = "Export image...", AutoSize = true };
                export.Click += (_, _) => InvokeEntry(_exportEntry);
                buttons.Controls.Add(export);
            }

            _list.SelectedIndexChanged += (_, _) => ShowSelected();
            Controls.Add(_picture);
            Controls.Add(_list);
            Controls.Add(_info);
            Controls.Add(buttons);
            Controls.Add(_summary);
            _list.SelectedIndex = 0;
        }

        private void InvokeEntry(Action<TextureListEntry> action)
        {
            var entry = SelectedEntry();
            if (entry == null) return;
            action(entry);
            RefreshEntries();
        }

        private TextureListEntry? SelectedEntry() =>
            _list.SelectedIndex >= 0 && _list.SelectedIndex < _entries.Count ? _entries[_list.SelectedIndex] : null;

        // Re-read names/previews after a replacement changed a texture in memory.
        public void RefreshEntries()
        {
            int index = _list.SelectedIndex;
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (var entry in _entries) _list.Items.Add(DescribeTexture(entry));
            _list.EndUpdate();
            if (index >= 0 && index < _list.Items.Count) _list.SelectedIndex = index;
            ShowSelected();
        }

        private void ShowSelected()
        {
            _shown?.Dispose();
            _shown = null;
            if (_list.SelectedIndex < 0 || _list.SelectedIndex >= _entries.Count)
            {
                _picture.Image = null;
                _info.Text = "";
                return;
            }
            var entry = _entries[_list.SelectedIndex];
            if (entry.Bitmap != null)
            {
                _shown = new Bitmap(entry.Bitmap);
                _picture.Image = _shown;
            }
            else _picture.Image = null;
            string missingHint = _usageNoun == "triangles"
                ? "No PACK texture is bound to this material. Load the matching PACK textures first."
                : "Image file not found beside the PET or in the game's data folder.";
            _info.Text = $"Texture [{entry.Index}] {entry.Name}\r\n"
                + (entry.Bitmap == null ? missingHint : $"{entry.Bitmap.Width}x{entry.Bitmap.Height} pixels")
                + (entry.Used > 0
                    ? $" - {entry.Used:N0} of {entry.Total:N0} {_usageNoun} use it"
                    : $" - not used by this {(_usageNoun == "triangles" ? "model" : "mesh")}");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _picture.Image = null;
                _shown?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    private sealed class PetBitmapTexture : IViewerTexture
    {
        private readonly Bitmap _bmp;
        public string? Description;
        public int Width => _bmp.Width;
        public int Height => _bmp.Height;
        public int PaletteCount => 1;
        public PetBitmapTexture(Bitmap bmp) => _bmp = bmp;
        public uint GetPixel(int x, int y, int palette)
        {
            x = Math.Clamp(x, 0, _bmp.Width - 1);
            y = Math.Clamp(y, 0, _bmp.Height - 1);
            return unchecked((uint)_bmp.GetPixel(x, y).ToArgb());
        }
    }

    private sealed class Re4BitmapTexture : IViewerTexture
    {
        private readonly Bitmap _atlas;
        private readonly int[] _offsets;
        private readonly int[] _widths;
        public string? Description;
        public int Width => _atlas.Width;
        public int Height => _atlas.Height;
        public int PaletteCount => 1;
        public Re4BitmapTexture(Bitmap atlas, int[] offsets, int[] widths, int[] heights)
        {
            _atlas = atlas; _offsets = offsets;
            _widths = widths;
            _ = heights;
        }
        public uint GetPixel(int x, int y, int palette)
        {
            x = Math.Clamp(x, 0, _atlas.Width - 1);
            y = Math.Clamp(y, 0, _atlas.Height - 1);
            return unchecked((uint)_atlas.GetPixel(x, y).ToArgb());
        }
        public int[] Offsets => _offsets;
        public int[] Widths => _widths;
    }

    private static int ReadTimOrgX(string path)
    {
        try
        {
            using var fs = File.OpenRead(path);
            var buf = new byte[14];
            if (fs.Read(buf, 0, buf.Length) < buf.Length) return -1;
            return BitConverter.ToUInt16(buf, 12);
        }
        catch { return -1; }
    }

    private static Dictionary<string, string> ParseRsd(string path)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string raw in File.ReadAllLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith('@')) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            map[line[..eq].Trim()] = line[(eq + 1)..].Trim();
        }
        return map;
    }

    private static string? FindSibling(string dir, string baseName, string extension)
    {
        string direct = Path.Combine(dir, baseName + extension);
        if (File.Exists(direct)) return direct;
        foreach (string f in Directory.Exists(dir) ? Directory.GetFiles(dir, "*" + extension) : Array.Empty<string>())
            if (string.Equals(Path.GetFileNameWithoutExtension(f), baseName, StringComparison.OrdinalIgnoreCase))
                return f;
        return null;
    }

    // Builds textured render parts for an HMD. The GPU packets are decoded
    // directly: only the packet TPAGE word records which TIM slot each
    // polygon samples. When the folder still contains the Meditor sources
    // (.PLY/.MAT + .RSD/.TIM), those are used as a fallback if packet
    // decoding yields nothing.
    private static (List<RenderPart> Parts, IViewerTexture? Texture, string TextureDescription) LoadHmdTexturedParts(SurvivorHmd hmd, string hmdPath)
    {
        string dir = Path.GetDirectoryName(hmdPath) ?? ".";
        string baseName = Path.GetFileNameWithoutExtension(hmdPath);
        string? rsdPath = FindSibling(dir, baseName, ".RSD")
            ?? Directory.GetFiles(dir, "*.RSD").FirstOrDefault(f => true);
        Dictionary<string, string>? rsd = null;
        try { if (rsdPath != null) rsd = ParseRsd(rsdPath); } catch { rsd = null; }

        // Collect texture slots: RSD TEX[0..] order, else *.TIM in the folder.
        var texNames = new List<string>();
        if (rsd != null)
        {
            for (int i = 0; ; i++)
            {
                if (!rsd.TryGetValue($"TEX[{i}]", out string? name)) break;
                texNames.Add(name);
            }
        }
        if (texNames.Count == 0)
            texNames = Directory.GetFiles(dir, "*.TIM").Select(Path.GetFileName).Where(n => n != null).Cast<string>().ToList();

        var slots = new List<(string Name, TimFile Tim, int OrgX)>();
        foreach (string name in texNames)
        {
            string full = Path.IsPathRooted(name) ? name : Path.Combine(dir, name);
            if (!File.Exists(full))
            {
                // Case-insensitive fallback for dumps checked out on any casing.
                string? found = Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault(f => string.Equals(Path.GetFileName(f), name, StringComparison.OrdinalIgnoreCase));
                if (found == null) continue;
                full = found;
            }
            try
            {
                slots.Add((Path.GetFileName(full), new TimFile(full), ReadTimOrgX(full)));
            }
            catch { /* skip unreadable TIM */ }
        }

        HmdTimAtlas? atlas = slots.Count > 0 ? new HmdTimAtlas(slots) : null;

        // Preferred path: decode the GPU packets directly. Only the packet
        // TPAGE word says which TIM slot each polygon samples, so this is the
        // authoritative source for texturing.
        Exception? packetError = null;
        try
        {
            var packetParts = hmd.CreateRenderParts(tpageX => atlas?.PageForTpageX(tpageX) ?? tpageX);
            if (packetParts.Count > 0)
            {
                string packetDesc = atlas != null
                    ? $"Packet UV + {atlas.SlotCount} TIM(s) ({string.Join(", ", atlas.Names)})"
                    : "Packet geometry (no TIM found)";
                return (packetParts, atlas, packetDesc);
            }
        }
        catch (Exception ex) { packetError = ex; }

        // Fallback: rebuild from the Meditor .PLY/.MAT sources. These do not
        // record the texture page, so borrow it from the packet vertex keys.
        string? plyPath = null, matPath = null;
        if (rsd != null)
        {
            if (rsd.TryGetValue("PLY", out string? plyName))
                plyPath = Path.Combine(dir, plyName);
            if (rsd.TryGetValue("MAT", out string? matName))
                matPath = Path.Combine(dir, matName);
        }
        plyPath ??= FindSibling(dir, baseName, ".PLY");
        matPath ??= FindSibling(dir, baseName, ".MAT");
        if (plyPath != null && matPath != null && File.Exists(plyPath) && File.Exists(matPath) && atlas != null)
        {
            try
            {
                var pageMap = hmd.BuildTexturePageMap(tpageX => atlas.PageForTpageX(tpageX));
                var parts = PlyMatParts.Load(plyPath, matPath, pageMap);
                string desc = $"PLY/MAT + {atlas.SlotCount} TIM(s) ({string.Join(", ", atlas.Names)})";
                return (parts, atlas, desc);
            }
            catch { /* fall through to the packet error */ }
        }

        if (packetError != null) throw packetError;
        throw new InvalidDataException("No renderable geometry was found in this HMD.");
    }

    private void LoadSurvivorHmd()
    {
        if (_survivorHmd == null) return;
        // HMDs never pick a texture on their own: sibling TIM/RSD names are
        // unreliable and probing them can fail. Load the texture explicitly with
        // Texture > Load texture... instead.
        _renderParts = _survivorHmd.CreateRenderParts();
        _parts.Items.Clear();
        for (int i = 0; i < _renderParts.Count; i++) _parts.Items.Add($"Block {i:D2}", true);
        _viewport.SetModel(_renderParts, _texture == null ? null : new TimTexture(_texture));
        _viewport.SetSkeleton(null, null);
        string pointers = string.Join(", ", _survivorHmd.BlockPointers.Select((p, i) => $"{i}:{p:X8}"));
        int triangles = _renderParts.Sum(p => p.Faces.Count);
        string texture = _texture == null ? "None (use Texture > Load texture...)"
            : $"{Path.GetFileName(_texturePath)} ({_texture.Width}x{_texture.Height})";
        _details.Text = $"Game: Resident Evil Survivor PC\r\nType: HMD scene / NPC model\r\nBlocks: {_survivorHmd.BlockCount:N0}  Render parts: {_renderParts.Count:N0}  Triangles: {triangles:N0}\r\nTexture: {texture}\r\nPrimitive header: 0x{_survivorHmd.PrimitiveHeaderOffset:X}\r\nBlock pointers (word offsets): {pointers}";
    }

    private void LoadSurvivorMesh()
    {
        if (_survivor == null) return;
        _renderParts = _survivor.CreateRenderParts();
        _parts.Items.Clear();
        for (int i = 0; i < _renderParts.Count; i++) _parts.Items.Add($"Part {i:D2}", true);
        _viewport.SetModel(_renderParts, _survivor.Texture);
        var bindPose = _survivor.GetBindGlobalPose();
        _viewport.SetSkeleton(
            bindPose.Select(t => new Vector3(t.M41, t.M42, t.M43)).ToList(),
            Enumerable.Range(0, bindPose.Length).Select(_survivor.GetParentIndex).ToList());
        _details.Text = $"Game: Resident Evil Survivor PC\r\nType: NAB + NAC\r\nParts: {_renderParts.Count:N0}  Triangles: {_survivor.TriangleCount:N0}\r\nTexture: Embedded {_survivor.Texture.Width}x{_survivor.Texture.Height} A1R5G5B5 ({_survivor.Texture.SurfaceCount} surface(s))\r\nAnimation bank: {(_survivor.HasAnimationBank ? Path.GetFileName(_survivor.AnimationPath) : "Not found")}  Selectors: {_survivor.SelectorCount}";
    }

    private void LoadAnimations(ModelFile model)
    {
        _edd = null;
        _skeleton = TryGetSkeleton(model);
        _re3VertexBind = null;
        if (model.Version == Tool_Hazard.Biohazard.BioVersion.Biohazard3 && _skeleton != null &&
            CountChunksOfKind(model, ModelFile.ChunkKind.Morph) != 0)
        {
            Re3VertexBindData.TryParse(model.GetMorph(0).Data, _skeleton.NumParts, out _re3VertexBind);
        }
        _animations.Clear();

        _animation.BeginUpdate();
        _animation.Items.Clear();
        if (_skeleton != null)
        {
            // Probe by chunk count instead of throwing past the last bank.
            int banks = Math.Min(
                CountChunksOfKind(model, ModelFile.ChunkKind.Animation),
                CountChunksOfKind(model, ModelFile.ChunkKind.Armature));
            for (int bank = 0; bank < banks; bank++)
            {
                IEdd edd = model.GetEdd(bank);
                Emr keyframes = model.GetEmr(bank);
                Emr rig = _skeleton.WithKeyframes(keyframes);
                for (int i = 0; i < edd.AnimationCount; i++)
                {
                    _animations.Add(new AnimationChoice(edd, rig, bank, i));
                    _animation.Items.Add($"Bank {bank} / Animation {i:D2} ({edd.GetAnimationDuration(i)} frames)");
                }
            }
        }
        _animation.EndUpdate();
        _animation.Enabled = _animation.Items.Count != 0;
        _playPause.Enabled = _animation.Items.Count != 0;
        _timeline.Enabled = _animation.Items.Count != 0;
        if (_animation.Items.Count != 0) _animation.SelectedIndex = 0;
        else UpdateTimeline(0, 0);
    }

    private void SelectAnimation()
    {
        SetPlaying(false);
        _animationTime = 0;
        AnimationChoice? choice = CurrentAnimation;
        if (choice != null)
        {
            _edd = choice.Edd;
            _skeleton = choice.Skeleton;
        }
        int duration = CurrentAnimationDuration;
        _timeline.Maximum = Math.Max(0, duration - 1);
        UpdateTimeline(0, duration);
        ApplyCurrentPose();
    }

    private AnimationChoice? CurrentAnimation => (uint)_animation.SelectedIndex < (uint)_animations.Count
        ? _animations[_animation.SelectedIndex] : null;

    private int CurrentAnimationDuration => CurrentAnimation is AnimationChoice choice
        ? choice.Edd.GetAnimationDuration(choice.AnimationIndex)
        : _survivor != null && (uint)_animation.SelectedIndex < (uint)_survivor.SelectorCount
            ? _survivor.GetAnimationDuration(_animation.SelectedIndex) : 0;

    private void SetPlaying(bool playing)
    {
        if (playing && CurrentAnimationDuration > 1) _animationTimer.Start();
        else _animationTimer.Stop();
        _playPause.Text = _animationTimer.Enabled ? "Pause" : "Play";
    }

    private void StepAnimation(int delta)
    {
        int duration = CurrentAnimationDuration;
        if (duration == 0) return;
        _animationTime = (_animationTime + delta + duration) % duration;
        ApplyCurrentPose();
    }

    private void UpdateTimeline(int time, int duration)
    {
        _updatingTimeline = true;
        _timeline.Value = Math.Clamp(time, _timeline.Minimum, _timeline.Maximum);
        _updatingTimeline = false;
        _frameLabel.Text = duration == 0 ? "0 / 0" : $"{time + 1} / {duration}";
    }

    private void ApplyCurrentPose()
    {
        if (_renderParts.Count == 0) return;
        int duration = CurrentAnimationDuration;
        if (_survivor != null)
        {
            if (duration != 0)
            {
                int sel = _animation.SelectedIndex;
                int frame = Math.Clamp(_animationTime, 0, duration - 1);
                _survivor.ApplyPose(_renderParts, sel, frame);
                var pose = _survivor.GetGlobalPose(sel, frame);
                _viewport.SetSkeleton(
                    pose.Select(t => new Vector3(t.M41, t.M42, t.M43)).ToList(),
                    Enumerable.Range(0, pose.Length).Select(_survivor.GetParentIndex).ToList());
            }
            _viewport.RefitModel();
            UpdateTimeline(_animationTime, duration);
            _viewport.Invalidate();
            _animationTimer.Interval = Math.Max(8, (int)Math.Round(33.333 * 100.0 / (double)_speed.Value));
            return;
        }
        if (_skeleton == null) return;
        int keyFrame = 0;
        if (CurrentAnimation is AnimationChoice choice && duration != 0)
            keyFrame = choice.Edd.GetFrameIndex(choice.AnimationIndex, Math.Clamp(_animationTime, 0, duration - 1));
        Matrix4x4[] transforms = BuildPartTransforms(_skeleton, _renderParts.Count, keyFrame);
        for (int i = 0; i < _renderParts.Count; i++)
            _renderParts[i].ApplyTransform(ApplyClassicBindPose(transforms[i], i));
        SetSkeletonFromWorld(_viewport, _skeleton, BuildPartTransforms(_skeleton, _skeleton.NumParts, keyFrame));
        UpdateTimeline(_animationTime, duration);
        _viewport.Invalidate();
        _animationTimer.Interval = Math.Max(8, (int)Math.Round(33.333 * 100.0 / (double)_speed.Value));
    }

    private void PromptTexture()
    {
        if (_petModel != null || _re4Bin != null || _re4Pmd != null || _re4Pack != null ||
            _re4GenericParts != null || _re4Scenario != null)
        {
            MessageBox.Show(this, "White Day PET and RE4 models keep several textures per object and use their own texture options.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new OpenFileDialog
        {
            Title = "Load texture",
            Filter = "Supported textures (*.tim;*.pix;*.png;*.bmp;*.jpg;*.jpeg;*.tga;*.gif)|*.tim;*.pix;*.png;*.bmp;*.jpg;*.jpeg;*.tga;*.gif|" +
                     "PlayStation TIM / PIX (*.tim;*.pix)|*.tim;*.pix|Images (*.png;*.bmp;*.jpg;*.jpeg;*.tga;*.gif)|*.png;*.bmp;*.jpg;*.jpeg;*.tga;*.gif|All files (*.*)|*.*",
            InitialDirectory = _path == null ? null : Path.GetDirectoryName(_path)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            Bitmap? bitmap = null;
            TimFile tim;
            if (extension is ".tim" or ".pix")
            {
                byte[] bytes = File.ReadAllBytes(dialog.FileName);
                var blocks = Tool_Hazard.Biohazard.PIX.TimPack.Parse(bytes);
                if (blocks.Count == 0) throw new InvalidDataException("No PlayStation TIM texture was found in this file.");
                tim = new TimFile(blocks[0].Data);
            }
            else
            {
                bitmap = new Bitmap(dialog.FileName);
                tim = new TimFile(bitmap.Width, bitmap.Height, 16);
                for (int y = 0; y < bitmap.Height; y++)
                    for (int x = 0; x < bitmap.Width; x++)
                        tim.SetPixel(x, y, 0, (uint)bitmap.GetPixel(x, y).ToArgb());
            }
            ApplyLoadedTexture(tim, bitmap, dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Texture load failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyLoadedTexture(TimFile tim, Bitmap? bitmap, string path)
    {
        _texture = tim;
        _texturePath = path;
        if (_survivor != null)
        {
            // The NAB stores its texture inside the model, so applying it here is
            // what makes "Save model as" carry the new texture with it.
            _survivor.ReplaceTexture(bitmap ?? TimToBitmap(tim));
            LoadSurvivorMesh();
            return;
        }
        // Classic models can carry the TIM in a texture chunk. HMDs have no
        // embedded texture; theirs is written beside the model when saving.
        if (_model != null && CountChunksOfKind(_model, ModelFile.ChunkKind.Texture) > 0)
            _model.SetTim(0, tim);
        LoadSelectedMesh();
    }

    private static Bitmap TimToBitmap(TimFile tim)
    {
        var bitmap = new Bitmap(tim.Width, tim.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        for (int y = 0; y < tim.Height; y++)
            for (int x = 0; x < tim.Width; x++)
                bitmap.SetPixel(x, y, Color.FromArgb(unchecked((int)tim.GetPixel(x, y, 0))));
        return bitmap;
    }

    private void SaveSidecarTexture(string path)
    {
        if (_texture == null || string.Equals(_texturePath, path, StringComparison.OrdinalIgnoreCase)) return;
        try { File.WriteAllBytes(path, _texture.GetBytes()); }
        catch (Exception ex) { MessageBox.Show(this, $"Could not save the texture beside the model:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private IViewerTexture? CurrentTexture
    {
        get
        {
            if (_survivor != null) return _survivor.Texture;
            return _texture == null ? null : new TimTexture(_texture);
        }
    }

    private Bitmap? CreateTextureBitmap()
    {
        IViewerTexture? texture = CurrentTexture;
        if (texture == null) return null;
        if (_survivor == null && _texture != null && _texture.HasCluts)
        {
            var pages = GetTimAtlasPages(_texture);
            var atlas = new Bitmap(checked(pages.Count * 128), texture.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            for (int page = 0; page < pages.Count; page++)
                for (int y = 0; y < texture.Height; y++)
                    for (int x = 0; x < 128; x++)
                        if (pages[page].X + x < texture.Width)
                            atlas.SetPixel(page * 128 + x, y, Color.FromArgb(unchecked((int)texture.GetPixel(pages[page].X + x, y, pages[page].Clut))));
            return atlas;
        }
        int palettes = Math.Max(1, texture.PaletteCount);
        var bitmap = new Bitmap(texture.Width, checked(texture.Height * palettes), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        for (int palette = 0; palette < palettes; palette++)
            for (int y = 0; y < texture.Height; y++)
                for (int x = 0; x < texture.Width; x++)
                    bitmap.SetPixel(x, palette * texture.Height + y, Color.FromArgb(unchecked((int)texture.GetPixel(x, y, palette))));
        return bitmap;
    }

    private List<(int X, int Clut)> GetTimAtlasPages(TimFile tim)
    {
        var pages = new HashSet<(int X, int Clut)>();
        foreach (RenderFace face in _renderParts.SelectMany(part => part.Faces))
        {
            int clut = face.Clut >= 0 && face.Clut < tim.ClutCount ? face.Clut : face.Page;
            if (clut < 0 || clut >= tim.ClutCount) continue;
            int first = (int)MathF.Floor(face.UV.Min(uv => uv.X)) + face.Page * 128;
            int last = (int)MathF.Ceiling(face.UV.Max(uv => uv.X)) + face.Page * 128;
            for (int u = first; u <= last; u++)
            {
                int wrapped = ((u % tim.Width) + tim.Width) % tim.Width;
                pages.Add((wrapped / 128 * 128, clut));
            }
        }
        if (pages.Count == 0) pages.Add((0, 0));
        return pages.OrderBy(p => p.Clut).ThenBy(p => p.X).ToList();
    }

    private void ViewTexture()
    {
        if (_petModel != null)
        {
            ViewPetTexture();
            return;
        }
        if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null || _re4Scenario != null)
        {
            ViewRe4Texture();
            return;
        }
        using Bitmap? bitmap = CreateTextureBitmap();
        if (bitmap == null)
        {
            MessageBox.Show(this, "The current model has no texture loaded.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        ShowTexturePreview($"Texture atlas - {bitmap.Width}x{bitmap.Height}", bitmap,
            _survivor != null
                ? $"Embedded NAB texture, {_survivor.Texture.SurfaceCount} surface(s) stored side by side"
                : DescribeTimTextureLayout());
    }

    private void ExportTexture()
    {
        if (_petModel != null)
        {
            ExportPetTexture();
            return;
        }
        if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null || _re4Scenario != null)
        {
            ExportRe4Texture();
            return;
        }
        using Bitmap? bitmap = CreateTextureBitmap();
        if (bitmap == null)
        {
            MessageBox.Show(this, "The current model has no texture loaded.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog { Title = "Export texture image", Filter = "PNG image (*.png)|*.png|Bitmap image (*.bmp)|*.bmp",
            FileName = Path.GetFileNameWithoutExtension(_path ?? "texture") + "_texture.png" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        bitmap.Save(dialog.FileName, Path.GetExtension(dialog.FileName).Equals(".bmp", StringComparison.OrdinalIgnoreCase)
            ? System.Drawing.Imaging.ImageFormat.Bmp : System.Drawing.Imaging.ImageFormat.Png);
    }

    private void ReplaceTextureImage()
    {
        using var dialog = new OpenFileDialog { Title = "Replace texture from PNG/BMP", Filter = "Images (*.png;*.bmp)|*.png;*.bmp|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var bitmap = new Bitmap(dialog.FileName);
            if (_petModel != null)
            {
                ReplacePetTexture(bitmap);
                return;
            }
            if (_survivor != null)
            {
                _survivor.ReplaceTexture(bitmap);
                LoadSurvivorMesh();
            }
            else
            {
                if (_texture == null) throw new InvalidOperationException("Load a texture before importing an image.");
                if (_texture.HasCluts) ImportTimPages(_texture, bitmap, GetTimAtlasPages(_texture));
                else ImportTimAtlas(_texture, bitmap);
                if (_model != null && string.Equals(_texturePath, "Embedded TIM", StringComparison.Ordinal))
                    _model.SetTim(0, _texture);
                else if (_survivorHmd == null && !string.IsNullOrWhiteSpace(_texturePath) && File.Exists(_texturePath))
                    _texture.Save(_texturePath);
                // HMD textures are written beside the model by Save model as.
                LoadSelectedMesh();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Texture replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ImportTimPages(TimFile tim, Bitmap bitmap, List<(int X, int Clut)> pages)
    {
        if (bitmap.Width != pages.Count * 128 || bitmap.Height != tim.Height)
            throw new InvalidDataException($"Expected an atlas of {pages.Count * 128}x{tim.Height}. Export the current texture to obtain the correct layout.");

        // TIM palettes share pixel indices across pages and CLUTs. Do not silently
        // change those indices or average conflicting colours during import.
        var colours = new Dictionary<(int Clut, int Index), ushort>();
        var originalPalettes = pages.Select(p => p.Clut).Distinct().ToDictionary(c => c, tim.GetPalette);
        for (int page = 0; page < pages.Count; page++)
            for (int y = 0; y < tim.Height; y++)
                for (int x = 0; x < 128 && pages[page].X + x < tim.Width; x++)
                {
                    int sourceX = pages[page].X + x;
                    var key = (pages[page].Clut, (int)tim.GetRawPixel(sourceX, y));
                    Color color = bitmap.GetPixel(page * 128 + x, y);
                    // Preserve the exact original PS1 colour when an exported pixel
                    // is unchanged, including its semi-transparency bit.
                    ushort value = unchecked((uint)color.ToArgb()) == tim.GetPixel(sourceX, y, key.Clut)
                        ? originalPalettes[key.Clut][key.Item2]
                        : TimFile.Convert32to16(unchecked((uint)color.ToArgb()));
                    if (colours.TryGetValue(key, out ushort existing) && existing != value)
                    {
                        if (MessageBox.Show(this, "This image needs new pixel indices and fewer colours to fit the TIM palette. Rebuild the displayed pages using nearest palette colours? Colours may change, and other meshes or CLUTs using the same pixels may be affected. Keep a backup of the model and texture.\n\nFor higher-quality textures, Classic Rebirth can load PNGs; HD Loader can dump and load WebP textures.",
                            "Import indexed texture", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            QuantizeTimPages(tim, bitmap, pages);
                        else
                            throw new OperationCanceledException("Texture import cancelled; no changes were made.");
                        return;
                    }
                    colours[key] = value;
                }
        foreach (var group in colours.GroupBy(x => x.Key.Clut))
        {
            ushort[] palette = tim.GetPalette(group.Key);
            foreach (var entry in group) palette[entry.Key.Index] = entry.Value;
            tim.SetPalette(group.Key, palette);
        }
    }

    private static void QuantizeTimPages(TimFile tim, Bitmap bitmap, List<(int X, int Clut)> pages)
    {
        if (pages.GroupBy(p => p.X).All(g => g.Select(p => p.Clut).Distinct().Count() == 1))
        {
            QuantizeIndependentTimPages(tim, bitmap, pages);
            return;
        }
        int[] cluts = pages.Select(p => p.Clut).Distinct().OrderBy(c => c).ToArray();
        ushort[][] palettes = cluts.Select(tim.GetPalette).ToArray();
        int count = checked(tim.Width * tim.Height);
        var pixels = new ushort[count][];
        var covered = new bool[count];
        var written = new bool[count][];
        for (int page = 0; page < pages.Count; page++)
        {
            int palette = Array.IndexOf(cluts, pages[page].Clut);
            for (int y = 0; y < tim.Height; y++)
                for (int x = 0; x < 128 && pages[page].X + x < tim.Width; x++)
                {
                    int sx = pages[page].X + x, pos = y * tim.Width + sx;
                    if (!covered[pos])
                    {
                        covered[pos] = true;
                        int oldIndex = tim.GetRawPixel(sx, y);
                        pixels[pos] = palettes.Select(p => p[oldIndex]).ToArray();
                        written[pos] = new bool[cluts.Length];
                    }
                    uint argb = unchecked((uint)bitmap.GetPixel(page * 128 + x, y).ToArgb());
                    ushort color = argb == tim.GetPixel(sx, y, pages[page].Clut)
                        ? palettes[palette][tim.GetRawPixel(sx, y)] : TimFile.Convert32to16(argb);
                    if (written[pos][palette] && pixels[pos][palette] != color)
                        throw new InvalidDataException("The image contains different colours for the same texture pixel and CLUT on overlapping pages.");
                    pixels[pos][palette] = color;
                    written[pos][palette] = true;
                }
        }

        // Entries used by pixels outside the atlas must remain unchanged.
        var reserved = new bool[tim.ColoursPerClut];
        reserved[0] = true;
        for (int pos = 0; pos < count; pos++)
            if (!covered[pos]) reserved[tim.GetRawPixel(pos % tim.Width, pos / tim.Width)] = true;

        var histogram = new Dictionary<string, int>();
        foreach (ushort[]? pixel in pixels)
            if (pixel != null)
            {
                string key = new string(pixel.Select(c => (char)c).ToArray());
                histogram.TryGetValue(key, out int n);
                histogram[key] = n + 1;
            }

        // Weighted median-cut over the combined CLUT colours. A single index is
        // shared by every CLUT, so colours must be quantized as tuples.
        var boxes = new List<List<KeyValuePair<string, int>>> { histogram.ToList() };
        int free = reserved.Count(r => !r);
        while (boxes.Count < free)
        {
            int bestBox = -1, bestChannel = -1, bestRange = 0;
            for (int b = 0; b < boxes.Count; b++)
                for (int channel = 0; channel < cluts.Length * 4; channel++)
                {
                    int min = 255, max = 0;
                    foreach (var entry in boxes[b])
                    {
                        int v = TimChannel(entry.Key[channel / 4], channel % 4);
                        min = Math.Min(min, v); max = Math.Max(max, v);
                    }
                    int range = max - min;
                    if (boxes[b].Count > 1 && range > bestRange) { bestBox = b; bestChannel = channel; bestRange = range; }
                }
            if (bestBox < 0) break;
            var sorted = boxes[bestBox].OrderBy(e => TimChannel(e.Key[bestChannel / 4], bestChannel % 4)).ToList();
            int half = sorted.Sum(e => (long)e.Value) > int.MaxValue ? int.MaxValue : (int)(sorted.Sum(e => (long)e.Value) / 2);
            int sum = 0, split = 0;
            while (split < sorted.Count - 1 && sum < half) sum += sorted[split++].Value;
            split = Math.Clamp(split, 1, sorted.Count - 1);
            boxes[bestBox] = sorted.GetRange(0, split);
            boxes.Add(sorted.GetRange(split, sorted.Count - split));
        }

        var candidates = new List<(int Index, ushort[] Colors)>();
        for (int i = 0; i < reserved.Length; i++)
            if (reserved[i]) candidates.Add((i, palettes.Select(p => p[i]).ToArray()));
        int slot = 0;
        foreach (var box in boxes.Take(free))
        {
            while (reserved[slot]) slot++;
            var colors = new ushort[cluts.Length];
            long total = box.Sum(e => (long)e.Value);
            for (int c = 0; c < cluts.Length; c++)
            {
                int[] average = new int[4];
                for (int ch = 0; ch < 4; ch++)
                    average[ch] = (int)((box.Sum(e => (long)TimChannel(e.Key[c], ch) * e.Value) + total / 2) / total);
                colors[c] = (ushort)((average[0] >= 16 ? 0x8000 : 0) | (average[1] << 10) | (average[2] << 5) | average[3]);
            }
            candidates.Add((slot++, colors));
        }
        var mapping = new Dictionary<string, int>(histogram.Count);
        foreach (string key in histogram.Keys)
        {
            long best = long.MaxValue;
            int bestIndex = 0;
            foreach (var candidate in candidates)
            {
                long distance = 0;
                for (int c = 0; c < cluts.Length; c++)
                    for (int ch = 0; ch < 4; ch++)
                    {
                        int delta = TimChannel(key[c], ch) - TimChannel(candidate.Colors[c], ch);
                        distance += (long)delta * delta * (ch == 0 ? 4 : 1);
                    }
                if (distance < best) { best = distance; bestIndex = candidate.Index; }
            }
            mapping.Add(key, bestIndex);
        }
        foreach (var candidate in candidates)
            if (!reserved[candidate.Index])
                for (int c = 0; c < cluts.Length; c++) palettes[c][candidate.Index] = candidate.Colors[c];
        for (int c = 0; c < cluts.Length; c++) tim.SetPalette(cluts[c], palettes[c]);
        for (int pos = 0; pos < count; pos++)
            if (covered[pos])
                tim.SetRawPixel(pos % tim.Width, pos / tim.Width, (byte)mapping[new string(pixels[pos].Select(c => (char)c).ToArray())]);
    }

    private static void QuantizeIndependentTimPages(TimFile tim, Bitmap bitmap, List<(int X, int Clut)> pages)
    {
        var covered = new bool[tim.Width * tim.Height];
        foreach (var page in pages)
            for (int y = 0; y < tim.Height; y++)
                for (int x = page.X; x < Math.Min(page.X + 128, tim.Width); x++)
                    covered[y * tim.Width + x] = true;

        var reserved = new bool[tim.ColoursPerClut];
        reserved[0] = true;
        for (int i = 0; i < covered.Length; i++)
            if (!covered[i]) reserved[tim.GetRawPixel(i % tim.Width, i / tim.Width)] = true;

        // Calculate all palettes and assignments before changing the TIM.
        var newPalettes = new Dictionary<int, ushort[]>();
        var assignments = new Dictionary<int, byte>();
        foreach (int clut in pages.Select(p => p.Clut).Distinct())
        {
            ushort[] palette = tim.GetPalette(clut);
            var histogram = new Dictionary<ushort, int>();
            for (int page = 0; page < pages.Count; page++)
            {
                if (pages[page].Clut != clut) continue;
                for (int y = 0; y < tim.Height; y++)
                    for (int x = 0; x < 128 && pages[page].X + x < tim.Width; x++)
                    {
                        ushort color = TimFile.Convert32to16(unchecked((uint)bitmap.GetPixel(page * 128 + x, y).ToArgb()));
                        histogram.TryGetValue(color, out int n);
                        histogram[color] = n + 1;
                    }
            }

            int free = reserved.Count(r => !r);
            var boxes = new List<List<KeyValuePair<ushort, int>>> { histogram.ToList() };
            while (boxes.Count < free)
            {
                int bestBox = -1, bestChannel = -1;
                long bestScore = 0;
                for (int b = 0; b < boxes.Count; b++)
                {
                    if (boxes[b].Count < 2) continue;
                    long population = boxes[b].Sum(e => (long)e.Value);
                    for (int ch = 0; ch < 4; ch++)
                    {
                        int channel = ch;
                        int range = boxes[b].Max(e => TimChannel(e.Key, channel)) - boxes[b].Min(e => TimChannel(e.Key, channel));
                        long score = (long)range * population;
                        if (score > bestScore) { bestBox = b; bestChannel = ch; bestScore = score; }
                    }
                }
                if (bestBox < 0) break;
                int selectedChannel = bestChannel;
                var sorted = boxes[bestBox].OrderBy(e => TimChannel(e.Key, selectedChannel)).ToList();
                long half = sorted.Sum(e => (long)e.Value) / 2, sum = 0;
                int split = 0;
                while (split < sorted.Count - 1 && sum < half) sum += sorted[split++].Value;
                split = Math.Clamp(split, 1, sorted.Count - 1);
                boxes[bestBox] = sorted.GetRange(0, split);
                boxes.Add(sorted.GetRange(split, sorted.Count - split));
            }

            var indices = Enumerable.Range(0, reserved.Length).Where(i => reserved[i]).ToList();
            int slot = 0;
            foreach (var box in boxes.Take(free))
            {
                while (reserved[slot]) slot++;
                long total = box.Sum(e => (long)e.Value);
                int[] avg = new int[4];
                for (int ch = 0; ch < 4; ch++)
                {
                    int channel = ch;
                    avg[ch] = (int)((box.Sum(e => (long)TimChannel(e.Key, channel) * e.Value) + total / 2) / total);
                }
                palette[slot] = (ushort)((avg[0] >= 16 ? 0x8000 : 0) | (avg[1] << 10) | (avg[2] << 5) | avg[3]);
                indices.Add(slot++);
            }
            var nearest = new Dictionary<ushort, byte>();
            foreach (ushort color in histogram.Keys)
            {
                int best = int.MaxValue, index = 0;
                foreach (int candidate in indices)
                {
                    int distance = 0;
                    for (int ch = 0; ch < 4; ch++)
                    {
                        int delta = TimChannel(color, ch) - TimChannel(palette[candidate], ch);
                        distance += delta * delta * (ch == 0 ? 4 : 1);
                    }
                    if (distance < best) { best = distance; index = candidate; }
                }
                nearest[color] = (byte)index;
            }
            for (int page = 0; page < pages.Count; page++)
            {
                if (pages[page].Clut != clut) continue;
                for (int y = 0; y < tim.Height; y++)
                    for (int x = 0; x < 128 && pages[page].X + x < tim.Width; x++)
                    {
                        ushort color = TimFile.Convert32to16(unchecked((uint)bitmap.GetPixel(page * 128 + x, y).ToArgb()));
                        assignments[y * tim.Width + pages[page].X + x] = nearest[color];
                    }
            }
            newPalettes.Add(clut, palette);
        }
        foreach (var entry in newPalettes) tim.SetPalette(entry.Key, entry.Value);
        foreach (var entry in assignments) tim.SetRawPixel(entry.Key % tim.Width, entry.Key / tim.Width, entry.Value);
    }

    private static int TimChannel(int color, int channel) => channel switch
    {
        0 => (color & 0x8000) != 0 ? 31 : 0,
        1 => (color >> 10) & 31,
        2 => (color >> 5) & 31,
        _ => color & 31
    };

    private static void ImportTimAtlas(TimFile tim, Bitmap bitmap)
    {
        if (bitmap.Width != tim.Width || bitmap.Height % tim.Height != 0)
            throw new InvalidDataException($"Expected {tim.Width}x{tim.Height} for one CLUT, or a vertical multiple of that height for a CLUT atlas.");
        int suppliedCluts = bitmap.Height / tim.Height;
        if (suppliedCluts > tim.ClutCount)
            throw new InvalidDataException($"The image contains {suppliedCluts} CLUT layers, but this TIM has {tim.ClutCount}.");
        if (!tim.HasCluts)
        {
            for (int y = 0; y < tim.Height; y++)
                for (int x = 0; x < tim.Width; x++)
                    tim.SetPixel(x, y, 0, unchecked((uint)bitmap.GetPixel(x, y).ToArgb()));
            return;
        }

        // The first layer defines the shared pixel indices. Remaining layers
        // recolour those same indices, which is how multi-CLUT TIMs work.
        ushort[] firstPalette = BuildTimPalette(bitmap, new Rectangle(0, 0, tim.Width, tim.Height), tim.ColoursPerClut);
        tim.SetPalette(0, firstPalette);
        for (int y = 0; y < tim.Height; y++)
            for (int x = 0; x < tim.Width; x++)
                tim.SetPixel(x, y, 0, unchecked((uint)bitmap.GetPixel(x, y).ToArgb()));

        for (int clut = 1; clut < suppliedCluts; clut++)
        {
            var sums = new long[tim.ColoursPerClut, 4];
            var counts = new int[tim.ColoursPerClut];
            for (int y = 0; y < tim.Height; y++)
                for (int x = 0; x < tim.Width; x++)
                {
                    int index = tim.GetRawPixel(x, y);
                    Color c = bitmap.GetPixel(x, clut * tim.Height + y);
                    sums[index, 0] += c.A; sums[index, 1] += c.R; sums[index, 2] += c.G; sums[index, 3] += c.B; counts[index]++;
                }
            ushort[] palette = tim.GetPalette(clut);
            for (int i = 0; i < palette.Length; i++)
                if (counts[i] != 0)
                {
                    Color c = Color.FromArgb((int)(sums[i, 0] / counts[i]), (int)(sums[i, 1] / counts[i]),
                        (int)(sums[i, 2] / counts[i]), (int)(sums[i, 3] / counts[i]));
                    palette[i] = TimFile.Convert32to16(unchecked((uint)c.ToArgb()));
                }
            tim.SetPalette(clut, palette);
        }
    }

    private static ushort[] BuildTimPalette(Bitmap bitmap, Rectangle area, int capacity)
    {
        var result = new ushort[capacity];
        var seen = new HashSet<ushort>();
        int next = 1; // PS1 palette entry zero remains transparent.
        for (int y = area.Top; y < area.Bottom && next < capacity; y++)
            for (int x = area.Left; x < area.Right && next < capacity; x++)
            {
                ushort colour = TimFile.Convert32to16(unchecked((uint)bitmap.GetPixel(x, y).ToArgb()));
                if (colour != 0 && seen.Add(colour)) result[next++] = colour;
            }
        return result;
    }

    private void ExportSkeletalAnimation()
    {
        if (_survivor != null)
        {
            ExportSurvivorSkeletalAnimation();
            return;
        }
        AnimationChoice? choice = CurrentAnimation;
        if (choice == null || _skeleton == null)
        {
            MessageBox.Show(this, "Select an RE1, RE2, or RE3 animation first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Title = "Export skeletal animation",
            Filter = "Biohazard skeletal animation (*.bhskel.json)|*.bhskel.json|JSON (*.json)|*.json",
            FileName = $"{Path.GetFileNameWithoutExtension(_path)}_bank{choice.Bank}_anim{choice.AnimationIndex:D2}.bhskel.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        int duration = choice.Edd.GetAnimationDuration(choice.AnimationIndex);
        var frames = new float[duration][][];
        for (int time = 0; time < duration; time++)
        {
            int keyFrame = choice.Edd.GetFrameIndex(choice.AnimationIndex, time);
            Matrix4x4[] matrices = BuildPartTransforms(choice.Skeleton, choice.Skeleton.NumParts, keyFrame);
            frames[time] = matrices.Select(MatrixValues).ToArray();
        }
        var document = new
        {
            format = "Tool Hazard skeletal animation",
            version = 1,
            sourceGame = VersionName(choice.Skeleton.Version),
            sourceModel = Path.GetFileName(_path),
            sourceBank = choice.Bank,
            sourceAnimation = choice.AnimationIndex,
            framesPerSecond = 30,
            boneCount = choice.Skeleton.NumParts,
            frames
        };
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void ExportBvhAnimation()
    {
        if (_survivor != null)
        {
            ExportSurvivorBvhAnimation();
            return;
        }
        AnimationChoice? choice = CurrentAnimation;
        if (choice == null || _skeleton == null)
        {
            MessageBox.Show(this, "Select an RE1, RE2, or RE3 animation first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Title = "Export animation for Blender",
            Filter = "Biovision Hierarchy (*.bvh)|*.bvh",
            FileName = $"{Path.GetFileNameWithoutExtension(_path)}_bank{choice.Bank}_anim{choice.AnimationIndex:D2}.bvh"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        Emr skeleton = choice.Skeleton;
        var orderedBones = new List<int>();
        var sb = new StringBuilder("HIERARCHY\n");
        void WriteBone(int bone, int depth, bool root)
        {
            orderedBones.Add(bone);
            string indent = new(' ', depth * 2);
            sb.Append(indent).Append(root ? "ROOT " : "JOINT ").Append("bone_").Append(bone.ToString("D2")).Append('\n');
            sb.Append(indent).Append("{\n");
            Emr.Vector offset = root ? new Emr.Vector() : skeleton.GetRelativePosition(bone);
            sb.Append(indent).Append("  OFFSET ").Append(BvhNumber(offset.x)).Append(' ').Append(BvhNumber(offset.y)).Append(' ').Append(BvhNumber(offset.z)).Append('\n');
            sb.Append(indent).Append(root ? "  CHANNELS 6 Xposition Yposition Zposition Zrotation Yrotation Xrotation\n" : "  CHANNELS 3 Zrotation Yrotation Xrotation\n");
            byte[] children = skeleton.GetArmatureParts(bone).ToArray();
            foreach (byte child in children) WriteBone(child, depth + 1, false);
            if (children.Length == 0)
            {
                sb.Append(indent).Append("  End Site\n").Append(indent).Append("  {\n")
                    .Append(indent).Append("    OFFSET 0 0 0\n").Append(indent).Append("  }\n");
            }
            sb.Append(indent).Append("}\n");
        }
        WriteBone(0, 0, true);

        int duration = choice.Edd.GetAnimationDuration(choice.AnimationIndex);
        sb.Append("MOTION\nFrames: ").Append(duration).Append("\nFrame Time: 0.0333333333\n");
        const double angleScale = 360.0 / 4096.0;
        for (int time = 0; time < duration; time++)
        {
            int keyFrameIndex = choice.Edd.GetFrameIndex(choice.AnimationIndex, time);
            Emr.KeyFrame frame = skeleton.KeyFrames[Math.Clamp(keyFrameIndex, 0, skeleton.KeyFrames.Length - 1)];
            for (int i = 0; i < orderedBones.Count; i++)
            {
                int bone = orderedBones[i];
                if (i == 0)
                    sb.Append(BvhNumber(frame.Offset.x)).Append(' ').Append(BvhNumber(frame.Offset.y)).Append(' ').Append(BvhNumber(frame.Offset.z)).Append(' ');
                Emr.Vector angle = frame.GetAngle(bone);
                sb.Append(BvhNumber(angle.z * angleScale)).Append(' ').Append(BvhNumber(angle.y * angleScale)).Append(' ').Append(BvhNumber(angle.x * angleScale));
                if (i + 1 != orderedBones.Count) sb.Append(' ');
            }
            sb.Append('\n');
        }
        File.WriteAllText(dialog.FileName, sb.ToString());
    }

    private static string BvhNumber(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);

    private void ExportNativeAnimationBank()
    {
        if (_survivor != null)
        {
            if (!_survivor.HasAnimationBank)
            {
                MessageBox.Show(this, "No matching Survivor NAC animation bank was found.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var nacDialog = new SaveFileDialog
            {
                Title = "Export native Survivor animation bank",
                Filter = "Survivor animation bank (*.nac)|*.nac",
                FileName = Path.GetFileName(_survivor.AnimationPath)
            };
            if (nacDialog.ShowDialog(this) == DialogResult.OK)
                _survivor.SaveAnimationBank(nacDialog.FileName);
            return;
        }
        AnimationChoice? choice = CurrentAnimation;
        if (choice == null)
        {
            MessageBox.Show(this, "Select an RE1, RE2, or RE3 animation first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Title = "Export native animation bank",
            Filter = "Biohazard animation index (*.edd)|*.edd",
            FileName = $"{Path.GetFileNameWithoutExtension(_path)}_bank{choice.Bank}.edd"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllBytes(dialog.FileName, choice.Edd.Data.ToArray());
        File.WriteAllBytes(Path.ChangeExtension(dialog.FileName, ".emr"), _model!.GetEmr(choice.Bank).Data.ToArray());
    }

    private void ReplaceSurvivorAnimationBank()
    {
        if (_survivor == null)
        {
            MessageBox.Show(this, "Open a Survivor NAB model first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new OpenFileDialog { Title = "Select the source NAC (matching NAB required)", Filter = "Survivor animation bank (*.nac)|*.nac" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string nabPath = Path.ChangeExtension(dialog.FileName, ".NAB");
            if (!File.Exists(nabPath)) throw new FileNotFoundException("The matching source NAB was not found.", nabPath);
            SurvivorNab source = SurvivorNab.FromFile(nabPath);
            _survivor.ValidateAnimationBankCompatibility(source);
            if (MessageBox.Show(this, "Replace the current NAC in memory with this compatible bank? Matching selector tables do not guarantee that bone meanings or gameplay events are compatible. Save to a new NAB/NAC pair and keep a backup.",
                "Replace Survivor animation bank", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            _survivor.ReplaceAnimationBank(source);
            SetPlaying(false);
            _animation.Items.Clear();
            for (int i = 0; i < _survivor.SelectorCount; i++)
                _animation.Items.Add($"Selector {i:X2} ({_survivor.GetAnimationDuration(i)} frames)");
            _animation.Enabled = _playPause.Enabled = _timeline.Enabled = _animation.Items.Count != 0;
            if (_animation.Items.Count != 0) _animation.SelectedIndex = 0;
            else UpdateTimeline(0, 0);
            LoadSurvivorMesh();
            ApplyCurrentPose();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Survivor animation replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReplaceClassicAnimationBank()
    {
        if (_survivor != null)
        {
            MessageBox.Show(this, "This option replaces RE1–RE3 EDD/EMR banks only. Survivor NAC replacement and cross-game conversion are not yet supported.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        AnimationChoice? choice = CurrentAnimation;
        if (_model == null || choice == null)
        {
            MessageBox.Show(this, "Select a classic model animation bank first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new OpenFileDialog { Title = "Select a same-game EDD animation bank (with matching EMR)", Filter = "Biohazard animation index (*.edd)|*.edd" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string emrPath = Path.ChangeExtension(dialog.FileName, ".emr");
            if (!File.Exists(emrPath)) throw new FileNotFoundException("The matching .emr file was not found.", emrPath);
            IEdd incomingEdd = _model.Version == BioVersion.Biohazard3
                ? new Edd2(File.ReadAllBytes(dialog.FileName))
                : new Edd1(_model.Version, File.ReadAllBytes(dialog.FileName));
            var incomingEmr = new Emr(_model.Version, File.ReadAllBytes(emrPath));
            ValidateClassicAnimationBank(incomingEdd, incomingEmr, _model.GetEmr(choice.Bank), _model.GetEmr(0));
            if (MessageBox.Show(this, $"Replace bank {choice.Bank} with {incomingEdd.AnimationCount} animations? Use a bank from the same game and a compatible skeleton. Bone order and game-specific animation events cannot be verified automatically. Keep a backup and save the model to a new file.",
                "Replace animation bank", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            int bank = choice.Bank;
            _model.SetEdd(bank, incomingEdd);
            _model.SetEmr(bank, incomingEmr);
            SetPlaying(false);
            LoadAnimations(_model);
            LoadSelectedMesh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Animation bank replacement failed:\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void ValidateClassicAnimationBank(IEdd edd, Emr incoming, Emr target, Emr rig)
    {
        if (incoming.Data.Length < 8 || incoming.NumParts != rig.NumParts || incoming.KeyFrameSize == 0 || incoming.KeyFrameSize != target.KeyFrameSize ||
            incoming.KeyFrameOffset > incoming.Data.Length)
            throw new InvalidDataException("The EMR has an incompatible skeleton or keyframe format.");
        if (incoming.NumArmatures != target.NumArmatures)
            throw new InvalidDataException("The EMR skeleton hierarchy does not match the target bank.");
        if (incoming.NumArmatures != 0)
        {
            for (int i = 0; i < incoming.NumParts; i++)
                if (!incoming.GetArmatureParts(i).SequenceEqual(target.GetArmatureParts(i)))
                    throw new InvalidDataException($"The EMR skeleton hierarchy differs at bone {i}.");
        }
        int frames = incoming.KeyFrames.Length;
        if (frames == 0 || edd.AnimationCount == 0)
            throw new InvalidDataException("The animation bank has no keyframes or animations.");
        for (int animation = 0; animation < edd.AnimationCount; animation++)
            for (int frame = 0; frame < edd.GetAnimationDuration(animation); frame++)
                if ((uint)edd.GetFrameIndex(animation, frame) >= (uint)frames)
                    throw new InvalidDataException($"Animation {animation} references a missing EMR keyframe.");
    }

    private void ExportSurvivorSkeletalAnimation()
    {
        if (_survivor == null || !_survivor.HasAnimations || _animation.SelectedIndex < 0) return;
        int selector = _animation.SelectedIndex;
        using var dialog = new SaveFileDialog
        {
            Title = "Export Survivor skeletal animation",
            Filter = "Biohazard skeletal animation (*.bhskel.json)|*.bhskel.json|JSON (*.json)|*.json",
            FileName = $"{Path.GetFileNameWithoutExtension(_path)}_selector{selector:X2}.bhskel.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        int duration = _survivor.GetAnimationDuration(selector);
        var frames = new float[duration][][];
        for (int time = 0; time < duration; time++)
            frames[time] = _survivor.GetGlobalPose(selector, time).Select(MatrixValues).ToArray();
        var document = new
        {
            format = "Tool Hazard skeletal animation",
            version = 1,
            sourceGame = "Biohazard Gun Survivor PC",
            sourceModel = Path.GetFileName(_path),
            sourceAnimation = selector,
            framesPerSecond = 30,
            boneCount = _survivor.NodeCount,
            parents = Enumerable.Range(0, _survivor.NodeCount).Select(_survivor.GetParentIndex).ToArray(),
            frames
        };
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void ExportSurvivorBvhAnimation()
    {
        if (_survivor == null || !_survivor.HasAnimations || _animation.SelectedIndex < 0) return;
        int selector = _animation.SelectedIndex;
        using var dialog = new SaveFileDialog
        {
            Title = "Export Survivor animation for Blender",
            Filter = "Biovision Hierarchy (*.bvh)|*.bvh",
            FileName = $"{Path.GetFileNameWithoutExtension(_path)}_selector{selector:X2}.bvh"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var orderedBones = new List<int>();
        var sb = new StringBuilder("HIERARCHY\n");
        void WriteBone(int bone, int depth, bool root)
        {
            orderedBones.Add(bone);
            string indent = new(' ', depth * 2);
            sb.Append(indent).Append(root ? "ROOT " : "JOINT ").Append("bone_").Append(bone.ToString("D2")).Append('\n');
            sb.Append(indent).Append("{\n");
            Matrix4x4 bind = _survivor.GetBindLocal(bone);
            sb.Append(indent).Append("  OFFSET ").Append(BvhNumber(bind.M41)).Append(' ').Append(BvhNumber(bind.M42)).Append(' ').Append(BvhNumber(bind.M43)).Append('\n');
            sb.Append(indent).Append(root ? "  CHANNELS 6 Xposition Yposition Zposition Zrotation Yrotation Xrotation\n" : "  CHANNELS 3 Zrotation Yrotation Xrotation\n");
            int[] children = Enumerable.Range(0, _survivor.NodeCount).Where(x => _survivor.GetParentIndex(x) == bone).ToArray();
            foreach (int child in children) WriteBone(child, depth + 1, false);
            if (children.Length == 0)
                sb.Append(indent).Append("  End Site\n").Append(indent).Append("  {\n").Append(indent).Append("    OFFSET 0 0 0\n").Append(indent).Append("  }\n");
            sb.Append(indent).Append("}\n");
        }
        int root = Enumerable.Range(0, _survivor.NodeCount).FirstOrDefault(x => _survivor.GetParentIndex(x) < 0);
        WriteBone(root, 0, true);
        int duration = _survivor.GetAnimationDuration(selector);
        sb.Append("MOTION\nFrames: ").Append(duration).Append("\nFrame Time: 0.0333333333\n");
        for (int time = 0; time < duration; time++)
        {
            Matrix4x4[] local = _survivor.GetLocalPose(selector, time);
            for (int i = 0; i < orderedBones.Count; i++)
            {
                Matrix4x4 m = local[orderedBones[i]];
                if (i == 0) sb.Append(BvhNumber(m.M41)).Append(' ').Append(BvhNumber(m.M42)).Append(' ').Append(BvhNumber(m.M43)).Append(' ');
                Vector3 euler = SurvivorEulerZyx(m);
                sb.Append(BvhNumber(euler.Z)).Append(' ').Append(BvhNumber(euler.Y)).Append(' ').Append(BvhNumber(euler.X));
                if (i + 1 != orderedBones.Count) sb.Append(' ');
            }
            sb.Append('\n');
        }
        File.WriteAllText(dialog.FileName, sb.ToString());
    }

    private static Vector3 SurvivorEulerZyx(Matrix4x4 m)
    {
        const float radiansToDegrees = 180f / MathF.PI;
        float y = MathF.Asin(Math.Clamp(m.M13, -1f, 1f));
        float cosine = MathF.Cos(y);
        float x, z;
        if (MathF.Abs(cosine) > 0.00001f)
        {
            x = MathF.Atan2(-m.M23, m.M33);
            z = MathF.Atan2(-m.M12, m.M11);
        }
        else
        {
            x = 0;
            z = MathF.Atan2(m.M21, m.M22);
        }
        return new Vector3(x * radiansToDegrees, y * radiansToDegrees, z * radiansToDegrees);
    }

    private static float[] MatrixValues(Matrix4x4 m) => new[]
    {
        m.M11, m.M12, m.M13, m.M14, m.M21, m.M22, m.M23, m.M24,
        m.M31, m.M32, m.M33, m.M34, m.M41, m.M42, m.M43, m.M44
    };

    private void SaveModelAs()
    {
        if (_re4Bin != null || _re4Pmd != null || _re4Pack != null || _re4Scenario != null)
        {
            SaveRe4As();
            return;
        }
        if (_survivor != null && _path != null)
        {
            using var survivorDialog = new SaveFileDialog { FileName = Path.GetFileName(_path), Filter = "Survivor model (*.nab)|*.nab" };
            if (survivorDialog.ShowDialog(this) == DialogResult.OK)
            {
                _survivor.Save(survivorDialog.FileName);
                if (_survivor.HasAnimationBank)
                    _survivor.SaveAnimationBank(Path.ChangeExtension(survivorDialog.FileName, ".NAC"));
            }
            return;
        }
        if (_petModel != null && _path != null)
        {
            using var petDialog = new SaveFileDialog { FileName = Path.GetFileName(_path), Filter = "White Day PET (*.pet)|*.pet|All files (*.*)|*.*" };
            if (petDialog.ShowDialog(this) == DialogResult.OK)
            {
                SavePet(petDialog.FileName);
            }
            return;
        }
        if (_survivorHmd != null && _path != null)
        {
            using var hmdDialog = new SaveFileDialog { FileName = Path.GetFileName(_path), Filter = "PlayStation HMD (*.hmd)|*.hmd|All files (*.*)|*.*" };
            if (hmdDialog.ShowDialog(this) != DialogResult.OK) return;
            File.WriteAllBytes(hmdDialog.FileName, _survivorHmd.Data);
            SaveSidecarTexture(Path.ChangeExtension(hmdDialog.FileName, ".tim"));
            return;
        }
        if (_model == null || _path == null) return;
        using var dialog = new SaveFileDialog { FileName = Path.GetFileName(_path), Filter = "Biohazard model (*.emd;*.pld)|*.emd;*.pld|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            bool embeddedTexture = CountChunksOfKind(_model, ModelFile.ChunkKind.Texture) > 0;
            if (_texture != null && embeddedTexture) _model.SetTim(0, _texture);
            _model.Save(dialog.FileName);
            if (_texture != null && !embeddedTexture)
                SaveSidecarTexture(Path.ChangeExtension(dialog.FileName, ".tim"));
        }
    }

    // Porting aid: the selected part's bounding box makes it possible to choose a
    // scale factor from numbers instead of eyeballing the viewport.
    private void UpdatePartInfo()
    {
        int index = _parts.SelectedIndex;
        if (index < 0 || index >= _renderParts.Count)
        {
            _partInfo.Text = "";
            return;
        }
        RenderPart part = _renderParts[index];
        if (part.LocalVertices.Length == 0)
        {
            _partInfo.Text = $"Selected part {index:D2}: no vertices.";
            return;
        }
        Vector3 min = part.LocalVertices.Aggregate(Vector3.Min);
        Vector3 max = part.LocalVertices.Aggregate(Vector3.Max);
        Vector3 size = max - min;
        _partInfo.Text = $"Part {index:D2}: {part.Faces.Count:N0} faces, bounds {min.X:N0},{min.Y:N0},{min.Z:N0}"
            + $"\r\nSize {size.X:N0} x {size.Y:N0} x {size.Z:N0} units ({size.X / 1000f:0.###} x {size.Y / 1000f:0.###} x {size.Z / 1000f:0.###})";
    }

    private int SelectedPartIndex()
    {
        int index = _parts.SelectedIndex;
        if (index < 0) MessageBox.Show(this, "Select a part in the Visible parts list first.", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return index;
    }

    private IModelMesh? GetEditableMesh(bool selectedPart)
    {
        if (_model == null || _mesh.SelectedIndex < 0) return null;
        IModelMesh source = _model.GetMesh(_mesh.SelectedIndex);
        if (!selectedPart) return source;
        int selected = SelectedPartIndex();
        if (selected < 0 || selected >= source.NumParts) return null;
        IModelMeshBuilder builder = source.ToBuilder();
        for (int i = builder.Count - 1; i >= 0; i--) if (i != selected) builder.RemoveAt(i);
        return builder.ToMesh();
    }

    private void ExportMesh(bool selectedPart, bool native)
    {
        if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null || _re4Scenario != null)
        {
            if (native)
            {
                if (_re4Bin != null && !_re4Bin.CanSaveNative)
                {
                    MessageBox.Show(this, "PS2 VIF BIN has no native mesh writer; export to OBJ instead.", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                SaveRe4As();
                return;
            }
            ExportRe4Mesh("obj");
            return;
        }
        if (_survivorHmd != null)
        {
            ExportSurvivorHmdMesh(selectedPart, native);
            return;
        }
        if (_survivor != null)
        {
            int selected = selectedPart ? SelectedPartIndex() : -1;
            if (selectedPart && selected < 0) return;
            if (native && !selectedPart)
            {
                using var nabDialog = new SaveFileDialog { FileName = Path.GetFileName(_path), Filter = "Survivor model (*.nab)|*.nab" };
                if (nabDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _survivor.Save(nabDialog.FileName);
                    if (_survivor.HasAnimationBank)
                        _survivor.SaveAnimationBank(Path.ChangeExtension(nabDialog.FileName, ".NAC"));
                }
                return;
            }
            string extension = native ? "md2" : "obj";
            using var survivorDialog = new SaveFileDialog
            {
                FileName = selectedPart ? $"survivor_part_{selected:D2}.{extension}" : $"{Path.GetFileNameWithoutExtension(_path)}.{extension}",
                Filter = native ? "RE3-compatible mesh (*.md2)|*.md2" : "Wavefront OBJ (*.obj)|*.obj"
            };
            if (survivorDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                if (native) File.WriteAllBytes(survivorDialog.FileName, _survivor.ToMd2(selected).Data.ToArray());
                else _survivor.ExportObj(survivorDialog.FileName, selected);
            }
            catch (Exception ex) { MessageBox.Show(this, $"Mesh export failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            return;
        }
        if (_petModel != null)
        {
            ExportPetMesh(selectedPart);
            return;
        }
        IModelMesh? export = GetEditableMesh(selectedPart);
        if (export == null) return;
        string ext = native ? NativeExtension(export.Version) : "obj";
        using var dialog = new SaveFileDialog { FileName = selectedPart ? $"part_{_parts.SelectedIndex:D2}.{ext}" : $"mesh.{ext}", Filter = native ? $"Native mesh (*.{ext})|*.{ext}|All files (*.*)|*.*" : "Wavefront OBJ (*.obj)|*.obj" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (native) File.WriteAllBytes(dialog.FileName, export.Data.ToArray());
        else new ObjExporter().Export(export, dialog.FileName, TexturePages);
    }

    private void ReplaceMesh(bool selectedPart, bool native)
    {
        if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null || _re4Scenario != null)
        {
            ImportRe4Mesh();
            return;
        }
        if (_survivorHmd != null)
        {
            ReplaceSurvivorHmdMesh(selectedPart, native);
            return;
        }
        if (_survivor != null)
        {
            ReplaceSurvivorMesh(selectedPart, native);
            return;
        }
        if (_petModel != null)
        {
            ReplacePetMesh(selectedPart, native);
            return;
        }
        if (_model == null || _mesh.SelectedIndex < 0) return;
        IModelMesh current = _model.GetMesh(_mesh.SelectedIndex);
        string ext = native ? NativeExtension(current.Version) : "obj";
        using var dialog = new OpenFileDialog { Filter = native ? $"Native mesh (*.{ext})|*.{ext}|All files (*.*)|*.*" : "Wavefront OBJ (*.obj)|*.obj" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            IModelMesh incoming = native ? ReadNativeMesh(current.Version, dialog.FileName) : new ObjImporter().Import(current.Version, dialog.FileName, TexturePages);
            IModelMesh replacement = incoming;
            if (selectedPart)
            {
                int selected = SelectedPartIndex();
                if (selected < 0 || selected >= current.NumParts || incoming.NumParts == 0) return;
                IModelMeshBuilder target = current.ToBuilder();
                target[selected] = incoming.ToBuilder()[0];
                replacement = target.ToMesh();
            }
            _model.SetMesh(_mesh.SelectedIndex, replacement);
            LoadSelectedMesh();
        }
        catch (Exception ex) { MessageBox.Show(this, $"Mesh replacement failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ReplaceMorphSafeMesh(bool selectedPart)
    {
        // HMD OBJ replacement already edits positions in-place and retains every VtxMIMe,
        // primitive and animation block. Route it through that existing strict path.
        if (_survivorHmd != null)
        {
            ReplaceSurvivorHmdMesh(selectedPart, false);
            return;
        }
        if (_model == null || _mesh.SelectedIndex < 0)
        {
            MessageBox.Show(this,
                "Morph-safe replacement is available for RE2/RE3 EMD/PLD meshes and Survivor HMD files.",
                "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        IModelMesh current = _model.GetMesh(_mesh.SelectedIndex);
        if (current.Version != BioVersion.Biohazard2 && current.Version != BioVersion.Biohazard3)
        {
            MessageBox.Show(this, "This model does not use the RE2/RE3 indexed cloth-morph layout.",
                "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        int selected = selectedPart ? SelectedPartIndex() : -1;
        if (selectedPart && (selected < 0 || selected >= current.NumParts)) return;
        using var dialog = new OpenFileDialog
        {
            Title = "Replace native positions while preserving cloth/morph vertex order",
            Filter = "Morph-safe Wavefront OBJ (*.obj)|*.obj|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            IModelMesh incoming = new ObjImporter().Import(current.Version, dialog.FileName, TexturePages);
            IModelMesh replacement = MorphSafeMeshEditor.ReplacePositions(current, incoming, selected);
            _model.SetMesh(_mesh.SelectedIndex, replacement);
            LoadSelectedMesh();
            MessageBox.Show(this,
                "Positions replaced without rebuilding native face or vertex indices. Save the model as a new EMD/PLD and test its original cloth/morph animation in-game.",
                "Morph-safe replacement", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Morph-safe replacement rejected the OBJ:\n{ex.Message}",
                "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportSurvivorHmdMesh(bool selectedPart, bool native)
    {
        if (_survivorHmd == null) return;
        int selected = selectedPart ? SelectedPartIndex() : -1;
        if (selectedPart && selected < 0) return;
        if (native && selectedPart)
        {
            MessageBox.Show(this,
                "An HMD part is not a self-contained native file. Export the selected part as OBJ, or export the whole HMD natively.",
                "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string extension = native ? "hmd" : "obj";
        using var dialog = new SaveFileDialog
        {
            FileName = selectedPart ? $"hmd_part_{selected:D2}.obj" : $"{Path.GetFileNameWithoutExtension(_path)}.{extension}",
            Filter = native ? "PlayStation HMD (*.hmd)|*.hmd" : "Wavefront OBJ (*.obj)|*.obj"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (native) File.WriteAllBytes(dialog.FileName, _survivorHmd.Data);
            else _survivorHmd.ExportObj(dialog.FileName, selected);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"HMD mesh export failed:\n{ex.Message}", "Tool Hazard Model Viewer",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReplaceSurvivorHmdMesh(bool selectedPart, bool native)
    {
        if (_survivorHmd == null) return;
        int selected = selectedPart ? SelectedPartIndex() : -1;
        if (selectedPart && selected < 0) return;
        using var dialog = new OpenFileDialog
        {
            Filter = native
                ? "PlayStation HMD (*.hmd)|*.hmd|All files (*.*)|*.*"
                : "Wavefront OBJ (*.obj)|*.obj"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (native)
                _survivorHmd.ReplaceFromHmd(SurvivorHmd.FromFile(dialog.FileName), selected);
            else
                _survivorHmd.ReplaceFromObj(dialog.FileName, selected);
            LoadSurvivorHmd();
            if (selected >= 0 && selected < _parts.Items.Count) _parts.SelectedIndex = selected;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"HMD mesh replacement failed:\n{ex.Message}", "Tool Hazard Model Viewer",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ScaleMesh(bool selectedPart)
    {
        try
        {
            bool supported = _survivor != null || _model != null || _petModel != null ||
                _re4Bin != null || _re4Pmd != null || _re4GenericParts != null;
            if (!supported)
            {
                MessageBox.Show(this, _survivorHmd != null
                        ? "HMD scenes are read-only, so they cannot be scaled."
                        : "Open a model that can be scaled first.",
                    "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int selected = selectedPart ? SelectedPartIndex() : -1;
            if (selectedPart && selected < 0) return;
            if (selected >= _renderParts.Count) return;

            // Preview on the rendered geometry while the dialog is open; the model
            // itself (and every save/export path) only changes once OK is pressed.
            var original = _renderParts.Select(p => (Vector3[])p.LocalVertices.Clone()).ToArray();
            // PET parts hold already-skinned vertices, so preview them around their
            // own centre rather than letting the whole model drift from the origin.
            bool aboutCentroid = _petModel != null;
            float? result = PromptScaleFactor(selectedPart ? $"part {selected:D2}" : "the whole mesh",
                value => PreviewScale(original, value, selected, aboutCentroid),
                () => RestoreScalePreview(original));
            RestoreScalePreview(original);
            if (result is not float scale) return;
            ApplyScale(scale, selected);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Mesh scaling failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Porting aid: instead of guessing a factor, type the size the part must become
    // (for example the target character's arm length) and scale to match it.
    private void FitSelectedPart()
    {
        try
        {
            if (_survivorHmd != null)
            {
                MessageBox.Show(this, "HMD scenes are read-only, so they cannot be scaled.", "Tool Hazard Model Viewer",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int selected = SelectedPartIndex();
            if (selected < 0 || selected >= _renderParts.Count) return;
            RenderPart part = _renderParts[selected];
            Vector3 size = PartSize(part.LocalVertices);
            if (size.LengthSquared() <= 0) return;

            var original = _renderParts.Select(p => (Vector3[])p.LocalVertices.Clone()).ToArray();
            bool aboutCentroid = _petModel != null;
            using var dialog = new Form
            {
                Text = "Fit part to size",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(400, 168)
            };
            var axis = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(150, 12), Width = 120 };
            axis.Items.AddRange(new object[] { "Height (Y)", "Width (X)", "Depth (Z)" });
            axis.SelectedIndex = 0;
            var target = new NumericUpDown { Location = new Point(150, 44), Width = 120, DecimalPlaces = 3, Increment = 10m, Minimum = 0.001m, Maximum = 1000000m, Value = Math.Round((decimal)size.Y, 3) };
            var info = new Label { Location = new Point(12, 78), AutoSize = false, Width = 376, Height = 34, Text = FormatSize(size) };
            var apply = new Button { Text = "Apply", DialogResult = DialogResult.OK, Location = new Point(222, 132), AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(308, 132), AutoSize = true };
            float Current() => axis.SelectedIndex switch { 1 => size.X, 2 => size.Z, _ => size.Y };

            void Preview()
            {
                float current = Current();
                float factor = current > 0 ? (float)target.Value / current : 1f;
                if (factor > 0 && float.IsFinite(factor))
                    PreviewScale(original, factor, selected, aboutCentroid);
            }

            axis.SelectedIndexChanged += (_, _) =>
            {
                target.Value = Math.Clamp(Math.Round((decimal)Current(), 3), target.Minimum, target.Maximum);
                Preview();
            };
            target.ValueChanged += (_, _) => Preview();
            dialog.Controls.AddRange(new Control[]
            {
                new Label { Text = "Fit axis:", Location = new Point(12, 14), AutoSize = true }, axis,
                new Label { Text = "Target size:", Location = new Point(12, 46), AutoSize = true }, target,
                info, apply, cancel
            });
            dialog.AcceptButton = apply;
            dialog.CancelButton = cancel;
            DialogResult result = dialog.ShowDialog(this);
            float currentSize = Current();
            float fitFactor = currentSize > 0 ? (float)target.Value / currentSize : 1f;
            RestoreScalePreview(original);
            if (result != DialogResult.OK || !(fitFactor > 0) || !float.IsFinite(fitFactor) || Math.Abs(fitFactor - 1f) < 0.0001f)
                return;
            ApplyScale(fitFactor, selected);
            UpdatePartInfo();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Fitting the part failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static Vector3 PartSize(Vector3[] vertices)
    {
        if (vertices.Length == 0) return Vector3.Zero;
        return vertices.Aggregate(Vector3.Max) - vertices.Aggregate(Vector3.Min);
    }

    private static string FormatSize(Vector3 size) =>
        $"Current size {size.X:N0} x {size.Y:N0} x {size.Z:N0} units ({size.X / 1000f:0.###} x {size.Y / 1000f:0.###} x {size.Z / 1000f:0.###})";

    private void PreviewScale(Vector3[][] original, float scale, int selected, bool aboutCentroid)
    {
        for (int i = 0; i < _renderParts.Count && i < original.Length; i++)
        {
            RenderPart part = _renderParts[i];
            Vector3[] source = original[i];
            bool target = selected < 0 || i == selected;
            Vector3 anchor = aboutCentroid ? Centroid(source) : Vector3.Zero;
            for (int v = 0; v < part.LocalVertices.Length && v < source.Length; v++)
                part.LocalVertices[v] = target ? anchor + (source[v] - anchor) * scale : source[v];
            part.ApplyTransform(part.Transform);
        }
        _viewport.Invalidate();
    }

    private static Vector3 Centroid(Vector3[] vertices)
    {
        if (vertices.Length == 0) return Vector3.Zero;
        Vector3 total = Vector3.Zero;
        foreach (Vector3 vertex in vertices) total += vertex;
        return total / vertices.Length;
    }

    private void RestoreScalePreview(Vector3[][] original)
    {
        for (int i = 0; i < _renderParts.Count && i < original.Length; i++)
        {
            RenderPart part = _renderParts[i];
            Vector3[] source = original[i];
            for (int v = 0; v < part.LocalVertices.Length && v < source.Length; v++)
                part.LocalVertices[v] = source[v];
            part.ApplyTransform(part.Transform);
        }
        _viewport.Invalidate();
    }

    private void ApplyScale(float scale, int selected)
    {
        if (_survivor != null)
        {
            _survivor.ScaleParts(scale, selected);
            LoadSurvivorMesh();
            return;
        }
        if (_petModel != null)
        {
            ScalePetMeshes(scale, selected);
            LoadPetSelectedMesh();
            return;
        }
        if (_re4Bin != null)
        {
            ScaleRe4Bin(scale, selected);
            LoadRe4SelectedMesh();
            return;
        }
        if (_re4Pmd != null)
        {
            ScaleRe4Pmd(scale, selected);
            LoadRe4SelectedMesh();
            return;
        }
        if (_re4GenericParts != null)
        {
            for (int i = 0; i < _re4GenericParts.Count; i++)
                if (selected < 0 || i == selected) ScaleRe4PartVertices(_re4GenericParts[i], scale);
            LoadRe4SelectedMesh();
            return;
        }
        if (_model == null || _mesh.SelectedIndex < 0) return;
        if (IsEmptyMeshChunk(_model, _mesh.SelectedIndex)) return;
        IModelMesh source = _model.GetMesh(_mesh.SelectedIndex);
        IModelMeshBuilder builder = source.ToBuilder();
        if (selected >= builder.Count) return;
        for (int i = 0; i < builder.Count; i++)
        {
            if (selected >= 0 && i != selected) continue;
            if (ScaleBuilderPart(builder[i], scale)) continue;
            MessageBox.Show(this, "This mesh layout cannot be scaled in place.", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        _model.SetMesh(_mesh.SelectedIndex, builder.ToMesh());
        LoadSelectedMesh();
    }

    // PET vertices live in bone-local frames, so a uniform local scale grows each
    // mesh object around its joints while the skeleton and weights stay intact.
    private void ScalePetMeshes(float scale, int selectedPart)
    {
        if (_petModel == null) return;
        bool boneGroup = selectedPart >= 0 && selectedPart < _petPartBones.Count;
        int bone = boneGroup ? _petPartBones[selectedPart] : -1;
        IEnumerable<WhiteDayPetMesh> meshes = boneGroup
            ? new[] { _petModel.Meshes[_petPartMeshes[selectedPart]] }
            : _petModel.Meshes;
        foreach (var mesh in meshes)
        {
            foreach (var vertex in mesh.Vertices)
            {
                if (boneGroup && DominantBone(vertex) != bone) continue;
                vertex.Position = new Vector4(vertex.Position.X * scale, vertex.Position.Y * scale,
                    vertex.Position.Z * scale, vertex.Position.W);
            }
        }
    }

    private void ScaleRe4Bin(float scale, int selected)
    {
        if (_re4Bin == null) return;
        var parts = new List<Re4MeshPart>();
        for (int i = 0; i < _re4Bin.Parts.Count; i++)
        {
            var source = _re4Bin.Parts[i];
            var scaled = new Re4MeshPart
            {
                MaterialIndex = source.MaterialIndex,
                Name = source.Name,
                Vertices = (float[])source.Vertices.Clone(),
                UniqueNormals = source.UniqueNormals,
                UniqueUvs = source.UniqueUvs,
                UniqueColors = source.UniqueColors,
                Indices = source.Indices
            };
            if (selected < 0 || i == selected) ScaleRe4PartVertices(scaled, scale);
            parts.Add(scaled);
        }
        // Rebuilds the BIN vertex arrays and patches them into the file bytes.
        _re4Bin.ReplaceGeometry(parts.ToArray());
    }

    private void ScaleRe4Pmd(float scale, int selected)
    {
        if (_re4Pmd == null) return;
        int index = 0;
        foreach (var node in _re4Pmd.Nodes)
        foreach (var mesh in node.Meshes)
        {
            if (selected < 0 || index == selected)
            {
                for (int v = 0; v < mesh.VertexCount; v++)
                {
                    mesh.VertexData[v * 16] *= scale;
                    mesh.VertexData[v * 16 + 1] *= scale;
                    mesh.VertexData[v * 16 + 2] *= scale;
                }
                if (index < _re4Pmd.Parts.Count) ScaleRe4PartVertices(_re4Pmd.Parts[index], scale);
            }
            index++;
        }
    }

    private static void ScaleRe4PartVertices(Re4MeshPart part, float scale)
    {
        for (int i = 0; i + 2 < part.Vertices.Length; i += 3)
        {
            part.Vertices[i] *= scale;
            part.Vertices[i + 1] *= scale;
            part.Vertices[i + 2] *= scale;
        }
        // Positions usually aliases Vertices; only scale a separate copy.
        if (!ReferenceEquals(part.Positions, part.Vertices))
        {
            for (int i = 0; i + 2 < part.Positions.Length; i += 3)
            {
                part.Positions[i] *= scale;
                part.Positions[i + 1] *= scale;
                part.Positions[i + 2] *= scale;
            }
        }
    }

    // Classic vertices are shorts in part-local space, so an object-style scale
    // multiplies each part around its own origin and leaves the armature alone.
    private static bool ScaleBuilderPart(IModelMeshBuilderPart part, float scale)
    {
        switch (part)
        {
            case Md1.Builder.Part md1:
                for (int i = 0; i < md1.Positions.Count; i++)
                {
                    Md1.Vector v = md1.Positions[i];
                    md1.Positions[i] = new Md1.Vector(ScaleShort(v.x, scale), ScaleShort(v.y, scale), ScaleShort(v.z, scale));
                }
                return true;
            case Md2.Builder.Part md2:
                for (int i = 0; i < md2.Positions.Count; i++)
                {
                    Md2.Vector v = md2.Positions[i];
                    md2.Positions[i] = new Md2.Vector(ScaleShort(v.x, scale), ScaleShort(v.y, scale), ScaleShort(v.z, scale));
                }
                return true;
            case Tmd.Builder.Part tmd:
                for (int i = 0; i < tmd.Positions.Count; i++)
                {
                    Tmd.Vector v = tmd.Positions[i];
                    tmd.Positions[i] = new Tmd.Vector(ScaleShort(v.x, scale), ScaleShort(v.y, scale), ScaleShort(v.z, scale));
                }
                return true;
            default:
                return false;
        }
    }

    private static short ScaleShort(short value, float scale) =>
        (short)Math.Clamp(MathF.Round(value * scale), short.MinValue, short.MaxValue);

    private float? PromptScaleFactor(string target, Action<float>? preview = null, Action? cancelPreview = null)
    {
        using var dialog = new Form
        {
            Text = "Scale mesh",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(330, 116)
        };
        var value = new NumericUpDown
        {
            Location = new Point(12, 40), Width = 120, Minimum = 0.001m, Maximum = 1000m,
            DecimalPlaces = 3, Increment = 0.05m, Value = 1m
        };
        var apply = new Button { Text = "Scale", DialogResult = DialogResult.OK, Location = new Point(152, 78), AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(238, 78), AutoSize = true };
        dialog.Controls.Add(new Label { Text = $"Scale factor for {target} (0.5 = half size, 2 = double size):", Location = new Point(12, 12), AutoSize = true });
        dialog.Controls.AddRange(new Control[] { value, apply, cancel });
        dialog.AcceptButton = apply;
        dialog.CancelButton = cancel;
        if (preview != null) value.ValueChanged += (_, _) => preview((float)value.Value);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            cancelPreview?.Invoke();
            return null;
        }
        return (float)value.Value;
    }

    // Porting aid: scale/offset the selected part's UVs with a live preview, so a
    // texture that does not line up (wrong atlas size, page offset) can be fixed here
    // instead of round-tripping through Blender. Works for Survivor NAB groups and
    // for the RE1-3 part list (which is rendered through an MD1 conversion).
    //
    // The right-hand pane draws the selected part's UVs directly on top of the
    // texture atlas (1 texel = 1 pixel, each face offset by its texture page) and
    // redraws them on every slider change, so it is visible where the UVs move to.
    private void AdjustPartUvs()
    {
        bool classic = _model != null && _mesh.SelectedIndex >= 0 && !IsEmptyMeshChunk(_model, _mesh.SelectedIndex);
        if (_survivor == null && !classic)
        {
            MessageBox.Show(this, "UV adjustment is available for Survivor NAB and RE1-3 models.", "Tool Hazard Model Viewer",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        int selected = SelectedPartIndex();
        if (selected < 0 || selected >= _renderParts.Count) return;
        try
        {
            RenderPart part = _renderParts[selected];
            var original = part.Faces.Select(f => (Vector2[])f.UV.Clone()).ToArray();
            float minU = float.MaxValue, maxU = float.MinValue, minV = float.MaxValue, maxV = float.MinValue;
            foreach (var face in part.Faces)
                foreach (var uv in face.UV)
                {
                    minU = Math.Min(minU, uv.X); maxU = Math.Max(maxU, uv.X);
                    minV = Math.Min(minV, uv.Y); maxV = Math.Max(maxV, uv.Y);
                }

            // The atlas itself never changes in this dialog, so render it once.
            // NABs carry their texture; classic models use the TIM loaded for the mesh.
            int atlasWidth, atlasHeight;
            Bitmap? textureBase = null;
            if (_survivor != null)
            {
                atlasWidth = _survivor.Texture.Width;
                atlasHeight = _survivor.Texture.Height;
                try { textureBase = RenderSurvivorTextureAtlas(_survivor.Texture); }
                catch { textureBase = null; }
            }
            else
            {
                atlasWidth = _texture?.Width ?? 256;
                atlasHeight = _texture?.Height ?? 256;
                if (_texture != null)
                    try { textureBase = TimToBitmap(_texture); }
                    catch { textureBase = null; }
            }

            using var dialog = new Form
            {
                Text = "Adjust UVs",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(1060, 660)
            };

            // Left strip keeps the original sliders; the right pane shows the
            // texture with the live UV overlay and scrolls if the atlas is larger
            // than the pane.
            var controls = new Panel { Dock = DockStyle.Left, Width = 430, Padding = new Padding(8) };
            var previewPane = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, AutoScroll = true, BackColor = Color.FromArgb(32, 32, 32) };
            var uvPicture = new PictureBox { SizeMode = PictureBoxSizeMode.AutoSize, BackColor = Color.FromArgb(32, 32, 32), Location = new Point(0, 0) };
            var uvHint = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                Padding = new Padding(6),
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.Silver,
                Text = textureBase == null
                    ? "Texture atlas could not be decoded; UVs still update in the 3D viewport."
                    : $"Texture atlas {textureBase.Width}x{textureBase.Height} - UV outlines are drawn 1:1 over the texture (each face's texture page offset included). Move the sliders to see the UVs shift live."
            };
            previewPane.Controls.Add(uvPicture);
            previewPane.Controls.Add(uvHint);

            var scaleU = new NumericUpDown { Location = new Point(150, 12), Width = 90, DecimalPlaces = 3, Increment = 0.05m, Minimum = 0.01m, Maximum = 100m, Value = 1m };
            var scaleV = new NumericUpDown { Location = new Point(150, 44), Width = 90, DecimalPlaces = 3, Increment = 0.05m, Minimum = 0.01m, Maximum = 100m, Value = 1m };
            var offsetU = new NumericUpDown { Location = new Point(150, 76), Width = 90, DecimalPlaces = 1, Increment = 1m, Minimum = -2048m, Maximum = 2048m };
            var offsetV = new NumericUpDown { Location = new Point(150, 108), Width = 90, DecimalPlaces = 1, Increment = 1m, Minimum = -2048m, Maximum = 2048m };
            // OBJ UVs are normalized to the atlas they were exported against, so a
            // port from a differently sized texture needs source/target scale.
            var sourceWidth = new NumericUpDown { Location = new Point(150, 140), Width = 70, Minimum = 1m, Maximum = 4096m, Value = atlasWidth };
            var sourceHeight = new NumericUpDown { Location = new Point(240, 140), Width = 70, Minimum = 1m, Maximum = 4096m, Value = atlasHeight };
            var matchSource = new Button { Text = "Match", Location = new Point(330, 139), AutoSize = true };
            var info = new Label
            {
                Location = new Point(12, 174),
                AutoSize = false,
                Width = 406,
                Height = 40,
                Text = $"Atlas {atlasWidth}x{atlasHeight}\r\n"
                    + $"UV pixels u {minU:0.#}..{maxU:0.#} v {minV:0.#}..{maxV:0.#}"
            };
            var apply = new Button { Text = "Apply", DialogResult = DialogResult.OK, Location = new Point(252, 226), AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(338, 226), AutoSize = true };

            Bitmap? overlay = null;

            void RenderOverlay()
            {
                if (textureBase == null) { uvPicture.Image = null; return; }
                Bitmap? previous = overlay;
                overlay = new Bitmap(textureBase);
                try
                {
                    using var g = Graphics.FromImage(overlay);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    int w = textureBase.Width, h = textureBase.Height;
                    using var border = new Pen(Color.Gray);
                    g.DrawRectangle(border, 0, 0, w - 1, h - 1);
                    using var pageGrid = new Pen(Color.FromArgb(100, 140, 140, 140)) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
                    for (int x = 128; x < w; x += 128) g.DrawLine(pageGrid, x, 0, x, h - 1);
                    using var fill = new SolidBrush(Color.FromArgb(40, 0, 255, 255));
                    using var stroke = new Pen(Color.FromArgb(255, 0, 255, 255), 1.4f);
                    using var dots = new SolidBrush(Color.White);
                    foreach (var face in part.Faces)
                    {
                        if (face.UV == null || face.UV.Length < 3) continue;
                        var pts = new PointF[face.UV.Length];
                        for (int c = 0; c < pts.Length; c++)
                            // Survivor UVs are texel pixels on the atlas; each face is
                            // offset by its texture page (128 px slots side by side),
                            // matching exactly how the viewport rasterizes them.
                            pts[c] = new PointF(face.UV[c].X + face.Page * 128f, face.UV[c].Y);
                        g.FillPolygon(fill, pts);
                        g.DrawPolygon(stroke, pts);
                        foreach (var p in pts) g.FillRectangle(dots, p.X - 1.5f, p.Y - 1.5f, 3f, 3f);
                    }
                }
                catch
                {
                    overlay?.Dispose();
                    overlay = null;
                    uvPicture.Image = null;
                    return;
                }
                uvPicture.Image = overlay;
                previous?.Dispose();
            }

            void Restore()
            {
                for (int i = 0; i < part.Faces.Count && i < original.Length; i++)
                    Array.Copy(original[i], part.Faces[i].UV, Math.Min(original[i].Length, part.Faces[i].UV.Length));
                _viewport.Invalidate();
                RenderOverlay();
            }

            void Preview()
            {
                float su = (float)scaleU.Value, sv = (float)scaleV.Value;
                float ou = (float)offsetU.Value, ov = (float)offsetV.Value;
                for (int i = 0; i < part.Faces.Count && i < original.Length; i++)
                {
                    Vector2[] source = original[i];
                    Vector2[] target = part.Faces[i].UV;
                    for (int c = 0; c < target.Length && c < source.Length; c++)
                        target[c] = new Vector2(source[c].X * su + ou, source[c].Y * sv + ov);
                }
                info.Text = $"Atlas {atlasWidth}x{atlasHeight}\r\n"
                    + $"UV pixels u {minU * su + ou:0.#}..{maxU * su + ou:0.#} v {minV * sv + ov:0.#}..{maxV * sv + ov:0.#}";
                _viewport.Invalidate();
                RenderOverlay();
            }

            scaleU.ValueChanged += (_, _) => Preview();
            scaleV.ValueChanged += (_, _) => Preview();
            offsetU.ValueChanged += (_, _) => Preview();
            offsetV.ValueChanged += (_, _) => Preview();
            matchSource.Click += (_, _) =>
            {
                scaleU.Value = Math.Clamp(sourceWidth.Value / Math.Max(1m, atlasWidth), scaleU.Minimum, scaleU.Maximum);
                scaleV.Value = Math.Clamp(sourceHeight.Value / Math.Max(1m, atlasHeight), scaleV.Minimum, scaleV.Maximum);
                Preview();
            };
            controls.Controls.AddRange(new Control[]
            {
                new Label { Text = "U scale:", Location = new Point(12, 14), AutoSize = true }, scaleU,
                new Label { Text = "V scale:", Location = new Point(12, 46), AutoSize = true }, scaleV,
                new Label { Text = "U offset (pixels):", Location = new Point(12, 78), AutoSize = true }, offsetU,
                new Label { Text = "V offset (pixels):", Location = new Point(12, 110), AutoSize = true }, offsetV,
                new Label { Text = "Source atlas width / height:", Location = new Point(12, 142), AutoSize = true }, sourceWidth,
                new Label { Text = "x", Location = new Point(226, 142), AutoSize = true }, sourceHeight, matchSource,
                info, apply, cancel
            });
            dialog.Controls.Add(previewPane);
            dialog.Controls.Add(controls);
            dialog.AcceptButton = apply;
            dialog.CancelButton = cancel;
            // Draw the starting layout so the UV map is visible before any slider move.
            Preview();
            try
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    Restore(); // cancel: put the UVs back exactly as they were
                    return;
                }
            }
            finally
            {
                overlay?.Dispose();
                textureBase?.Dispose();
            }

            float finalScaleU = (float)scaleU.Value, finalScaleV = (float)scaleV.Value;
            float finalOffsetU = (float)offsetU.Value, finalOffsetV = (float)offsetV.Value;

            ApplyPartUvs(selected, finalScaleU, finalScaleV, finalOffsetU, finalOffsetV);
            if (_survivor != null) LoadSurvivorMesh(); else LoadSelectedMesh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"UV adjustment failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Writes the dialog's UV transform back to the editable model. NABs store UVs
    // in their own per-group stream; RE1-3 meshes keep them on triangle/quad texture
    // records, so the matching builder part is edited in place and rebuilt.
    private void ApplyPartUvs(int selected, float scaleU, float scaleV, float offsetU, float offsetV)
    {
        if (_survivor != null)
        {
            _survivor.AdjustGroupUvs(selected, scaleU, scaleV, offsetU, offsetV);
            return;
        }
        if (_model == null || _mesh.SelectedIndex < 0 || IsEmptyMeshChunk(_model, _mesh.SelectedIndex)) return;
        IModelMesh source = _model.GetMesh(_mesh.SelectedIndex);
        IModelMeshBuilder builder = source.ToBuilder();
        if (selected >= builder.Count) return;
        if (!AdjustBuilderPartUvs(builder[selected], scaleU, scaleV, offsetU, offsetV))
        {
            MessageBox.Show(this, "This mesh layout cannot adjust UVs in place.", "Tool Hazard Model Viewer",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        _model.SetMesh(_mesh.SelectedIndex, builder.ToMesh());
    }

    private static bool AdjustBuilderPartUvs(IModelMeshBuilderPart part, float scaleU, float scaleV, float offsetU, float offsetV)
    {
        // Classic texture coordinates are bytes in texture-page space; round and
        // clamp instead of letting them overflow into the next page.
        static byte Byte(float value) => (byte)Math.Clamp(MathF.Round(value), byte.MinValue, byte.MaxValue);
        switch (part)
        {
            case Md1.Builder.Part md1:
                for (int i = 0; i < md1.TriangleTextures.Count; i++)
                {
                    Md1.TriangleTexture t = md1.TriangleTextures[i];
                    t.u0 = Byte(t.u0 * scaleU + offsetU); t.v0 = Byte(t.v0 * scaleV + offsetV);
                    t.u1 = Byte(t.u1 * scaleU + offsetU); t.v1 = Byte(t.v1 * scaleV + offsetV);
                    t.u2 = Byte(t.u2 * scaleU + offsetU); t.v2 = Byte(t.v2 * scaleV + offsetV);
                    md1.TriangleTextures[i] = t;
                }
                for (int i = 0; i < md1.QuadTextures.Count; i++)
                {
                    Md1.QuadTexture t = md1.QuadTextures[i];
                    t.u0 = Byte(t.u0 * scaleU + offsetU); t.v0 = Byte(t.v0 * scaleV + offsetV);
                    t.u1 = Byte(t.u1 * scaleU + offsetU); t.v1 = Byte(t.v1 * scaleV + offsetV);
                    t.u2 = Byte(t.u2 * scaleU + offsetU); t.v2 = Byte(t.v2 * scaleV + offsetV);
                    t.u3 = Byte(t.u3 * scaleU + offsetU); t.v3 = Byte(t.v3 * scaleV + offsetV);
                    md1.QuadTextures[i] = t;
                }
                return true;
            case Md2.Builder.Part md2:
                for (int i = 0; i < md2.Triangles.Count; i++)
                {
                    Md2.Triangle t = md2.Triangles[i];
                    t.tu0 = Byte(t.tu0 * scaleU + offsetU); t.tv0 = Byte(t.tv0 * scaleV + offsetV);
                    t.tu1 = Byte(t.tu1 * scaleU + offsetU); t.tv1 = Byte(t.tv1 * scaleV + offsetV);
                    t.tu2 = Byte(t.tu2 * scaleU + offsetU); t.tv2 = Byte(t.tv2 * scaleV + offsetV);
                    md2.Triangles[i] = t;
                }
                for (int i = 0; i < md2.Quads.Count; i++)
                {
                    Md2.Quad t = md2.Quads[i];
                    t.tu0 = Byte(t.tu0 * scaleU + offsetU); t.tv0 = Byte(t.tv0 * scaleV + offsetV);
                    t.tu1 = Byte(t.tu1 * scaleU + offsetU); t.tv1 = Byte(t.tv1 * scaleV + offsetV);
                    t.tu2 = Byte(t.tu2 * scaleU + offsetU); t.tv2 = Byte(t.tv2 * scaleV + offsetV);
                    t.tu3 = Byte(t.tu3 * scaleU + offsetU); t.tv3 = Byte(t.tv3 * scaleV + offsetV);
                    md2.Quads[i] = t;
                }
                return true;
            case Tmd.Builder.Part tmd:
                for (int i = 0; i < tmd.Triangles.Count; i++)
                {
                    Tmd.Triangle t = tmd.Triangles[i];
                    t.tu0 = Byte(t.tu0 * scaleU + offsetU); t.tv0 = Byte(t.tv0 * scaleV + offsetV);
                    t.tu1 = Byte(t.tu1 * scaleU + offsetU); t.tv1 = Byte(t.tv1 * scaleV + offsetV);
                    t.tu2 = Byte(t.tu2 * scaleU + offsetU); t.tv2 = Byte(t.tv2 * scaleV + offsetV);
                    tmd.Triangles[i] = t;
                }
                return true;
            default:
                return false;
        }
    }

    private void WeldSurvivorNormals()
    {
        if (_survivor == null)
        {
            MessageBox.Show(this, "Welding is available for Survivor NAB models.", "Tool Hazard Model Viewer",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new Form
        {
            Text = "Weld vertices & recalculate normals",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ClientSize = new Size(400, 164)
        };
        var distance = new NumericUpDown { Location = new Point(150, 14), Width = 90, DecimalPlaces = 4, Increment = 0.001m, Minimum = 0.0001m, Maximum = 10m, Value = 0.01m };
        var info = new Label
        {
            Location = new Point(12, 56),
            AutoSize = false,
            Width = 376,
            Height = 52,
            Text = "Vertices within this distance are treated as a single point so their normals are smoothed.\r\n" +
                   "Normals are re-oriented to point outside the model. Vertex count is unchanged (raw triangle stream)."
        };
        var apply = new Button { Text = "Apply", DialogResult = DialogResult.OK, Location = new Point(216, 122), AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(302, 122), AutoSize = true };
        dialog.Controls.AddRange(new Control[]
        {
            new Label { Text = "Weld distance:", Location = new Point(12, 16), AutoSize = true }, distance,
            info, apply, cancel
        });
        dialog.AcceptButton = apply;
        dialog.CancelButton = cancel;
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _survivor.WeldAndRecalculateNormalsOutside((float)distance.Value);
            LoadSurvivorMesh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Weld failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Renders the Survivor NAB texture atlas (surfaces side by side, exactly as the
    // viewport samples it) into a bitmap so UVs can be drawn over it 1:1.
    private static Bitmap RenderSurvivorTextureAtlas(SurvivorTexture tex)
    {
        int w = tex.Width, h = tex.Height;
        var bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var rect = new Rectangle(0, 0, w, h);
        var bits = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly, bmp.PixelFormat);
        try
        {
            int stride = bits.Stride;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    Marshal.WriteInt32(bits.Scan0, y * stride + x * 4, unchecked((int)tex.GetPixel(x, y, 0)));
        }
        finally { bmp.UnlockBits(bits); }
        return bmp;
    }

    // The OBJ exporter writes its atlas next to the model, so its size tells us the
    // coordinate space the UVs were normalized against.
    private static void TryGetObjTextureSize(string objPath, out int width, out int height)
    {
        width = 0;
        height = 0;
        foreach (string extension in new[] { ".png", ".bmp", ".jpg", ".jpeg", ".tga" })
        {
            string candidate = Path.ChangeExtension(objPath, extension);
            if (!File.Exists(candidate)) continue;
            try
            {
                using var image = new Bitmap(candidate);
                width = image.Width;
                height = image.Height;
                return;
            }
            catch
            {
                // Unreadable sibling image: fall back to the target atlas.
            }
        }
    }

    private void ReplaceSurvivorMesh(bool selectedPart, bool native)
    {
        if (_survivor == null) return;
        using var dialog = new OpenFileDialog
        {
            Filter = native
                ? "Supported native model (*.nab;*.hmd;*.emd;*.pld;*.md2)|*.nab;*.hmd;*.emd;*.pld;*.md2|All files (*.*)|*.*"
                : "Wavefront OBJ (*.obj)|*.obj"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            int selected = selectedPart ? SelectedPartIndex() : -1;
            if (selectedPart && selected < 0) return;
            string extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            if (extension == ".nab")
            {
                SurvivorNab incoming = SurvivorNab.FromFile(dialog.FileName);
                _survivor.ReplaceWith(incoming, selected);
            }
            else if (extension == ".hmd")
            {
                SurvivorHmd incoming = SurvivorHmd.FromFile(dialog.FileName);
                _survivor.ReplaceFromParts(SurvivorNab.FromHmd(incoming), selected);
            }
            else if (!native)
            {
                TryGetObjTextureSize(dialog.FileName, out int sourceWidth, out int sourceHeight);
                _survivor.ReplaceFromObj(dialog.FileName, selected, sourceWidth, sourceHeight);
            }
            else
            {
                IModelMesh incoming;
                Emr? incomingSkeleton = null;
                if (extension is ".emd" or ".pld")
                {
                    ModelFile model = ModelFile.FromFile(dialog.FileName);
                    incoming = model.GetMesh(0);
                    incomingSkeleton = TryGetSkeleton(model);
                    if (!selectedPart && incoming is Md1 re2Mesh)
                    {
                        TimFile? sourceTexture = null;
                        try { sourceTexture = model.GetTim(0); }
                        catch
                        {
                            string timPath = Path.ChangeExtension(dialog.FileName, ".TIM");
                            if (File.Exists(timPath)) sourceTexture = new TimFile(timPath);
                        }
                        if (sourceTexture != null && MessageBox.Show(this,
                            "Build a new Survivor texture from the RE2 model's TIM, preserving per-polygon texture pages and CLUTs? This replaces the current Survivor texture and may create a larger surface. Save to a new NAB and test in-game.",
                            "Import RE2 mesh and texture", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            _survivor.ReplaceFromRe2WithTexture(re2Mesh, incomingSkeleton, sourceTexture);
                            LoadSurvivorMesh();
                            return;
                        }
                    }
                }
                else if (extension == ".md2") incoming = new Md2(File.ReadAllBytes(dialog.FileName));
                else incoming = new ObjImporter().Import(BioVersion.Biohazard3, dialog.FileName, Math.Max(1, _survivor.Texture.Width / 128));
                _survivor.ReplaceFromClassic(incoming, incomingSkeleton, selected);
            }
            LoadSurvivorMesh();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Survivor mesh replacement failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportPetMesh(bool selectedPart)
    {
        if (_petModel == null || _petModel.Meshes.Count == 0) return;
        int sel = selectedPart ? SelectedPartIndex() : -1;
        if (selectedPart && sel < 0) return;
        int meshIndex = selectedPart && sel < _petPartMeshes.Count ? _petPartMeshes[sel] : -1;
        if (selectedPart && meshIndex < 0) return;
        var meshes = selectedPart ? new List<WhiteDayPetMesh> { _petModel.Meshes[meshIndex] } : _petModel.Meshes;
        string defaultName = selectedPart ? $"pet_part_{meshIndex:D2}.obj" : $"{Path.GetFileNameWithoutExtension(_path ?? "pet")}.obj";
        using var dialog = new SaveFileDialog { FileName = defaultName, Filter = "Wavefront OBJ (*.obj)|*.obj" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(false));
            writer.WriteLine("# White Day PET mesh export");
            int vertexOffset = 1;
            foreach (var mesh in meshes)
            {
                writer.WriteLine($"o {mesh.Name}");
                // Vertices (skinned to the parent-chained world bind pose, all weights)
                var worldBones = _petModel.ComputeWorldBoneMatrices();
                for (int i = 0; i < mesh.Vertices.Count; i++)
                {
                    var v = mesh.Vertices[i];
                    Vector3 pos = new(v.Position.X, v.Position.Y, v.Position.Z);
                    pos = _petModel.SkinVertex(pos, v.BoneWeights, worldBones);
                    writer.WriteLine(FormattableString.Invariant($"v {pos.X:R} {pos.Y:R} {pos.Z:R}"));
                }
                // UVs
                foreach (var poly in mesh.Polygons)
                {
                    foreach (var idx in poly.Indices)
                        writer.WriteLine(FormattableString.Invariant($"vt {idx.Uv.X:R} {1f - idx.Uv.Y:R}"));
                }
                // Normals (skinned like the vertices)
                for (int pi = 0; pi < mesh.Polygons.Count; pi++)
                {
                    foreach (var idx in mesh.Polygons[pi].Indices)
                    {
                        Vector3 n = Vector3.Normalize(idx.Normal);
                        if (idx.Index < (uint)mesh.Vertices.Count)
                        {
                            var v = mesh.Vertices[(int)idx.Index];
                            n = _petModel.SkinDirection(n, v.BoneWeights, worldBones);
                            if (n.LengthSquared() < 1e-8f) n = Vector3.UnitY; else n = Vector3.Normalize(n);
                        }
                        writer.WriteLine(FormattableString.Invariant($"vn {n.X:R} {n.Y:R} {n.Z:R}"));
                    }
                }
                // Faces
                int uvOffset = 0;
                foreach (var poly in mesh.Polygons)
                {
                    uvOffset += poly.Indices.Length;
                }
                uvOffset = 0;
                foreach (var poly in mesh.Polygons)
                {
                    writer.Write("f");
                    for (int c = 0; c < poly.Indices.Length; c++)
                    {
                        int vi = vertexOffset + (int)poly.Indices[c].Index;
                        int vti = vertexOffset + uvOffset + c;
                        int vni = vertexOffset + uvOffset + c;
                        writer.Write($" {vi}/{vti}/{vni}");
                    }
                    writer.WriteLine();
                    if (poly.Indices.Length == 4)
                    {
                        // Second triangle for quad
                        writer.Write($"f {vertexOffset + (int)poly.Indices[2].Index}/{vertexOffset + uvOffset + 2}/{vertexOffset + uvOffset + 2} ");
                        writer.Write($"{vertexOffset + (int)poly.Indices[1].Index}/{vertexOffset + uvOffset + 1}/{vertexOffset + uvOffset + 1} ");
                        writer.WriteLine($"{vertexOffset + (int)poly.Indices[3].Index}/{vertexOffset + uvOffset + 3}/{vertexOffset + uvOffset + 3}");
                    }
                    uvOffset += poly.Indices.Length;
                }
                vertexOffset += mesh.Vertices.Count;
            }
            MessageBox.Show(this, $"PET mesh exported to {dialog.FileName}.", "PET Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET mesh export failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReplacePetMesh(bool selectedPart, bool native)
    {
        if (_petModel == null) return;
        using var dialog = new OpenFileDialog { Filter = native ? "Wavefront OBJ (*.obj)|*.obj|All files (*.*)|*.*" : "Wavefront OBJ (*.obj)|*.obj|All files (*.*)|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            if (ext != ".obj") throw new InvalidDataException("Only OBJ import is supported for PET.");
            var imported = new WavefrontObjFile(dialog.FileName);
            // Rebuild PET meshes from imported OBJ (simple replacement of all meshes with the imported geometry).
            var newMeshes = new List<WhiteDayPetMesh>();
            foreach (var obj in imported.Objects)
            {
                var mesh = new WhiteDayPetMesh { Name = obj.Name };
                var verts = new List<WhiteDayPetVertex>();
                var uvs = new List<Vector2>();
                var norms = new List<Vector3>();
                foreach (var tri in obj.Triangles)
                {
                    AddVertex(verts, uvs, norms, imported, tri.a); AddVertex(verts, uvs, norms, imported, tri.b); AddVertex(verts, uvs, norms, imported, tri.c);
                }
                foreach (var quad in obj.Quads)
                {
                    AddVertex(verts, uvs, norms, imported, quad.a); AddVertex(verts, uvs, norms, imported, quad.b); AddVertex(verts, uvs, norms, imported, quad.c);
                    AddVertex(verts, uvs, norms, imported, quad.c); AddVertex(verts, uvs, norms, imported, quad.d); AddVertex(verts, uvs, norms, imported, quad.a);
                }
                mesh.Vertices = verts;
                // Build polygons: each group of 3 vertices = one triangle
                var polys = new List<WhiteDayPetPolygon>();
                for (int i = 0; i < verts.Count; i += 3)
                {
                    var poly = new WhiteDayPetPolygon
                    {
                        Indices = new WhiteDayPetPolygonIndex[3]
                        {
                            new() { Index = (uint)i, Normal = norms[i], Uv = uvs[i] },
                            new() { Index = (uint)(i + 1), Normal = norms[i + 1], Uv = uvs[i + 1] },
                            new() { Index = (uint)(i + 2), Normal = norms[i + 2], Uv = uvs[i + 2] },
                        }
                    };
                    polys.Add(poly);
                }
                mesh.Polygons = polys;
                mesh.TexMap = new byte[polys.Count];
                newMeshes.Add(mesh);
            }
            _petModel.Meshes = newMeshes;
            LoadPetSelectedMesh();
            MessageBox.Show(this, "PET mesh replaced from OBJ. Save to write the PET file.", "PET Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET mesh import failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static void AddVertex(List<WhiteDayPetVertex> verts, List<Vector2> uvs, List<Vector3> norms, WavefrontObjFile obj, WavefrontObjFile.FaceVertex fv)
    {
        var p = obj.Vertices[fv.Vertex];
        var n = obj.Normals[fv.Normal];
        var t = obj.TextureCoordinates[fv.Texture];
        verts.Add(new WhiteDayPetVertex { Position = new Vector4((float)p.x, (float)p.y, (float)p.z, 1f), BoneWeights = new List<(byte, byte)> { (255, 0) } });
        uvs.Add(new Vector2((float)t.u, (float)t.v));
        norms.Add(new Vector3((float)n.x, (float)n.y, (float)n.z));
    }

    private void SavePet(string path)
    {
        if (_petModel == null) return;
        try
        {
            using var fs = new FileStream(path, FileMode.Create);
            using var bw = new BinaryWriter(fs);

            // TEXT block
            var textMs = new MemoryStream();
            using var textWriter = new BinaryWriter(textMs);
            textWriter.Write(_petModel.Textures.Count);
            foreach (var tn in _petModel.Textures)
            {
                var nameBytes = Encoding.GetEncoding("EUC-KR").GetBytes(tn);
                var padded = new byte[44];
                Array.Copy(nameBytes, padded, Math.Min(nameBytes.Length, 43));
                textWriter.Write(padded);
            }
            WriteBlock(bw, "TEXT", textMs.ToArray());

            // BONE block
            var boneMs = new MemoryStream();
            using var boneWriter = new BinaryWriter(boneMs);
            boneWriter.Write((byte)_petModel.Bones.Count);
            foreach (var bone in _petModel.Bones)
            {
                WriteCString(boneWriter, bone.Name);
                boneWriter.Write(bone.Parent);
                // Store matrix as 12 floats in column-major order (DirectX style)
                // Matrix4x4 is row-major: M11 M12 M13 M14 / M21 M22 M23 M24 / M31 M32 M33 M34 / M41 M42 M43 M44
                // Column-major: [M11 M21 M31 M41] [M12 M22 M32 M42] [M13 M23 M33 M43] [M14 M24 M34 M44]
                // But we only store 12 floats (3x4): columns 0,1,2 and translation column
                float[] m = new float[12];
                m[0] = bone.Matrix.M11; m[1] = bone.Matrix.M21; m[2] = bone.Matrix.M31; m[3] = bone.Matrix.M41;
                m[4] = bone.Matrix.M12; m[5] = bone.Matrix.M22; m[6] = bone.Matrix.M32; m[7] = bone.Matrix.M42;
                m[8] = bone.Matrix.M13; m[9] = bone.Matrix.M23; m[10] = bone.Matrix.M33; m[11] = bone.Matrix.M43;
                foreach (float f in m) boneWriter.Write(f);
            }
            WriteBlock(bw, "BONE", boneMs.ToArray());

            // MESH blocks — one block per mesh, matching real game files
            // (layout documented in WhiteDayPetModel.Load).
            foreach (var mesh in _petModel.Meshes)
            {
                var meshMs = new MemoryStream();
                using var meshWriter = new BinaryWriter(meshMs);
                meshWriter.Write(mesh.Vertices.Count);
                foreach (var v in mesh.Vertices)
                {
                    meshWriter.Write(v.Position.X); meshWriter.Write(v.Position.Y); meshWriter.Write(v.Position.Z);
                    // Single-weight vertices are written as 0xFF + boneId + 2 trailing bytes;
                    // multi-weight vertices as (weight, boneId) pairs whose sum is 0xFF.
                    if (v.BoneWeights.Count <= 1)
                    {
                        byte boneId = v.BoneWeights.Count > 0 ? v.BoneWeights[0].BoneId : (byte)0;
                        meshWriter.Write((byte)0xFF); meshWriter.Write(boneId);
                        meshWriter.Write((byte)0); meshWriter.Write((byte)0);
                    }
                    else
                    {
                        int sum = v.BoneWeights.Sum(w => w.Weight);
                        for (int wi = 0; wi < v.BoneWeights.Count; wi++)
                        {
                            byte weight = v.BoneWeights[wi].Weight;
                            byte boneId = v.BoneWeights[wi].BoneId;
                            if (wi == v.BoneWeights.Count - 1)
                                weight = (byte)Math.Clamp(0xFF - sum + weight, 0, 255);
                            meshWriter.Write(weight); meshWriter.Write(boneId);
                        }
                    }
                }
                meshWriter.Write(mesh.Polygons.Count);
                foreach (var poly in mesh.Polygons)
                {
                    foreach (var idx in poly.Indices)
                    {
                        meshWriter.Write(idx.Index);
                        meshWriter.Write(idx.Normal.X); meshWriter.Write(idx.Normal.Y); meshWriter.Write(idx.Normal.Z);
                        meshWriter.Write(idx.Uv.X); meshWriter.Write(idx.Uv.Y);
                    }
                }
                foreach (var t in mesh.TexMap) meshWriter.Write(t);
                WriteBlock(bw, "MESH", meshMs.ToArray());
            }

            MessageBox.Show(this, $"PET saved to {path}.", "PET Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PET save failed:\n{ex.Message}", "Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static void WriteBlock(BinaryWriter bw, string id, byte[] data)
    {
        bw.Write(Encoding.ASCII.GetBytes(id));
        bw.Write(data.Length);
        bw.Write(data);
    }

    static void WriteCString(BinaryWriter bw, string s)
    {
        foreach (char c in s) bw.Write((byte)c);
        bw.Write((byte)0);
    }

    private int TexturePages => Math.Max(1, (_texture?.Width ?? 256) / 128);
    private static string NativeExtension(BioVersion version) => version switch { BioVersion.Biohazard1 => "tmd", BioVersion.Biohazard2 => "md1", _ => "md2" };
    private static IModelMesh ReadNativeMesh(BioVersion version, string path)
    {
        byte[] data = File.ReadAllBytes(path);
        return version switch { BioVersion.Biohazard1 => new Tmd(data), BioVersion.Biohazard2 => new Md1(data), _ => new Md2(data) };
    }

    private void LoadDefaultTexture(ModelFile model, string modelPath)
    {
        _texture = null;
        _texturePath = null;
        if (CountChunksOfKind(model, ModelFile.ChunkKind.Texture) > 0)
        {
            _texture = model.GetTim(0);
            _texturePath = "Embedded TIM";
        }
        else
        {
            string path = Path.ChangeExtension(modelPath, ".tim");
            if (!File.Exists(path)) path = Path.ChangeExtension(modelPath, ".TIM");
            if (File.Exists(path))
            {
                _texture = new TimFile(path);
                _texturePath = path;
            }
        }
    }

    // A mesh chunk may legally contain zero parts. RE3 EMDs use a 4-byte empty MD2
    // for the first mesh of most enemies and store the real body in the next chunk;
    // detecting that keeps the dropdown honest and the initial selection useful.
    private static bool IsEmptyMeshChunk(ModelFile model, int meshNumber)
    {
        try { return model.GetMesh(meshNumber).NumParts == 0; }
        catch { return true; }
    }

    private void LoadSelectedMesh()
    {
        if (_survivorHmd != null) { LoadSurvivorHmd(); return; }
        if (_survivor != null) { LoadSurvivorMesh(); return; }
        if (_petModel != null) { LoadPetSelectedMesh(); return; }
        if (_re4Bin != null || _re4Pmd != null || _re4GenericParts != null || _re4Scenario != null) { LoadRe4SelectedMesh(); return; }
        if (_model == null || _mesh.SelectedIndex < 0) return;
        if (IsEmptyMeshChunk(_model, _mesh.SelectedIndex))
        {
            _renderParts = new List<RenderPart>();
            _parts.Items.Clear();
            _viewport.SetModel(_renderParts, _texture == null ? null : new TimTexture(_texture));
            _viewport.SetSkeleton(null, null);
            _details.Text = $"Game: {VersionName(_model.Version)}\r\nType: {Path.GetExtension(_path!).TrimStart('.').ToUpperInvariant()}\r\nMesh {_mesh.SelectedIndex} is empty (0 parts).\r\nRE3 EMDs often keep an empty first mesh chunk; select the next mesh in the list.";
            return;
        }
        try
        {
            IModelMesh source = _model.GetMesh(_mesh.SelectedIndex);
            var converter = new MeshConverter();
            var mesh = (Md1)converter.ConvertMesh(source, Tool_Hazard.Biohazard.BioVersion.Biohazard2, remap: false);
            Emr? skeleton = _skeleton ?? TryGetSkeleton(_model);
            int keyFrame = 0;
            if (CurrentAnimation is AnimationChoice choice && CurrentAnimationDuration != 0)
                keyFrame = choice.Edd.GetFrameIndex(choice.AnimationIndex, _animationTime);
            Matrix4x4[] partTransforms = BuildPartTransforms(skeleton, mesh.NumParts, keyFrame);
            var parts = new List<RenderPart>();
            int triangles = 0;
            for (int i = 0; i < mesh.NumParts; i++)
            {
                Md1.ObjectDescriptor triObject = mesh.Objects[i * 2];
                Md1.ObjectDescriptor quadObject = mesh.Objects[i * 2 + 1];
                Vector3[] localVertices = mesh.GetPositionData(triObject)
                    .ToArray().Select(v => new Vector3(v.x, v.y, v.z)).ToArray();
                var faces = new List<RenderFace>();
                Md1.Triangle[] tris = mesh.GetTriangles(triObject).ToArray();
                Md1.TriangleTexture[] triTextures = mesh.GetTriangleTextures(triObject).ToArray();
                for (int f = 0; f < tris.Length; f++)
                {
                    Md1.Triangle t = tris[f]; Md1.TriangleTexture uv = triTextures[f];
                    faces.Add(new RenderFace(new[] { (int)t.v0, t.v1, t.v2 },
                        new[] { new Vector2(uv.u0, uv.v0), new Vector2(uv.u1, uv.v1), new Vector2(uv.u2, uv.v2) },
                        (byte)(uv.page & 0x0F), ClutFromId(uv.clutId, uv.page)));
                }
                Md1.Quad[] quads = mesh.GetQuads(quadObject).ToArray();
                Md1.QuadTexture[] quadTextures = mesh.GetQuadTextures(quadObject).ToArray();
                for (int f = 0; f < quads.Length; f++)
                {
                    Md1.Quad q = quads[f]; Md1.QuadTexture uv = quadTextures[f];
                    byte page = (byte)(uv.page & 0x0F); int clut = ClutFromId(uv.clutId, uv.page);
                    faces.Add(new RenderFace(new[] { (int)q.v0, q.v1, q.v2 },
                        new[] { new Vector2(uv.u0, uv.v0), new Vector2(uv.u1, uv.v1), new Vector2(uv.u2, uv.v2) }, page, clut));
                    faces.Add(new RenderFace(new[] { (int)q.v3, q.v2, q.v1 },
                        new[] { new Vector2(uv.u3, uv.v3), new Vector2(uv.u2, uv.v2), new Vector2(uv.u1, uv.v1) }, page, clut));
                }
                triangles += triObject.pri_count + quadObject.pri_count * 2;
                var part = new RenderPart(localVertices, faces);
                part.ApplyTransform(ApplyClassicBindPose(partTransforms[i], i));
                parts.Add(part);
            }

            if (parts.Count == 0)
            {
                _renderParts = parts;
                _parts.Items.Clear();
                _viewport.SetModel(parts, _texture == null ? null : new TimTexture(_texture));
                _viewport.SetSkeleton(null, null);
                _details.Text = $"Game: {VersionName(_model.Version)}\r\nType: {Path.GetExtension(_path!).TrimStart('.').ToUpperInvariant()}\r\nMesh {_mesh.SelectedIndex} is empty (0 parts).\r\nRE3 EMDs often keep an empty first mesh chunk; select the next mesh in the list.";
                return;
            }

            int boneCount = Math.Min(parts.Count, skeleton?.NumParts ?? parts.Count);
            _parts.Items.Clear();
            for (int i = 0; i < parts.Count; i++)
            {
                bool bound = i < boneCount;
                parts[i].Visible = bound;
                _parts.Items.Add(bound ? $"Part {i:D2}" : $"Part {i:D2} (unbound)", bound);
            }
            _viewport.SetModel(parts, _texture == null ? null : new TimTexture(_texture));
            _renderParts = parts;
            if (skeleton != null)
                SetSkeletonFromWorld(_viewport, skeleton, BuildPartTransforms(skeleton, skeleton.NumParts, keyFrame));
            else
                _viewport.SetSkeleton(null, null);
            string texture = _texture == null ? "None" : $"{(_texturePath == "Embedded TIM" ? _texturePath : Path.GetFileName(_texturePath))} ({_texture.Width}x{_texture.Height})";
            string textureLayout = _texture == null ? "" : "\r\n" + DescribeTimTextureLayout();
            string vertexBinding = _re3VertexBind == null ? "" : $"\r\nRE3 vertex bind: {_re3VertexBind.BindPose.Length} root-relative joints, {_re3VertexBind.LimbCount} seam groups";
            _details.Text = $"Game: {VersionName(_model.Version)}\r\nType: {Path.GetExtension(_path!).TrimStart('.').ToUpperInvariant()}\r\nParts: {parts.Count:N0}  Bones: {boneCount:N0}  Triangles: {triangles:N0}\r\nTexture: {texture}{textureLayout}\r\nCLUT: per polygon{vertexBinding}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Mesh load failed:\n{ex.Message}", "Tool Hazard Model Viewer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static int ClutFromId(ushort clutId, ushort page)
    {
        int y = (clutId >> 6) & 0x1FF;
        int index = y - 480;
        return index >= 0 && index < 256 ? index : page & 0x0F;
    }

    private static int CountChunksOfKind(ModelFile model, ModelFile.ChunkKind kind)
    {
        int count = 0;
        for (int i = 0; i < model.NumChunks; i++)
            if (model.GetChunkKind(i) == kind) count++;
        return count;
    }

    private static Emr? TryGetSkeleton(ModelFile model)
    {
        // Avoid exception-driven control flow: under the VS debugger each
        // first-chance throw halts execution and looks like a hang.
        if (CountChunksOfKind(model, ModelFile.ChunkKind.Armature) == 0) return null;
        return model.GetEmr(0);
    }

    private static void SetSkeletonFromWorld(ModelViewport viewport, Emr? skeleton, Matrix4x4[] world)
    {
        if (skeleton == null || world.Length == 0)
        {
            viewport.SetSkeleton(null, null);
            return;
        }
        var joints = new List<Vector3>(world.Length);
        foreach (var t in world)
            joints.Add(new Vector3(t.M41, t.M42, t.M43));
        var parents = new int[world.Length];
        for (int i = 0; i < world.Length; i++) parents[i] = -1;
        for (int i = 0; i < world.Length; i++)
            foreach (byte child in skeleton.GetArmatureParts(i))
                if (child < parents.Length) parents[child] = i;
        viewport.SetSkeleton(joints, new List<int>(parents));
    }

    private static Matrix4x4[] BuildPartTransforms(Emr? skeleton, int partCount, int keyFrameIndex)
    {
        var result = Enumerable.Repeat(Matrix4x4.Identity, partCount).ToArray();
        if (skeleton == null || skeleton.NumParts == 0) return result;

        Emr.KeyFrame[] keyFrames = skeleton.KeyFrames;
        bool hasPose = keyFrames.Length != 0;
        int poseIndex = Math.Clamp(keyFrameIndex, 0, Math.Max(0, keyFrames.Length - 1));
        var visited = new bool[Math.Min(partCount, skeleton.NumParts)];

        void Visit(int partIndex, Matrix4x4 parent)
        {
            if ((uint)partIndex >= (uint)visited.Length || visited[partIndex]) return;
            visited[partIndex] = true;

            Emr.Vector offset = partIndex == 0 && hasPose
                ? keyFrames[poseIndex].Offset
                : skeleton.GetRelativePosition(partIndex);
            Matrix4x4 local = Matrix4x4.Identity;
            if (hasPose)
            {
                Emr.Vector angle = keyFrames[poseIndex].GetAngle(partIndex);
                const float unit = MathF.PI * 2.0f / 4096.0f;
                local = Matrix4x4.CreateRotationZ(angle.z * unit)
                    * Matrix4x4.CreateRotationY(angle.y * unit)
                    * Matrix4x4.CreateRotationX(angle.x * unit);
            }
            local *= Matrix4x4.CreateTranslation(offset.x, offset.y, offset.z);
            result[partIndex] = local * parent;

            foreach (byte child in skeleton.GetArmatureParts(partIndex))
                Visit(child, result[partIndex]);
        }

        Visit(0, Matrix4x4.Identity);
        return result;
    }

    private Matrix4x4 ApplyClassicBindPose(Matrix4x4 animatedWorld, int partIndex)
    {
        if (_re3VertexBind == null || (uint)partIndex >= (uint)_re3VertexBind.BindPose.Length)
            return animatedWorld;

        Emr.Vector inverseBind = _re3VertexBind.BindPose[partIndex];
        // RE3 stores rigid-part vertices in model space.  Move them back into
        // the joint's local bind space before applying the animated world
        // matrix.  At the bind frame these two translations cancel exactly.
        return Matrix4x4.CreateTranslation(inverseBind.x, inverseBind.y, inverseBind.z) * animatedWorld;
    }

    private static string VersionName(Tool_Hazard.Biohazard.BioVersion version) => version switch
    {
        Tool_Hazard.Biohazard.BioVersion.Biohazard1 => "Resident Evil 1",
        Tool_Hazard.Biohazard.BioVersion.Biohazard2 => "Resident Evil 2",
        Tool_Hazard.Biohazard.BioVersion.Biohazard3 => "Resident Evil 3",
        _ => version.ToString()
    };

    private interface IViewerTexture
    {
        int Width { get; }
        int Height { get; }
        int PaletteCount { get; }
        uint GetPixel(int x, int y, int palette);
    }

    private sealed class TimTexture(TimFile tim) : IViewerTexture
    {
        public int Width => tim.Width;
        public int Height => tim.Height;
        public int PaletteCount => tim.ClutCount;
        public uint GetPixel(int x, int y, int palette) => tim.GetPixel(x, y, palette);
    }

    // Side-by-side atlas of the .TIM files referenced by an HMD's .RSD
    // manifest. Each TIM occupies a 128-pixel-wide slot so the viewport's
    // Page*128 addressing works unchanged. Slot order follows manifest
    // (TEX) order; PageForOrgX maps a PSX texture page (VRAM X / 64) to the
    // slot whose TIM was uploaded at that VRAM position.
    private sealed class HmdTimAtlas : IViewerTexture
    {
        private readonly TimFile[] _tims;
        private readonly Dictionary<int, int> _orgXToPage = new();
        public int Width => checked(Math.Max(128, 128 * _tims.Length));
        public int Height => _tims.Length == 0 ? 1 : _tims.Max(t => t.Height);
        public int PaletteCount => _tims.Length == 0 ? 1 : _tims.Max(t => Math.Max(1, t.ClutCount));
        public int SlotCount => _tims.Length;
        public string[] Names { get; }

        public HmdTimAtlas(List<(string Name, TimFile Tim, int OrgX)> slots)
        {
            _tims = slots.Select(s => s.Tim).ToArray();
            Names = slots.Select(s => s.Name).ToArray();
            for (int i = 0; i < slots.Count; i++)
                if (slots[i].OrgX >= 0 && !_orgXToPage.ContainsKey(slots[i].OrgX))
                    _orgXToPage[slots[i].OrgX] = i;
        }

        public int PageForOrgX(int orgX) => _orgXToPage.TryGetValue(orgX, out int page) ? page : 0;
        public int PageForTpageX(int tpageX) => PageForOrgX(tpageX * 64);

        public uint GetPixel(int x, int y, int palette)
        {
            int slot = x / 128, localX = x % 128;
            if ((uint)slot >= (uint)_tims.Length) return 0;
            var tim = _tims[slot];
            if (localX >= tim.Width || y >= tim.Height) return 0;
            return tim.GetPixel(localX, y, palette);
        }
    }

    private sealed class SurvivorTexture : IViewerTexture
    {
        private readonly ushort[] _pixels;
        private readonly (int Offset, int Width, int Height)[] _surfaces;
        public int SurfaceCount => _surfaces.Length;
        public int FirstSurfaceOffset => _surfaces[0].Offset;
        public int Width { get; }
        public int Height { get; }
        public int PaletteCount => 1;

        public SurvivorTexture(byte[] data, IReadOnlyList<(int Offset, int Width, int Height)> surfaces)
        {
            _surfaces = surfaces.ToArray();
            Width = surfaces.Sum(x => x.Width);
            Height = surfaces.Max(x => x.Height);
            _pixels = new ushort[Width * Height];
            int destinationX = 0;
            foreach ((int offset, int width, int height) in surfaces)
            {
                if (offset < 0 || offset + width * height * 2 > data.Length)
                    throw new InvalidDataException("The NAB embedded texture is truncated.");
                for (int y = 0; y < height; y++)
                    Buffer.BlockCopy(data, offset + y * width * 2, _pixels, (y * Width + destinationX) * 2, width * 2);
                destinationX += width;
            }
        }

        public uint GetPixel(int x, int y, int palette)
        {
            ushort value = _pixels[y * Width + x];
            int r = ((value >> 10) & 31) * 255 / 31;
            int g = ((value >> 5) & 31) * 255 / 31;
            int b = (value & 31) * 255 / 31;
            return 0xFF000000u | (uint)(r << 16) | (uint)(g << 8) | (uint)b;
        }

        public SurvivorTexture Rebase(byte[] data, int delta) => new SurvivorTexture(data,
            _surfaces.Select(s => (checked(s.Offset + delta), s.Width, s.Height)).ToArray());

        public void Replace(Bitmap bitmap, byte[] data)
        {
            if (bitmap.Width != Width || bitmap.Height != Height)
            {
                // Any image size is accepted: scale it onto the embedded atlas
                // layout. Surfaces are stored side by side, so one uniform scale
                // keeps every surface aligned with its stored UV range.
                using var scaled = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (var graphics = System.Drawing.Graphics.FromImage(scaled))
                {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    graphics.DrawImage(bitmap, new Rectangle(0, 0, Width, Height));
                }
                Replace(scaled, data);
                return;
            }
            int sourceX = 0;
            foreach ((int offset, int width, int height) in _surfaces)
            {
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Color color = bitmap.GetPixel(sourceX + x, y);
                    int pixel = y * Width + sourceX + x;
                    // Preserve the original A1 transparency bit. The viewer displays
                    // RGB only, but the game uses this bit when rendering the texture.
                    ushort value = (ushort)((_pixels[pixel] & 0x8000) | ((color.R * 31 / 255) << 10) | ((color.G * 31 / 255) << 5) | (color.B * 31 / 255));
                    _pixels[pixel] = value;
                    int destination = offset + (y * width + x) * 2;
                    data[destination] = (byte)value;
                    data[destination + 1] = (byte)(value >> 8);
                }
                sourceX += width;
            }
        }
    }

    private sealed class SurvivorNab
    {
        private const int VertexStride = 36;
        private const int SurfaceFormatOffset = 360;
        private const int SurfaceWidthOffset = 364;
        private const int SurfaceHeightOffset = 368;
        private const int SurfaceDataOffset = 372;
        private byte[] _data;
        private Vector3[] _vertices;
        private Vector3[] _normals;
        private Vector2[] _uv;
        private SurvivorGroup[] _groups;
        private int _originalVertexEnd;
        private int _originalGroupCountOffset;
        private byte[] _suffix;
        private int _metadataVertexCount;
        private int _metadataTriangleCount;
        private SurvivorGroup[] _metadataGroups;
        private bool[] _groupTextured;
        private uint[] _groupSurfacePointers;
        private bool[] _metadataGroupTextured;
        private uint[] _metadataGroupSurfacePointers;
        private readonly int[] _parentIndices;
        private readonly Matrix4x4[] _bindLocalTransforms;
        private SurvivorAnimationBank? _animationBank;
        private byte[]? _replacementAnimationData;
        public int TriangleCount { get; private set; }
        public byte[] Data => _data;
        public SurvivorTexture Texture { get; private set; }
        public string AnimationPath { get; }
        public bool HasAnimationBank => _replacementAnimationData != null || File.Exists(AnimationPath);
        public bool HasAnimations => _animationBank != null && _animationBank.SelectorCount != 0;
        public int SelectorCount => _animationBank?.SelectorCount ?? 0;

        private SurvivorNab(byte[] data, Vector3[] vertices, Vector3[] normals, Vector2[] uv, SurvivorGroup[] groups,
            bool[] groupTextured, uint[] groupSurfacePointers, int[] parentIndices,
            Matrix4x4[] bindLocalTransforms, int triangleCount, SurvivorTexture texture, string animationPath,
            SurvivorAnimationBank? animationBank, int originalVertexEnd, int originalGroupCountOffset)
        {
            _data = data;
            _vertices = vertices;
            _normals = normals;
            _uv = uv;
            _groups = groups;
            _groupTextured = groupTextured;
            _groupSurfacePointers = groupSurfacePointers;
            _parentIndices = parentIndices;
            _bindLocalTransforms = bindLocalTransforms;
            _animationBank = animationBank;
            TriangleCount = triangleCount;
            Texture = texture;
            AnimationPath = animationPath;
            _originalVertexEnd = originalVertexEnd;
            _originalGroupCountOffset = originalGroupCountOffset;
            _suffix = data.AsSpan(originalVertexEnd).ToArray();
            _metadataVertexCount = vertices.Length;
            _metadataTriangleCount = triangleCount;
            _metadataGroups = (SurvivorGroup[])groups.Clone();
            _metadataGroupTextured = (bool[])groupTextured.Clone();
            _metadataGroupSurfacePointers = (uint[])groupSurfacePointers.Clone();
        }

        public static SurvivorNab FromFile(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            if (data.Length < 16) throw new InvalidDataException("NAB file is too small.");
            int vertexCount = BitConverter.ToInt32(data, 0);
            int triangleCount = BitConverter.ToInt32(data, 4);
            if (vertexCount <= 0 || triangleCount <= 0 || vertexCount != triangleCount * 3)
                throw new InvalidDataException("This is not a supported Survivor PC NAB triangle stream.");
            int vertexEnd = checked(8 + vertexCount * VertexStride);
            var surfaces = new List<(int Offset, int Width, int Height)>();
            int surfaceOffset = vertexEnd;
            int groupCountOffset;
            while (true)
            {
                int surfaceWidth, surfaceHeight, surfaceData;
                if (surfaces.Count == 0)
                {
                    if (surfaceOffset + SurfaceDataOffset > data.Length)
                        throw new InvalidDataException("NAB surface header is truncated.");
                    if (BitConverter.ToInt32(data, surfaceOffset + SurfaceFormatOffset) != 25)
                        throw new InvalidDataException("NAB vertex or embedded texture data is truncated.");
                    surfaceWidth = BitConverter.ToInt32(data, surfaceOffset + SurfaceWidthOffset);
                    surfaceHeight = BitConverter.ToInt32(data, surfaceOffset + SurfaceHeightOffset);
                    surfaceData = surfaceOffset + SurfaceDataOffset;
                }
                else if (TryReadContinuationSurface(data, surfaceOffset, out surfaceWidth, out surfaceHeight, out surfaceData))
                {
                    // Another embedded surface follows the previous pixel block.
                }
                else
                {
                    // No further surface: the mesh group table must begin here.
                    groupCountOffset = surfaceOffset;
                    break;
                }
                if (surfaceWidth <= 0 || surfaceWidth > 2048 || surfaceHeight <= 0 || surfaceHeight > 2048 ||
                    (long)surfaceData + surfaceWidth * surfaceHeight * 2 > data.Length)
                    throw new InvalidDataException("NAB vertex or embedded texture data is truncated.");
                surfaces.Add((surfaceData, surfaceWidth, surfaceHeight));
                groupCountOffset = checked(surfaceData + surfaceWidth * surfaceHeight * 2);
                if (IsGroupTable(data, groupCountOffset, triangleCount)) break;
                surfaceOffset = groupCountOffset;
            }
            int textureWidth = surfaces[0].Width;
            int textureHeight = surfaces[0].Height;

            var vertices = new Vector3[vertexCount];
            var normals = new Vector3[vertexCount];
            var uv = new Vector2[vertexCount];
            for (int i = 0; i < vertexCount; i++)
            {
                int o = 8 + i * VertexStride;
                float x = BitConverter.ToSingle(data, o);
                float y = BitConverter.ToSingle(data, o + 4);
                float z = BitConverter.ToSingle(data, o + 8);
                float u = BitConverter.ToSingle(data, o + 28);
                float v = BitConverter.ToSingle(data, o + 32);
                if (!float.IsFinite(x) || !float.IsFinite(y) || !float.IsFinite(z) || !float.IsFinite(u) || !float.IsFinite(v))
                    throw new InvalidDataException($"Invalid NAB vertex {i}.");
                vertices[i] = new Vector3(x, y, z);
                normals[i] = new Vector3(BitConverter.ToSingle(data, o + 12), BitConverter.ToSingle(data, o + 16), BitConverter.ToSingle(data, o + 20));
                uv[i] = new Vector2(u * (textureWidth - 1), v * (textureHeight - 1));
            }

            int groupCount = BitConverter.ToInt32(data, groupCountOffset);
            if (groupCount <= 0 || groupCount > 256)
                throw new InvalidDataException("NAB mesh group table was not found.");
            int groupTable = groupCountOffset + 4;
            if (groupTable + groupCount * 32 > data.Length)
                throw new InvalidDataException("NAB mesh group table is truncated.");

            uint minimumNodePointer = uint.MaxValue;
            var rawGroups = new (int Start, int Count, uint NodePointer, byte TexturePage)[groupCount];
            var groupTextured = new bool[groupCount];
            var groupSurfacePointers = new uint[groupCount];
            var surfacePages = new Dictionary<uint, byte>();
            int expectedTriangle = 0;
            int groupRecord = groupTable;
            for (int i = 0; i < groupCount; i++)
            {
                uint surfacePointer = BitConverter.ToUInt32(data, groupRecord);
                int start = BitConverter.ToInt32(data, groupRecord + 8);
                int count = BitConverter.ToInt32(data, groupRecord + 12);
                uint nodePointer = BitConverter.ToUInt32(data, groupRecord + 16);
                byte texturePage = 0;
                if (surfacePointer != 0)
                {
                    if (!surfacePages.TryGetValue(surfacePointer, out texturePage))
                    {
                        texturePage = checked((byte)surfacePages.Count);
                        surfacePages.Add(surfacePointer, texturePage);
                    }
                }
                if (start != expectedTriangle || count <= 0 || start + count > triangleCount)
                    throw new InvalidDataException($"Invalid NAB mesh group {i}.");
                if ((uint)texturePage >= (uint)surfaces.Count)
                    throw new InvalidDataException($"Invalid NAB texture page for mesh group {i}.");
                expectedTriangle += count;
                minimumNodePointer = Math.Min(minimumNodePointer, nodePointer);
                rawGroups[i] = (start, count, nodePointer, texturePage);
                groupTextured[i] = surfacePointer != 0;
                groupSurfacePointers[i] = surfacePointer;
                // Textured group records are 32 bytes; untextured ones omit the four texture words.
                groupRecord += surfacePointer != 0 ? 32 : 28;
            }
            if (expectedTriangle != triangleCount)
                throw new InvalidDataException("NAB mesh groups do not cover every triangle.");

            int groupTableEnd = groupRecord;
            uint rootNodePointer = FindRootNodePointer(data, groupTableEnd, minimumNodePointer);
            uint maximumNodePointer = rawGroups.Max(x => x.NodePointer);
            int minimumNodeCount = checked((int)((maximumNodePointer - rootNodePointer) / 0x104) + 1);
            int nodeCount = FindNodeCount(data, rootNodePointer, minimumNodeCount, groupTableEnd);
            rootNodePointer = checked(rootNodePointer - (uint)((nodeCount - minimumNodeCount) * 0x104));
            int rootNodeOffset = checked(data.Length - nodeCount * 0x108);
            if (rootNodeOffset < 0) throw new InvalidDataException("NAB node table is truncated.");
            var nodeTransforms = new Matrix4x4[nodeCount];
            var bindLocalTransforms = new Matrix4x4[nodeCount];
            var parentIndices = new int[nodeCount];
            for (int i = 0; i < nodeCount; i++)
            {
                int nodeOffset = checked(rootNodeOffset + i * 0x108);
                Matrix4x4 rotation = ReadMatrix(data, nodeOffset + 0x40);
                Matrix4x4 translation = ReadMatrix(data, nodeOffset + 0xC0);
                bindLocalTransforms[i] = rotation * translation;
                nodeTransforms[i] = bindLocalTransforms[i];
                uint parentPointer = BitConverter.ToUInt32(data, nodeOffset + 0x100);
                parentIndices[i] = parentPointer >= rootNodePointer && (parentPointer - rootNodePointer) % 0x104 == 0
                    ? checked((int)((parentPointer - rootNodePointer) / 0x104))
                    : -1;
            }
            for (int i = 0; i < nodeCount; i++)
            {
                int parent = parentIndices[i];
                if (parent >= 0 && parent < i)
                    nodeTransforms[i] *= nodeTransforms[parent];
            }
            var groups = new SurvivorGroup[groupCount];
            for (int i = 0; i < groupCount; i++)
            {
                uint delta = rawGroups[i].NodePointer - rootNodePointer;
                if (delta % 0x104 != 0) throw new InvalidDataException($"Invalid NAB node pointer for group {i}.");
                int nodeIndex = checked((int)(delta / 0x104));
                if (nodeIndex < 0 || nodeIndex >= nodeCount)
                    throw new InvalidDataException($"Mesh group {i} refers to node {nodeIndex} outside the node table.");
                groups[i] = new SurvivorGroup(rawGroups[i].Start, rawGroups[i].Count, rawGroups[i].TexturePage, nodeIndex, nodeTransforms[nodeIndex]);
            }
            string animationPath = Path.ChangeExtension(path, ".NAC");
            SurvivorAnimationBank? animationBank = File.Exists(animationPath)
                ? SurvivorAnimationBank.TryLoad(data, animationPath, rootNodeOffset, nodeCount, rootNodePointer)
                : null;
            return new SurvivorNab(data, vertices, normals, uv, groups, groupTextured, groupSurfacePointers,
                parentIndices, bindLocalTransforms, triangleCount,
                new SurvivorTexture(data, surfaces), animationPath, animationBank, vertexEnd, groupCountOffset);
        }

        // Reads the header of an embedded surface that follows the previous pixel block. Most dumps
        // place [size][format][width][height] straight after the pixels, but some reserve a gap in
        // which the format word sits at +356 (the historical continuation layout).
        private static bool TryReadContinuationSurface(byte[] data, int offset, out int width, out int height, out int dataOffset)
        {
            width = height = dataOffset = 0;
            if (offset <= data.Length - 16 && BitConverter.ToInt32(data, offset + 4) == 25)
            {
                int size = BitConverter.ToInt32(data, offset);
                int immediateWidth = BitConverter.ToInt32(data, offset + 8);
                int immediateHeight = BitConverter.ToInt32(data, offset + 12);
                if (immediateWidth > 0 && immediateWidth <= 2048 && immediateHeight > 0 && immediateHeight <= 2048 &&
                    size == immediateWidth * immediateHeight * 2 && (long)offset + 16 + size <= data.Length)
                {
                    width = immediateWidth;
                    height = immediateHeight;
                    dataOffset = offset + 16;
                    return true;
                }
            }
            const int continuationAdjustment = -4;
            if (offset > data.Length - (SurfaceDataOffset + continuationAdjustment)) return false;
            if (BitConverter.ToInt32(data, offset + SurfaceFormatOffset + continuationAdjustment) != 25) return false;
            width = BitConverter.ToInt32(data, offset + SurfaceWidthOffset + continuationAdjustment);
            height = BitConverter.ToInt32(data, offset + SurfaceHeightOffset + continuationAdjustment);
            dataOffset = offset + SurfaceDataOffset + continuationAdjustment;
            return true;
        }

        private static bool IsGroupTable(byte[] data, int offset, int triangleCount)
        {
            if (offset < 0 || offset + 4 > data.Length) return false;
            int count = BitConverter.ToInt32(data, offset);
            if (count <= 0 || count > 256 || offset + 4 + count * 32 > data.Length) return false;
            int expected = 0;
            int record = offset + 4;
            for (int i = 0; i < count; i++)
            {
                // Textured group records are 32 bytes; untextured ones omit the four texture words.
                uint surface = BitConverter.ToUInt32(data, record);
                int start = BitConverter.ToInt32(data, record + 8);
                int length = BitConverter.ToInt32(data, record + 12);
                if (start != expected || length <= 0 || start + length > triangleCount) return false;
                expected += length;
                record += surface != 0 ? 32 : 28;
            }
            return expected == triangleCount;
        }

        private static uint FindRootNodePointer(byte[] data, int searchStart, uint lowestReferencedPointer)
        {
            // Build the pointer set once instead of rescanning the whole tail
            // for every candidate. The naive rescan is O(candidates * fileSize),
            // which is fine in Release but looks like a hang under the VS
            // debugger (unoptimized BitConverter calls + debugger overhead).
            var present = new HashSet<uint>();
            for (int o = searchStart; o <= data.Length - 4; o += 4)
                present.Add(BitConverter.ToUInt32(data, o));
            uint pointer = lowestReferencedPointer;
            while (pointer >= 0x104)
            {
                uint candidate = pointer - 0x104;
                if (!present.Contains(candidate)) break;
                pointer = candidate;
            }
            return pointer;
        }

        // The animation selector (Q) table ends a fixed 0x1C bytes before the node table. Each record
        // has a 0x60-byte header followed by one 8-byte pair per selector, so the on-disk stride is
        // 0x60 + selectorCount * 8 (0x1B0 for the 42-selector zombie banks, 0x110/0x118 for Mr. X).
        // Deriving the start from that gap is important: scanning backwards for a header that merely
        // "looks right" also accepts qCount - 1 records, which shifts the node table by one 0x108
        // record and scrambles every group's bind transform and animation track.
        private const int QTableGap = 0x1C;
        private const int QTableHeaderSize = 0x60;
        private const int QTableSelectorPairSize = 8;

        private static bool TryFindQTable(byte[] data, int rootNodeOffset, int qCount, int minStart,
            out int qStart, out int stride, out int selectorCount)
        {
            qStart = stride = selectorCount = 0;
            if (qCount <= 0 || rootNodeOffset <= QTableGap) return false;
            for (int selectors = 1; selectors <= 256; selectors++)
            {
                int recordStride = QTableHeaderSize + selectors * QTableSelectorPairSize;
                int candidate = rootNodeOffset - QTableGap - qCount * recordStride;
                if (candidate < minStart || candidate + QTableHeaderSize > data.Length) continue;
                if (BitConverter.ToInt32(data, candidate + 0x0C) != selectors) continue;
                bool valid = true;
                for (int q = 0; q < qCount; q++)
                {
                    int header = candidate + q * recordStride;
                    if (header + QTableHeaderSize > data.Length ||
                        BitConverter.ToInt32(data, header) != 4 ||
                        BitConverter.ToInt32(data, header + 0x0C) != selectors)
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid)
                {
                    qStart = candidate;
                    stride = recordStride;
                    selectorCount = selectors;
                    return true;
                }
            }
            return false;
        }

        private static int FindNodeCount(byte[] data, uint rootNodePointer, int minimum, int contentEnd)
        {
            for (int count = minimum; count <= 256; count++)
            {
                int rootOffset = data.Length - count * 0x108;
                if (TryFindQTable(data, rootOffset, count - 1, contentEnd, out _, out _, out _)) return count;
            }
            return minimum;
        }

        private static Matrix4x4 ReadMatrix(byte[] data, int offset)
        {
            if (offset < 0 || offset + 64 > data.Length) throw new InvalidDataException("NAB node matrix is truncated.");
            float F(int i) => BitConverter.ToSingle(data, offset + i * 4);
            return new Matrix4x4(F(0), F(1), F(2), F(3), F(4), F(5), F(6), F(7),
                F(8), F(9), F(10), F(11), F(12), F(13), F(14), F(15));
        }

        public void Save(string path) => File.WriteAllBytes(path, _data);

        public void SaveAnimationBank(string path)
        {
            byte[] bytes = _replacementAnimationData ?? File.ReadAllBytes(AnimationPath);
            File.WriteAllBytes(path, bytes);
        }

        public void ValidateAnimationBankCompatibility(SurvivorNab source)
        {
            if (!HasAnimations || !source.HasAnimations || source.NodeCount != NodeCount || source.SelectorCount != SelectorCount ||
                !_parentIndices.SequenceEqual(source._parentIndices))
                throw new InvalidDataException("The source and target must have readable animation banks with matching node hierarchies and selector counts.");
            int qCount = NodeCount - 1;
            int targetRoot = _data.Length - NodeCount * 0x108;
            int sourceRoot = source._data.Length - source.NodeCount * 0x108;
            if (!TryFindQTable(_data, targetRoot, qCount, 0, out int targetQ, out int stride, out int selectors) ||
                !TryFindQTable(source._data, sourceRoot, qCount, 0, out int sourceQ, out _, out int sourceSelectors) ||
                selectors != SelectorCount || sourceSelectors != SelectorCount)
                throw new InvalidDataException("The NAB selector table is truncated.");
            for (int node = 0; node < qCount; node++)
                for (int selector = 0; selector < SelectorCount; selector++)
                {
                    int offset = node * stride + 0x60 + selector * 8 + 4;
                    if (BitConverter.ToInt32(_data, targetQ + offset) != BitConverter.ToInt32(source._data, sourceQ + offset))
                        throw new InvalidDataException($"The NAC command mapping differs for node {node + 1}, selector {selector}; this bank requires retargeting.");
                }
        }

        public void ReplaceAnimationBank(SurvivorNab source)
        {
            ValidateAnimationBankCompatibility(source);
            byte[] data = source._replacementAnimationData ?? File.ReadAllBytes(source.AnimationPath);
            _replacementAnimationData = (byte[])data.Clone();
            _animationBank = source._animationBank;
        }

        public void CommitTextureEdits()
        {
            int vertexEnd = checked(8 + _vertices.Length * VertexStride);
            _suffix = _data.AsSpan(vertexEnd).ToArray();
        }

        // The embedded surface stores its own size in the NAB header, so a single
        // surface takes the replacement image at its own dimensions instead of
        // being resampled back onto the old atlas. UVs are stored normalized, so
        // the cached pixel-space UVs follow the new size and the file stays as-is.
        // Multi-surface atlases keep their layout (the extra surfaces and their
        // pointers live in the file), so those images are fitted to the atlas.
        public void ReplaceTexture(Bitmap bitmap)
        {
            if (Texture.SurfaceCount != 1 || (bitmap.Width == Texture.Width && bitmap.Height == Texture.Height))
            {
                Texture.Replace(bitmap, _data);
                CommitTextureEdits();
                return;
            }
            // The NAB reader accepts at most 2048 pixels per side.
            if (bitmap.Width > 2048 || bitmap.Height > 2048)
                throw new InvalidDataException("NAB embedded textures are limited to 2048 pixels per side.");
            int oldWidth = Texture.Width, oldHeight = Texture.Height;
            ReplaceSingleSurface(EncodeSurface(bitmap), bitmap.Width, bitmap.Height);
            float scaleX = (bitmap.Width - 1) / (float)Math.Max(1, oldWidth - 1);
            float scaleY = (bitmap.Height - 1) / (float)Math.Max(1, oldHeight - 1);
            for (int i = 0; i < _uv.Length; i++)
                _uv[i] = new Vector2(_uv[i].X * scaleX, _uv[i].Y * scaleY);
        }

        private static byte[] EncodeSurface(Bitmap bitmap)
        {
            byte[] image = new byte[checked(bitmap.Width * bitmap.Height * 2)];
            for (int y = 0; y < bitmap.Height; y++)
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color color = bitmap.GetPixel(x, y);
                // Bit 15 is the alpha/opaque flag the game uses (see GetPixel).
                ushort value = (ushort)((color.A != 0 ? 0x8000 : 0) | ((color.R * 31 / 255) << 10) | ((color.G * 31 / 255) << 5) | (color.B * 31 / 255));
                int offset = (y * bitmap.Width + x) * 2;
                image[offset] = (byte)value;
                image[offset + 1] = (byte)(value >> 8);
            }
            return image;
        }

        // Scales mesh objects around their own joint origin, matching an object-mode
        // scale in Blender; normals and UVs are unaffected by a uniform scale.
        public void ScaleParts(float factor, int selectedGroup)
        {
            if (!float.IsFinite(factor) || factor <= 0)
                throw new InvalidDataException("The scale factor must be a positive number.");
            if (selectedGroup >= _groups.Length)
                throw new InvalidDataException("The selected mesh part no longer exists.");
            for (int group = 0; group < _groups.Length; group++)
            {
                if (selectedGroup >= 0 && group != selectedGroup) continue;
                int first = _groups[group].TriangleStart * 3;
                int count = _groups[group].TriangleCount * 3;
                for (int i = first; i < first + count; i++)
                    _vertices[i] *= factor;
            }
            _data = SerializeMesh();
        }

        // Object-mode style UV fix: OBJ UVs are normalized to the source atlas, so a
        // target atlas of a different size needs a scale, and usually an offset.
        public void AdjustGroupUvs(int groupIndex, float scaleU, float scaleV, float offsetU, float offsetV)
        {
            if ((uint)groupIndex >= (uint)_groups.Length)
                throw new InvalidDataException("The selected mesh part no longer exists.");
            if (!float.IsFinite(scaleU) || !float.IsFinite(scaleV) || scaleU <= 0 || scaleV <= 0)
                throw new InvalidDataException("The UV scale must be a positive number.");
            if (!float.IsFinite(offsetU) || !float.IsFinite(offsetV))
                throw new InvalidDataException("The UV offset must be a finite number.");
            SurvivorGroup group = _groups[groupIndex];
            int first = group.TriangleStart * 3;
            int count = group.TriangleCount * 3;
            for (int i = first; i < first + count && i < _uv.Length; i++)
                _uv[i] = new Vector2(_uv[i].X * scaleU + offsetU, _uv[i].Y * scaleV + offsetV);
            _data = SerializeMesh();
        }

        // Merges vertices that sit within `weldDistance` of each other and rebuilds
        // the per-vertex normals as the average of the adjacent face normals,
        // oriented to point outside the model. The raw triangle-stream layout is
        // preserved (vertex count is unchanged) so the NAB can be re-serialized and
        // saved as-is. Surfaces that were unwelded with broken normals shade
        // smoothly afterwards.
        public void WeldAndRecalculateNormalsOutside(float weldDistance)
        {
            int n = _vertices.Length;
            if (n == 0) return;
            float sq = weldDistance * weldDistance;
            var parent = new int[n];
            for (int i = 0; i < n; i++) parent[i] = i;
            int Find(int x)
            {
                while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; }
                return x;
            }
            void Union(int a, int b)
            {
                a = Find(a); b = Find(b);
                if (a != b) parent[b] = a;
            }
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (Vector3.DistanceSquared(_vertices[i], _vertices[j]) <= sq)
                        Union(i, j);

            // Centre of the model, used to decide which way is "outside".
            Vector3 center = Vector3.Zero;
            for (int i = 0; i < n; i++) center += _vertices[i];
            center /= n;

            // Group vertex indices by welded root.
            var clusters = new Dictionary<int, List<int>>(n);
            for (int i = 0; i < n; i++)
            {
                int r = Find(i);
                if (!clusters.TryGetValue(r, out var list)) { list = new List<int>(); clusters[r] = list; }
                list.Add(i);
            }

            var newNormals = new Vector3[n];
            foreach (var cluster in clusters.Values)
            {
                // Position of this welded vertex (average of members).
                Vector3 pos = Vector3.Zero;
                foreach (int i in cluster) pos += _vertices[i];
                pos /= cluster.Count;

                // Sum of the outward-oriented face normals of every triangle touching this vertex.
                Vector3 normalSum = Vector3.Zero;
                foreach (int vi in cluster)
                {
                    int tri = vi / 3;
                    int a = tri * 3, b = a + 1, c = a + 2;
                    Vector3 face = Vector3.Cross(_vertices[b] - _vertices[a], _vertices[c] - _vertices[a]);
                    if (face.LengthSquared() <= 1e-12f) continue;
                    face = Vector3.Normalize(face);
                    Vector3 centroid = (_vertices[a] + _vertices[b] + _vertices[c]) / 3f;
                    // Orient this face normal away from the model centre.
                    if (Vector3.Dot(face, centroid - center) < 0f) face = -face;
                    normalSum += face;
                }
                if (normalSum.LengthSquared() <= 1e-12f) normalSum = Vector3.UnitY;
                else normalSum = Vector3.Normalize(normalSum);
                // Final "outside" check for the averaged normal itself.
                if (Vector3.Dot(normalSum, pos - center) < 0f) normalSum = -normalSum;

                foreach (int i in cluster) newNormals[i] = normalSum;
            }
            _normals = newNormals;
        }

        public void ExportObj(string path, int selectedGroup)
        {
            using var writer = new StreamWriter(path, false, new UTF8Encoding(false));
            writer.WriteLine("# Survivor mesh: local bone-space coordinates, one object per group");
            int index = 1;
            IEnumerable<int> groups = selectedGroup >= 0 ? new[] { selectedGroup } : Enumerable.Range(0, _groups.Length);
            foreach (int groupIndex in groups)
            {
                SurvivorGroup group = _groups[groupIndex];
                writer.WriteLine($"o part_{groupIndex:D2}");
                int first = group.TriangleStart * 3, count = group.TriangleCount * 3;
                for (int i = first; i < first + count; i++)
                {
                    Vector3 p = _vertices[i];
                    writer.WriteLine(FormattableString.Invariant($"v {p.X / 1000f:R} {p.Y / 1000f:R} {p.Z / 1000f:R}"));
                }
                for (int i = first; i < first + count; i++)
                {
                    Vector3 n = _normals[i];
                    writer.WriteLine(FormattableString.Invariant($"vn {n.X:R} {n.Y:R} {n.Z:R}"));
                }
                for (int i = first; i < first + count; i++)
                {
                    Vector2 uv = _uv[i];
                    float u = (uv.X + group.TexturePage * 128f) / Texture.Width;
                    float v = 1f - uv.Y / Texture.Height;
                    writer.WriteLine(FormattableString.Invariant($"vt {u:R} {v:R}"));
                }
                for (int i = 0; i < count; i += 3)
                    writer.WriteLine($"f {index + i}/{index + i}/{index + i} {index + i + 1}/{index + i + 1}/{index + i + 1} {index + i + 2}/{index + i + 2}/{index + i + 2}");
                index += count;
            }
        }

        public Md2 ToMd2(int selectedGroup = -1)
        {
            var builder = new Md2.Builder();
            IEnumerable<int> indices = selectedGroup >= 0 ? new[] { selectedGroup } : Enumerable.Range(0, _groups.Length);
            foreach (int groupIndex in indices)
            {
                SurvivorGroup group = _groups[groupIndex];
                var part = new Md2.Builder.Part();
                int first = group.TriangleStart * 3;
                for (int triangle = 0; triangle < group.TriangleCount; triangle++)
                {
                    int source = first + triangle * 3;
                    if (part.Positions.Count > 252) throw new InvalidDataException($"Survivor part {groupIndex} exceeds the MD2 8-bit vertex limit.");
                    byte baseIndex = (byte)part.Positions.Count;
                    for (int corner = 0; corner < 3; corner++)
                    {
                        Vector3 p = _vertices[source + corner];
                        Vector3 n = _normals[source + corner];
                        part.Positions.Add(new Md2.Vector(ToShort(p.X), ToShort(p.Y), ToShort(p.Z)));
                        Vector3 unitNormal = n.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(n);
                        part.Normals.Add(new Md2.Vector(ToShort(unitNormal.X * 4096), ToShort(unitNormal.Y * 4096), ToShort(unitNormal.Z * 4096)));
                    }
                    Vector2 a = _uv[source], b = _uv[source + 1], c = _uv[source + 2];
                    part.Triangles.Add(new Md2.Triangle
                    {
                        v0 = baseIndex, v1 = (byte)(baseIndex + 1), v2 = (byte)(baseIndex + 2),
                        tu0 = ToByte(a.X), tv0 = ToByte(a.Y), tu1 = ToByte(b.X), tv1 = ToByte(b.Y),
                        tu2 = ToByte(c.X), tv2 = ToByte(c.Y), page = group.TexturePage, visible = 120
                    });
                }
                builder.Parts.Add(part);
            }
            return builder.ToMesh();
        }

        public Md1 ToMd1(int selectedGroup = -1)
        {
            var builder = new Md1.Builder();
            IEnumerable<int> indices = selectedGroup >= 0 ? new[] { selectedGroup } : Enumerable.Range(0, _groups.Length);
            foreach (int groupIndex in indices)
            {
                SurvivorGroup group = _groups[groupIndex];
                var part = new Md1.Builder.Part();
                int first = group.TriangleStart * 3;
                for (int triangle = 0; triangle < group.TriangleCount; triangle++)
                {
                    int source = first + triangle * 3;
                    byte baseIndex = (byte)part.Positions.Count;
                    for (int corner = 0; corner < 3; corner++)
                    {
                        Vector3 p = _vertices[source + corner];
                        Vector3 n = _normals[source + corner];
                        part.Positions.Add(new Md1.Vector(ToShort(p.X), ToShort(p.Y), ToShort(p.Z)));
                        part.Normals.Add(new Md1.Vector(ToShort(n.X), ToShort(n.Y), ToShort(n.Z)));
                    }
                    Vector2 a = _uv[source], b = _uv[source + 1], c = _uv[source + 2];
                    part.Triangles.Add(new Md1.Triangle
                    {
                        v0 = baseIndex, v1 = (byte)(baseIndex + 1), v2 = (byte)(baseIndex + 2),
                        n0 = baseIndex, n1 = (byte)(baseIndex + 1), n2 = (byte)(baseIndex + 2)
                    });
                    part.TriangleTextures.Add(new Md1.TriangleTexture
                    {
                        u0 = ToByte(a.X), v0 = ToByte(a.Y),
                        u1 = ToByte(b.X), v1 = ToByte(b.Y),
                        u2 = ToByte(c.X), v2 = ToByte(c.Y),
                        page = group.TexturePage, clutId = (ushort)(0x7800 | group.TexturePage * 0x40)
                    });
                }
                builder.Parts.Add(part);
            }
            return builder.ToMesh();
        }

        public void ReplaceWith(SurvivorNab incoming, int selectedGroup)
        {
            if (selectedGroup < 0)
            {
                ApplyParts(incoming.GetParts().ToArray());
                return;
            }
            SurvivorPart[] parts = GetParts().ToArray();
            SurvivorPart replacement = incoming.GetParts().FirstOrDefault()
                ?? throw new InvalidDataException("The incoming NAB contains no mesh groups.");
            parts[selectedGroup] = replacement with { NodeIndex = parts[selectedGroup].NodeIndex, TexturePage = parts[selectedGroup].TexturePage };
            ApplyParts(parts);
        }

        public void ReplaceFromObj(string path, int selectedGroup, int sourceTextureWidth = 0, int sourceTextureHeight = 0)
        {
            var obj = new WavefrontObjFile(path);
            SurvivorPart[] target = GetParts().ToArray();
            // The OBJ's u/v are normalized to the atlas the mesh was exported against,
            // which is not necessarily this mesh's atlas (a port from another game
            // usually comes with a differently sized texture).
            int sourceWidth = sourceTextureWidth > 0 ? sourceTextureWidth : Texture.Width;
            int sourceHeight = sourceTextureHeight > 0 ? sourceTextureHeight : Texture.Height;
            if (selectedGroup >= 0 && obj.Objects.Count != 1)
                throw new InvalidDataException("A selected-part replacement must contain exactly one OBJ object.");
            if (selectedGroup < 0 && obj.Objects.Count != target.Length)
                throw new InvalidDataException($"Expected {target.Length} OBJ objects, one per Survivor mesh part; found {obj.Objects.Count}.");
            for (int objectIndex = 0; objectIndex < obj.Objects.Count; objectIndex++)
            {
                int targetIndex = selectedGroup >= 0 ? selectedGroup : objectIndex;
                SurvivorPart original = target[targetIndex];
                var vertices = new List<Vector3>();
                var normals = new List<Vector3>();
                var uv = new List<Vector2>();
                void Add(WavefrontObjFile.FaceVertex face)
                {
                    if ((uint)face.Vertex >= (uint)obj.Vertices.Count || (uint)face.Texture >= (uint)obj.TextureCoordinates.Count ||
                        (uint)face.Normal >= (uint)obj.Normals.Count)
                        throw new InvalidDataException($"OBJ part {objectIndex} has an invalid vertex, UV, or normal index.");
                    var p = obj.Vertices[face.Vertex];
                    var n = obj.Normals[face.Normal];
                    var t = obj.TextureCoordinates[face.Texture];
                    var position = new Vector3((float)p.x * 1000, (float)p.y * 1000, (float)p.z * 1000);
                    var normal = new Vector3((float)n.x, (float)n.y, (float)n.z);
                    var texture = new Vector2((float)t.u * sourceWidth - original.TexturePage * 128f, (float)(1 - t.v) * sourceHeight);
                    if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
                        !float.IsFinite(normal.X) || !float.IsFinite(normal.Y) || !float.IsFinite(normal.Z) ||
                        !float.IsFinite(texture.X) || !float.IsFinite(texture.Y))
                        throw new InvalidDataException($"OBJ part {objectIndex} contains non-finite data.");
                    vertices.Add(position); normals.Add(normal); uv.Add(texture);
                }
                void AddTriangle(WavefrontObjFile.FaceVertex a, WavefrontObjFile.FaceVertex b, WavefrontObjFile.FaceVertex c)
                {
                    int first = vertices.Count;
                    Add(a); Add(b); Add(c);
                    Vector3 face = Vector3.Cross(vertices[first + 1] - vertices[first], vertices[first + 2] - vertices[first]);
                    Vector3 supplied = normals[first] + normals[first + 1] + normals[first + 2];
                    // Some older Tool Hazard OBJ exports reversed the face order while retaining outward
                    // normals. Survivor culls by winding, so make the geometric face agree with the supplied
                    // normals instead of assuming that every OBJ producer uses one historical convention.
                    if (face.LengthSquared() > 1e-12f && supplied.LengthSquared() > 1e-12f && Vector3.Dot(face, supplied) < 0f)
                    {
                        (vertices[first + 1], vertices[first + 2]) = (vertices[first + 2], vertices[first + 1]);
                        (normals[first + 1], normals[first + 2]) = (normals[first + 2], normals[first + 1]);
                        (uv[first + 1], uv[first + 2]) = (uv[first + 2], uv[first + 1]);
                    }
                }
                foreach (var triangle in obj.Objects[objectIndex].Triangles)
                    AddTriangle(triangle.a, triangle.b, triangle.c);
                foreach (var quad in obj.Objects[objectIndex].Quads)
                {
                    AddTriangle(quad.a, quad.b, quad.c);
                    AddTriangle(quad.a, quad.c, quad.d);
                }
                // Blender and several older conversion paths can export a consistently inside-out
                // object: its normals and winding agree with each other, so the per-triangle check
                // above cannot detect it. Survivor then culls the outside and lights the inside.
                // Judge the object as a whole around its local centre; when the majority points in,
                // flip both normals and winding while preserving every triangle, UV and vertex.
                if (vertices.Count != 0)
                {
                    Vector3 center = Vector3.Zero;
                    foreach (Vector3 position in vertices) center += position;
                    center /= vertices.Count;
                    double outwardScore = 0;
                    for (int i = 0; i < vertices.Count; i++)
                        outwardScore += Vector3.Dot(normals[i], vertices[i] - center);
                    if (outwardScore < 0)
                    {
                        for (int i = 0; i < normals.Count; i++) normals[i] = -normals[i];
                        for (int first = 0; first + 2 < vertices.Count; first += 3)
                        {
                            (vertices[first + 1], vertices[first + 2]) = (vertices[first + 2], vertices[first + 1]);
                            (normals[first + 1], normals[first + 2]) = (normals[first + 2], normals[first + 1]);
                            (uv[first + 1], uv[first + 2]) = (uv[first + 2], uv[first + 1]);
                        }
                    }
                }
                target[targetIndex] = new SurvivorPart(vertices.ToArray(), normals.ToArray(), uv.ToArray(),
                    original.TexturePage, original.NodeIndex, true);
            }
            ApplyParts(target);
        }

        public void ReplaceFromClassic(IModelMesh incoming, Emr? skeleton, int selectedGroup)
        {
            var converter = new MeshConverter();
            Md2 md2 = (Md2)converter.ConvertMesh(incoming, BioVersion.Biohazard3, remap: false);
            Matrix4x4[] sourceTransforms = BuildPartTransforms(skeleton, md2.NumParts, 0);
            SurvivorPart[] source = ReadMd2Parts(md2, sourceTransforms);
            // Classic enemy meshes can append detached/damaged variants after the
            // animated skeleton parts. They are not candidate limbs for retargeting.
            if (skeleton != null)
                source = source.Take(Math.Min(skeleton.NumParts, source.Length)).ToArray();
            ReplaceFromParts(source, selectedGroup);
        }

        // Fits pre-converted parts (classic meshes, HMD blocks, ...) onto the NAB.
        public void ReplaceFromParts(SurvivorPart[] source, int selectedGroup)
        {
            source = source.Where(part => part.Vertices.Length != 0).ToArray();
            if (source.Length == 0) throw new InvalidDataException("The incoming mesh has no parts.");
            SurvivorPart[] target = GetParts().ToArray();
            if (selectedGroup >= 0)
            {
                target[selectedGroup] = FitPartToTarget(source[0], target[selectedGroup]);
                ApplyParts(target);
                return;
            }
            ApplyMappedClassicParts(source, target);
        }

        // Converts decoded HMD render parts into the per-corner triangle streams the
        // NAB writer uses. The part matcher fits each block onto a Survivor group and
        // keeps that group's texture page, so source pages are not carried over.
        public static SurvivorPart[] FromHmd(SurvivorHmd hmd)
        {
            // Geometry only - probing sibling TIM/RSD files for texture pages is
            // both unreliable and unnecessary for a mesh import.
            List<RenderPart> renderParts = hmd.CreateRenderParts();
            var result = new List<SurvivorPart>();
            foreach (RenderPart part in renderParts)
            {
                var vertices = new List<Vector3>();
                var normals = new List<Vector3>();
                var uv = new List<Vector2>();
                foreach (RenderFace face in part.Faces)
                {
                    if (face.Indices.Length != 3 || face.UV.Length != 3) continue;
                    if (face.Indices.Any(i => (uint)i >= (uint)part.Vertices.Length)) continue;
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int index = face.Indices[corner];
                        Vector3 normal = part.Normals[index];
                        vertices.Add(part.Vertices[index]);
                        normals.Add(normal.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(normal));
                        uv.Add(face.UV[corner]);
                    }
                }
                if (vertices.Count != 0) result.Add(new SurvivorPart(vertices.ToArray(), normals.ToArray(), uv.ToArray(), 0, 0));
            }
            if (result.Count == 0) throw new InvalidDataException("The HMD contains no importable mesh parts.");
            // Body-part assignment is exponential in the source part count, so a
            // scene HMD with many tiny props would otherwise be unusable here.
            if (result.Count > 20)
                result = result.OrderByDescending(p => p.Vertices.Length).Take(20).ToList();
            return result.ToArray();
        }

        private SurvivorPart[] MapClassicParts(SurvivorPart[] source, SurvivorPart[] target)
        {
            // Some NABs contain placeholder groups consisting solely of degenerate
            // triangles. Keep those groups intact rather than assigning a body part.
            int[] activeIndices = Enumerable.Range(0, target.Length).Where(i => HasVisibleTriangles(target[i])).ToArray();
            SurvivorPart[] active = activeIndices.Select(i => target[i]).ToArray();
            if (active.Length == 0) throw new InvalidDataException("The Survivor target contains no non-degenerate mesh parts.");
            Vector3[] targetGlobalVertices = active.SelectMany(x =>
            {
                Matrix4x4 global = GetBindGlobal(x.NodeIndex);
                return x.Vertices.Select(v => Vector3.Transform(v, global));
            }).ToArray();

            // Classic and Survivor models do not share an axis convention or a mesh
            // part order.  Try every orthogonal axis/sign mapping, and for each one
            // solve a unique minimum-cost body-part assignment.  This preserves a
            // stable anatomical mapping instead of stacking unrelated numbered parts.
            (int[] map, int permutation, int signs) = FindPartMapping(source, active);
            Vector3[] orientedVertices = source.SelectMany(p => p.Vertices.Select(v => Orient(v, permutation, signs))).ToArray();
            Vector3 sourceCenter = Average(orientedVertices);
            Vector3 targetCenter = Average(targetGlobalVertices);
            float scale = GetHeight(targetGlobalVertices) / GetHeight(orientedVertices);
            for (int t = 0; t < active.Length; t++)
                target[activeIndices[t]] = FitPartToTarget(source[map[t]], active[t], sourceCenter, targetCenter, scale, permutation, signs);
            return target;
        }

        private static bool HasVisibleTriangles(SurvivorPart part)
        {
            for (int i = 0; i + 2 < part.Vertices.Length; i += 3)
                if (Vector3.Cross(part.Vertices[i + 1] - part.Vertices[i], part.Vertices[i + 2] - part.Vertices[i]).LengthSquared() > 0.000001f)
                    return true;
            return false;
        }

        private void ApplyMappedClassicParts(SurvivorPart[] source, SurvivorPart[] target)
        {
            ApplyParts(MapClassicParts(source, target));
        }

        public void ReplaceFromRe2WithTexture(Md1 mesh, Emr? skeleton, TimFile tim)
        {
            if (Texture.SurfaceCount != 1 || _groups.Any(g => g.TexturePage != 0))
                throw new InvalidDataException("Automatic RE2 texture conversion currently requires a single-surface Survivor model.");
            int partCount = Math.Min(mesh.NumParts, skeleton?.NumParts ?? mesh.NumParts);
            Matrix4x4[] transforms = BuildPartTransforms(skeleton, mesh.NumParts, 0);
            var tiles = new List<(int Page, int Clut)>();
            var parts = new List<SurvivorPart>();
            for (int partIndex = 0; partIndex < partCount; partIndex++)
            {
                Md1.ObjectDescriptor triObj = mesh.Objects[partIndex * 2];
                Md1.ObjectDescriptor quadObj = mesh.Objects[partIndex * 2 + 1];
                Md1.Vector[] positions = mesh.GetPositionData(triObj).ToArray();
                Md1.Vector[] normals = mesh.GetNormalData(triObj).ToArray();
                var vertices = new List<Vector3>(); var outNormals = new List<Vector3>(); var uv = new List<Vector2>();
                int Tile(ushort page, ushort clutId)
                {
                    int p = page & 15;
                    int c = ClutFromId(clutId, page);
                    if ((uint)c >= (uint)tim.ClutCount) throw new InvalidDataException($"RE2 texture references missing CLUT {c}.");
                    var key = (p, c);
                    int slot = tiles.IndexOf(key);
                    if (slot < 0) { slot = tiles.Count; tiles.Add(key); }
                    return slot;
                }
                void Add(ushort vertex, ushort normal, byte u, byte v, int tile)
                {
                    if (vertex >= positions.Length || normal >= normals.Length) throw new InvalidDataException("RE2 mesh has an invalid vertex or normal index.");
                    var p = positions[vertex]; var n = normals[normal];
                    vertices.Add(Vector3.Transform(new Vector3(p.x, p.y, p.z), transforms[partIndex]));
                    Vector3 normalValue = Vector3.TransformNormal(new Vector3(n.x, n.y, n.z), transforms[partIndex]);
                    outNormals.Add(normalValue.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(normalValue));
                    uv.Add(new Vector2(tile * 256 + u, v));
                }
                Md1.Triangle[] tris = mesh.GetTriangles(triObj).ToArray();
                Md1.TriangleTexture[] triUv = mesh.GetTriangleTextures(triObj).ToArray();
                for (int i = 0; i < tris.Length; i++)
                {
                    var t = tris[i]; var tex = triUv[i]; int tile = Tile(tex.page, tex.clutId);
                    Add(t.v0, t.n0, tex.u0, tex.v0, tile); Add(t.v1, t.n1, tex.u1, tex.v1, tile); Add(t.v2, t.n2, tex.u2, tex.v2, tile);
                }
                Md1.Quad[] quads = mesh.GetQuads(quadObj).ToArray();
                Md1.QuadTexture[] quadUv = mesh.GetQuadTextures(quadObj).ToArray();
                for (int i = 0; i < quads.Length; i++)
                {
                    var q = quads[i]; var tex = quadUv[i]; int tile = Tile(tex.page, tex.clutId);
                    Add(q.v0, q.n0, tex.u0, tex.v0, tile); Add(q.v1, q.n1, tex.u1, tex.v1, tile); Add(q.v2, q.n2, tex.u2, tex.v2, tile);
                    Add(q.v3, q.n3, tex.u3, tex.v3, tile); Add(q.v2, q.n2, tex.u2, tex.v2, tile); Add(q.v1, q.n1, tex.u1, tex.v1, tile);
                }
                if (vertices.Count != 0) parts.Add(new SurvivorPart(vertices.ToArray(), outNormals.ToArray(), uv.ToArray(), 0, 0));
            }
            if (tiles.Count == 0 || tiles.Count > 8 || tim.Height != 256)
                throw new InvalidDataException("The source TIM needs 1–8 texture-page/CLUT combinations and a height of 256 pixels.");
            SurvivorPart[] targetParts = GetParts().ToArray();
            // The common 15-bone RE2 humanoid has separate feet (4 and 7),
            // whereas this 13-visible-group Survivor rig includes each foot in
            // its lower-leg group. Check the hierarchy before applying this map.
            if (skeleton != null && skeleton.NumParts == 15 && parts.Count == 15 &&
                targetParts.Count(HasVisibleTriangles) == 13 &&
                skeleton.GetArmatureParts(1).Contains((byte)2) && skeleton.GetArmatureParts(1).Contains((byte)5) &&
                skeleton.GetArmatureParts(2).SequenceEqual(new byte[] { 3 }) && skeleton.GetArmatureParts(3).SequenceEqual(new byte[] { 4 }) &&
                skeleton.GetArmatureParts(5).SequenceEqual(new byte[] { 6 }) && skeleton.GetArmatureParts(6).SequenceEqual(new byte[] { 7 }) &&
                skeleton.GetArmatureParts(4).Length == 0 && skeleton.GetArmatureParts(7).Length == 0)
            {
                parts[3] = MergeParts(parts[3], parts[4]);
                parts[6] = MergeParts(parts[6], parts[7]);
                parts.RemoveAt(7);
                parts.RemoveAt(4);
            }
            SurvivorPart[] mapped = MapClassicParts(parts.ToArray(), targetParts);
            int width = tiles.Count * 256;
            byte[] image = new byte[width * 256 * 2];
            for (int tile = 0; tile < tiles.Count; tile++)
                for (int y = 0; y < 256; y++)
                    for (int x = 0; x < 256; x++)
                    {
                        int sourceX = (tiles[tile].Page * 128 + x) % tim.Width;
                        uint pixel = tim.GetPixel(sourceX, y, tiles[tile].Clut);
                        int r = (int)((pixel >> 16) & 255), g = (int)((pixel >> 8) & 255), b = (int)(pixel & 255);
                        ushort value = (ushort)((((pixel >> 24) != 0) ? 0x8000 : 0) | ((r >> 3) << 10) | ((g >> 3) << 5) | (b >> 3));
                        int offset = (y * width + tile * 256 + x) * 2;
                        image[offset] = (byte)value; image[offset + 1] = (byte)(value >> 8);
                    }
            ReplaceSingleSurface(image, width, 256);
            ApplyParts(mapped);
        }

        private static SurvivorPart MergeParts(SurvivorPart first, SurvivorPart second) => new SurvivorPart(
            first.Vertices.Concat(second.Vertices).ToArray(), first.Normals.Concat(second.Normals).ToArray(),
            first.UV.Concat(second.UV).ToArray(), first.TexturePage, first.NodeIndex);

        private void ReplaceSingleSurface(byte[] image, int width, int height)
        {
            int start = Texture.FirstSurfaceOffset;
            int oldSize = Texture.Width * Texture.Height * 2;
            int vertexEnd = 8 + _vertices.Length * VertexStride;
            int delta = image.Length - oldSize;
            var data = new byte[checked(_data.Length + delta)];
            Buffer.BlockCopy(_data, 0, data, 0, start);
            Buffer.BlockCopy(image, 0, data, start, image.Length);
            Buffer.BlockCopy(_data, start + oldSize, data, start + image.Length, _data.Length - start - oldSize);
            BitConverter.GetBytes(image.Length).CopyTo(data, start - 16);
            BitConverter.GetBytes(width).CopyTo(data, start - 8);
            BitConverter.GetBytes(height).CopyTo(data, start - 4);
            _data = data;
            _originalGroupCountOffset += delta;
            _suffix = data.AsSpan(vertexEnd).ToArray();
            Texture = new SurvivorTexture(data, new[] { (start, width, height) });
        }

        private SurvivorPart FitPartToTarget(SurvivorPart source, SurvivorPart target)
        {
            Vector3 sourceCenter = PartCenter(source);
            Vector3 targetCenter = PartCenterGlobal(target);
            float sourceRadius = Math.Max(1, source.Vertices.Max(v => Vector3.Distance(v, sourceCenter)));
            Matrix4x4 targetGlobal = GetBindGlobal(target.NodeIndex);
            Matrix4x4.Invert(targetGlobal, out Matrix4x4 inverseTarget);
            Vector3[] currentGlobal = target.Vertices.Select(v => Vector3.Transform(v, targetGlobal)).ToArray();
            float targetRadius = Math.Max(1, currentGlobal.Max(v => Vector3.Distance(v, targetCenter)));
            float scale = targetRadius / sourceRadius;
            Vector3[] vertices = source.Vertices.Select(v => Vector3.Transform(((v - sourceCenter) * scale) + targetCenter, inverseTarget)).ToArray();
            Vector3[] normals = source.Normals.Select(n => Vector3.Normalize(Vector3.TransformNormal(n, inverseTarget))).ToArray();
            return new SurvivorPart(vertices, normals, source.UV, target.TexturePage, target.NodeIndex);
        }

        private SurvivorPart FitPartToTarget(SurvivorPart source, SurvivorPart target,
            Vector3 sourceCenter, Vector3 targetCenter, float scale, int permutation, int signs)
        {
            Matrix4x4.Invert(GetBindGlobal(target.NodeIndex), out Matrix4x4 inverseTarget);
            Vector3[] vertices = source.Vertices
                .Select(v => Vector3.Transform(((Orient(v, permutation, signs) - sourceCenter) * scale) + targetCenter, inverseTarget))
                .ToArray();
            Vector3[] normals = source.Normals.Select(n =>
            {
                Vector3 value = Vector3.TransformNormal(Orient(n, permutation, signs), inverseTarget);
                return value.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(value);
            }).ToArray();
            return new SurvivorPart(vertices, normals, source.UV, target.TexturePage, target.NodeIndex);
        }

        private (int[] Map, int Permutation, int Signs) FindPartMapping(SurvivorPart[] source, SurvivorPart[] target)
        {
            Vector3[] targetCenters = target.Select(PartCenterGlobal).ToArray();
            NormalizeCenters(targetCenters);
            float bestCost = float.PositiveInfinity;
            int[] bestMap = new int[target.Length];
            int bestPermutation = 0, bestSigns = 0;
            for (int permutation = 0; permutation < 6; permutation++)
            for (int signs = 0; signs < 8; signs++)
            {
                Vector3[] sourceCenters = source.Select(p => Orient(PartCenter(p), permutation, signs)).ToArray();
                NormalizeCenters(sourceCenters);
                (float cost, int[] map) = AssignParts(sourceCenters, targetCenters);
                if (cost >= bestCost) continue;
                bestCost = cost; bestMap = map; bestPermutation = permutation; bestSigns = signs;
            }
            return (bestMap, bestPermutation, bestSigns);
        }

        private static (float Cost, int[] Map) AssignParts(Vector3[] source, Vector3[] target)
        {
            if (source.Length < target.Length)
                throw new InvalidDataException($"The source has {source.Length} mesh part(s), but this Survivor model needs {target.Length} for whole-mesh import. Use 'Selected part' import instead, or supply a model with at least that many parts.");
            if (source.Length > 20)
                throw new InvalidDataException("Automatic part matching supports at most 20 source parts; this model needs manual part mapping.");
            int limit = 1 << source.Length;
            var costs = Enumerable.Repeat(float.PositiveInfinity, limit).ToArray();
            var previous = new int[limit];
            var chosen = new int[limit];
            costs[0] = 0;
            for (int mask = 0; mask < limit; mask++)
            {
                int t = System.Numerics.BitOperations.PopCount((uint)mask);
                if (t >= target.Length || !float.IsFinite(costs[mask])) continue;
                for (int s = 0; s < source.Length; s++)
                {
                    int bit = 1 << s;
                    if ((mask & bit) != 0) continue;
                    int next = mask | bit;
                    float cost = costs[mask] + Vector3.DistanceSquared(source[s], target[t]);
                    if (cost >= costs[next]) continue;
                    costs[next] = cost; previous[next] = mask; chosen[next] = s;
                }
            }
            int finalMask = -1;
            float best = float.PositiveInfinity;
            for (int mask = 0; mask < limit; mask++)
                if (System.Numerics.BitOperations.PopCount((uint)mask) == target.Length && costs[mask] < best)
                { best = costs[mask]; finalMask = mask; }
            if (finalMask < 0) throw new InvalidDataException("Could not map the source body parts to the Survivor skeleton.");
            var map = new int[target.Length];
            for (int t = target.Length - 1; t >= 0; t--)
            { map[t] = chosen[finalMask]; finalMask = previous[finalMask]; }
            return (best, map);
        }

        private static Vector3 Orient(Vector3 value, int permutation, int signs)
        {
            float[] v = { value.X, value.Y, value.Z };
            int[,] p = { { 0, 1, 2 }, { 0, 2, 1 }, { 1, 0, 2 }, { 1, 2, 0 }, { 2, 0, 1 }, { 2, 1, 0 } };
            return new Vector3(v[p[permutation, 0]] * ((signs & 1) == 0 ? 1 : -1),
                v[p[permutation, 1]] * ((signs & 2) == 0 ? 1 : -1),
                v[p[permutation, 2]] * ((signs & 4) == 0 ? 1 : -1));
        }

        private static float GetHeight(IEnumerable<Vector3> vertices)
        {
            bool any = false;
            float min = float.MaxValue, max = float.MinValue;
            foreach (Vector3 vertex in vertices)
            {
                any = true;
                min = Math.Min(min, vertex.Y);
                max = Math.Max(max, vertex.Y);
            }
            return any ? Math.Max(1, max - min) : 1;
        }

        private Matrix4x4 GetBindGlobal(int node)
        {
            Matrix4x4 result = _bindLocalTransforms[node];
            int parent = _parentIndices[node];
            while (parent >= 0)
            {
                result *= _bindLocalTransforms[parent];
                parent = _parentIndices[parent];
            }
            return result;
        }

        private Vector3 PartCenterGlobal(SurvivorPart part)
        {
            Matrix4x4 global = GetBindGlobal(part.NodeIndex);
            return Average(part.Vertices.Select(v => Vector3.Transform(v, global)));
        }

        private static Vector3 PartCenter(SurvivorPart part) => Average(part.Vertices);
        private static Vector3 Average(IEnumerable<Vector3> values)
        {
            Vector3 total = Vector3.Zero; int count = 0;
            foreach (Vector3 value in values) { total += value; count++; }
            return count == 0 ? Vector3.Zero : total / count;
        }

        private static void NormalizeCenters(Vector3[] centers)
        {
            if (centers.Length == 0) return;
            Vector3 min = centers.Aggregate(Vector3.Min), max = centers.Aggregate(Vector3.Max);
            Vector3 center = (min + max) / 2;
            Vector3 size = max - min;
            for (int i = 0; i < centers.Length; i++)
                centers[i] = new Vector3((centers[i].X - center.X) / Math.Max(1, size.X), (centers[i].Y - center.Y) / Math.Max(1, size.Y), (centers[i].Z - center.Z) / Math.Max(1, size.Z));
        }

        private SurvivorPart[] ReadMd2Parts(Md2 mesh, Matrix4x4[] transforms)
        {
            var result = new SurvivorPart[mesh.NumParts];
            for (int partIndex = 0; partIndex < mesh.NumParts; partIndex++)
            {
                Md2.ObjectDescriptor obj = mesh.Objects[partIndex];
                Md2.Vector[] positions = mesh.GetPositionData(obj).ToArray();
                Md2.Vector[] normals = mesh.GetNormalData(obj).ToArray();
                var vertices = new List<Vector3>(); var outNormals = new List<Vector3>(); var uv = new List<Vector2>();
                void Add(byte index, byte u, byte v)
                {
                    Md2.Vector p = positions[index]; Md2.Vector n = normals[index];
                    vertices.Add(Vector3.Transform(new Vector3(p.x, p.y, p.z), transforms[Math.Min(partIndex, transforms.Length - 1)]));
                    Vector3 normal = Vector3.TransformNormal(new Vector3(n.x, n.y, n.z), transforms[Math.Min(partIndex, transforms.Length - 1)]);
                    outNormals.Add(normal.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(normal));
                    uv.Add(new Vector2(u, v));
                }
                foreach (Md2.Triangle triangle in mesh.GetTriangles(obj))
                {
                    Add(triangle.v0, triangle.tu0, triangle.tv0); Add(triangle.v1, triangle.tu1, triangle.tv1); Add(triangle.v2, triangle.tu2, triangle.tv2);
                }
                foreach (Md2.Quad quad in mesh.GetQuads(obj))
                {
                    Add(quad.v0, quad.tu0, quad.tv0); Add(quad.v1, quad.tu1, quad.tv1); Add(quad.v2, quad.tu2, quad.tv2);
                    Add(quad.v3, quad.tu3, quad.tv3); Add(quad.v2, quad.tu2, quad.tv2); Add(quad.v1, quad.tu1, quad.tv1);
                }
                result[partIndex] = new SurvivorPart(vertices.ToArray(), outNormals.ToArray(), uv.ToArray(), 0, 0);
            }
            return result;
        }

        private IEnumerable<SurvivorPart> GetParts()
        {
            for (int groupIndex = 0; groupIndex < _groups.Length; groupIndex++)
            {
                SurvivorGroup group = _groups[groupIndex];
                int first = group.TriangleStart * 3, count = group.TriangleCount * 3;
                yield return new SurvivorPart(_vertices.AsSpan(first, count).ToArray(), _normals.AsSpan(first, count).ToArray(),
                    _uv.AsSpan(first, count).ToArray(), group.TexturePage, group.NodeIndex, _groupTextured[groupIndex]);
            }
        }

        private void ApplyParts(SurvivorPart[] parts)
        {
            if (parts.Length != _groups.Length) throw new InvalidDataException($"Expected {_groups.Length} Survivor mesh parts, found {parts.Length}.");
            var vertices = new List<Vector3>(); var normals = new List<Vector3>(); var uv = new List<Vector2>();
            var groups = new SurvivorGroup[parts.Length];
            var textured = new bool[parts.Length];
            var surfacePointers = new uint[parts.Length];
            int triangleStart = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                SurvivorPart part = parts[i];
                if (part.Vertices.Length == 0 || part.Vertices.Length % 3 != 0 || part.Normals.Length != part.Vertices.Length || part.UV.Length != part.Vertices.Length)
                    throw new InvalidDataException($"Replacement part {i} is not a valid triangle stream.");
                int triangles = part.Vertices.Length / 3;
                groups[i] = new SurvivorGroup(triangleStart, triangles, part.TexturePage, part.NodeIndex, GetBindGlobal(part.NodeIndex));
                textured[i] = part.Textured;
                if (part.Textured)
                {
                    surfacePointers[i] = _groupSurfacePointers[i];
                    if (surfacePointers[i] == 0)
                    {
                        int source = Enumerable.Range(0, _groups.Length).FirstOrDefault(index =>
                            _groupTextured[index] && _groups[index].TexturePage == part.TexturePage);
                        surfacePointers[i] = _groupSurfacePointers[source];
                    }
                    if (surfacePointers[i] == 0)
                        throw new InvalidDataException($"Replacement part {i} requests texture page {part.TexturePage}, but the NAB has no textured group for that page.");
                }
                triangleStart += triangles;
                vertices.AddRange(part.Vertices);
                normals.AddRange(part.Normals.Select(n => (n.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(n)) * 4096f));
                uv.AddRange(part.UV);
            }
            _vertices = vertices.ToArray(); _normals = normals.ToArray(); _uv = uv.ToArray(); _groups = groups;
            _groupTextured = textured; _groupSurfacePointers = surfacePointers;
            TriangleCount = triangleStart;
            _data = SerializeMesh();
        }

        private byte[] SerializeMesh()
        {
            int groupOffset = checked(_originalGroupCountOffset - _originalVertexEnd + 4);
            int cursor = groupOffset;
            var groupOffsets = new int[_groups.Length];
            for (int i = 0; i < _groups.Length; i++)
            {
                if (cursor < 0 || cursor + 28 > _suffix.Length) throw new InvalidDataException("NAB mesh group data is truncated.");
                groupOffsets[i] = cursor;
                bool textured = BitConverter.ToUInt32(_suffix, cursor) != 0;
                cursor = checked(cursor + (textured ? 32 : 28));
            }
            int oldVertexAux = cursor;
            int oldTriangleAux = checked(oldVertexAux + _metadataVertexCount * 60);
            int oldTail = checked(oldTriangleAux + _metadataTriangleCount * 20);
            if (oldTail > _suffix.Length) throw new InvalidDataException("NAB auxiliary mesh records are truncated.");
            var newGroupOffsets = new int[_groups.Length];
            var groupRecords = new List<byte>();
            for (int group = 0; group < _groups.Length; group++)
            {
                bool textured = _groupTextured[group];
                int template = group;
                if (_metadataGroupTextured[template] != textured)
                {
                    template = Enumerable.Range(0, _groups.Length).FirstOrDefault(index =>
                        _metadataGroupTextured[index] == textured &&
                        (!textured || _metadataGroups[index].TexturePage == _groups[group].TexturePage));
                    if (_metadataGroupTextured[template] != textured)
                        throw new InvalidDataException($"NAB has no {(textured ? "textured" : "untextured")} group record template.");
                }
                int length = textured ? 32 : 28;
                byte[] record = _suffix.AsSpan(groupOffsets[template], length).ToArray();
                BitConverter.GetBytes(textured ? _groupSurfacePointers[group] : 0u).CopyTo(record, 0);
                BitConverter.GetBytes(_groups[group].TriangleStart).CopyTo(record, 8);
                BitConverter.GetBytes(_groups[group].TriangleCount).CopyTo(record, 12);
                // Keep the target group's original node pointer. Selected replacements preserve its
                // node, and the final word mirrors the node index used by stock textured records.
                _suffix.AsSpan(groupOffsets[group] + 16, 4).CopyTo(record.AsSpan(16));
                BitConverter.GetBytes(_groups[group].NodeIndex).CopyTo(record, textured ? 28 : 24);
                newGroupOffsets[group] = checked(groupOffset + groupRecords.Count);
                groupRecords.AddRange(record);
            }
            int newVertexAux = checked(groupOffset + groupRecords.Count);
            int newTriangleAux = checked(newVertexAux + _vertices.Length * 60);
            int newTail = checked(newTriangleAux + TriangleCount * 20);
            byte[] suffix = new byte[checked(newTail + _suffix.Length - oldTail)];
            Buffer.BlockCopy(_suffix, 0, suffix, 0, groupOffset);
            groupRecords.CopyTo(suffix, groupOffset);
            Buffer.BlockCopy(_suffix, oldTail, suffix, newTail, _suffix.Length - oldTail);
            bool countsChanged = _metadataVertexCount != _vertices.Length || _metadataGroups.Where((g, i) =>
                g.TriangleStart != _groups[i].TriangleStart || g.TriangleCount != _groups[i].TriangleCount).Any();
            for (int group = 0; group < _groups.Length; group++)
            {
                SurvivorGroup previous = _metadataGroups[group], current = _groups[group];
                bool reindex = countsChanged && HasVisibleTrianglesInGroup(group);
                for (int triangle = 0; triangle < current.TriangleCount; triangle++)
                {
                    int sourceTriangle = previous.TriangleStart + Math.Min(triangle, previous.TriangleCount - 1);
                    int destinationTriangle = current.TriangleStart + triangle;
                    Buffer.BlockCopy(_suffix, oldTriangleAux + sourceTriangle * 20, suffix, newTriangleAux + destinationTriangle * 20, 20);
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int source = sourceTriangle * 3 + corner, destination = destinationTriangle * 3 + corner;
                        int aux = newVertexAux + destination * 60;
                        Buffer.BlockCopy(_suffix, oldVertexAux + source * 60, suffix, aux, 60);
                        Vector3 p = _vertices[destination], n = _normals[destination];
                        WriteFloat(suffix, aux + 4, p.X); WriteFloat(suffix, aux + 8, p.Y); WriteFloat(suffix, aux + 12, p.Z);
                        WriteFloat(suffix, aux + 16, p.X); WriteFloat(suffix, aux + 20, p.Y); WriteFloat(suffix, aux + 24, p.Z);
                        WriteFloat(suffix, aux + 28, n.X); WriteFloat(suffix, aux + 32, n.Y); WriteFloat(suffix, aux + 36, n.Z);
                        WriteFloat(suffix, aux + 40, n.X); WriteFloat(suffix, aux + 44, n.Y); WriteFloat(suffix, aux + 48, n.Z);
                        if (reindex)
                        {
                            BitConverter.GetBytes(destination).CopyTo(suffix, aux + 52);
                            BitConverter.GetBytes(destination).CopyTo(suffix, aux + 56);
                        }
                    }
                }
            }
            int vertexEnd = checked(8 + _vertices.Length * VertexStride);
            byte[] result = new byte[checked(vertexEnd + suffix.Length)];
            BitConverter.GetBytes(_vertices.Length).CopyTo(result, 0);
            BitConverter.GetBytes(TriangleCount).CopyTo(result, 4);
            for (int i = 0; i < _vertices.Length; i++)
            {
                int o = 8 + i * VertexStride; Vector3 p = _vertices[i]; Vector3 n = _normals[i]; Vector2 t = _uv[i];
                WriteFloat(result, o, p.X); WriteFloat(result, o + 4, p.Y); WriteFloat(result, o + 8, p.Z);
                WriteFloat(result, o + 12, n.X); WriteFloat(result, o + 16, n.Y); WriteFloat(result, o + 20, n.Z);
                // NAB vertices carry a packed diffuse colour. Zero makes newly
                // serialized geometry black/transparent; use opaque white.
                BitConverter.GetBytes(0xFFFFFFFFu).CopyTo(result, o + 24);
                WriteFloat(result, o + 28, t.X / Math.Max(1, Texture.Width - 1)); WriteFloat(result, o + 32, t.Y / Math.Max(1, Texture.Height - 1));
            }
            suffix.CopyTo(result, vertexEnd);
            Texture = Texture.Rebase(result, vertexEnd - _originalVertexEnd);
            _originalGroupCountOffset = vertexEnd + groupOffset - 4;
            _originalVertexEnd = vertexEnd;
            _suffix = suffix;
            _metadataVertexCount = _vertices.Length;
            _metadataTriangleCount = TriangleCount;
            _metadataGroups = (SurvivorGroup[])_groups.Clone();
            _metadataGroupTextured = (bool[])_groupTextured.Clone();
            _metadataGroupSurfacePointers = (uint[])_groupSurfacePointers.Clone();
            return result;
        }

        private bool HasVisibleTrianglesInGroup(int group)
        {
            SurvivorGroup g = _groups[group];
            for (int triangle = 0; triangle < g.TriangleCount; triangle++)
            {
                int i = (g.TriangleStart + triangle) * 3;
                if (Vector3.Cross(_vertices[i + 1] - _vertices[i], _vertices[i + 2] - _vertices[i]).LengthSquared() > 0.000001f)
                    return true;
            }
            return false;
        }

        private static void WriteFloat(byte[] data, int offset, float value) => BitConverter.GetBytes(value).CopyTo(data, offset);
        private static short ToShort(float value) => (short)Math.Clamp(MathF.Round(value), short.MinValue, short.MaxValue);
        private static byte ToByte(float value) => (byte)Math.Clamp(MathF.Round(value), byte.MinValue, byte.MaxValue);

        public List<RenderPart> CreateRenderParts()
        {
            var result = new List<RenderPart>(_groups.Length);
            foreach (SurvivorGroup group in _groups)
            {
                int vertexStart = group.TriangleStart * 3;
                int vertexCount = group.TriangleCount * 3;
                var localVertices = new Vector3[vertexCount];
                Array.Copy(_vertices, vertexStart, localVertices, 0, vertexCount);
                var faces = new List<RenderFace>(group.TriangleCount);
                for (int i = 0; i < group.TriangleCount; i++)
                {
                    int source = vertexStart + i * 3;
                    int target = i * 3;
                    faces.Add(new RenderFace(new[] { target, target + 1, target + 2 },
                        new[] { _uv[source], _uv[source + 1], _uv[source + 2] }, group.TexturePage, 0));
                }
                var localNormals = new Vector3[vertexCount];
                Array.Copy(_normals, vertexStart, localNormals, 0, vertexCount);
                var part = new RenderPart(localVertices, faces, localNormals);
                part.ApplyTransform(group.BindTransform);
                result.Add(part);
            }
            return result;
        }

        public int GetAnimationDuration(int selector) => _animationBank?.GetDuration(selector) ?? 0;

        public int NodeCount => _bindLocalTransforms.Length;
        public int GetParentIndex(int node) => _parentIndices[node];
        public Matrix4x4 GetBindLocal(int node) => _bindLocalTransforms[node];

        public Matrix4x4[] GetLocalPose(int selector, int frame)
        {
            Matrix4x4[] local = (Matrix4x4[])_bindLocalTransforms.Clone();
            _animationBank?.ApplyLocalPose(selector, frame, local);
            return local;
        }

        public Matrix4x4[] GetGlobalPose(int selector, int frame)
        {
            Matrix4x4[] local = GetLocalPose(selector, frame);
            var global = new Matrix4x4[local.Length];
            for (int i = 0; i < local.Length; i++)
            {
                int parent = _parentIndices[i];
                global[i] = parent >= 0 && parent < i ? local[i] * global[parent] : local[i];
            }
            return global;
        }

        // Bind pose: the same parent-chain with no animation applied.
        public Matrix4x4[] GetBindGlobalPose()
        {
            var local = (Matrix4x4[])_bindLocalTransforms.Clone();
            var global = new Matrix4x4[local.Length];
            for (int i = 0; i < local.Length; i++)
            {
                int parent = _parentIndices[i];
                global[i] = parent >= 0 && parent < i ? local[i] * global[parent] : local[i];
            }
            return global;
        }

        public void ApplyPose(List<RenderPart> parts, int selector, int frame)
        {
            if (_animationBank == null) return;
            Matrix4x4[] global = GetGlobalPose(selector, frame);
            for (int i = 0; i < parts.Count && i < _groups.Length; i++)
                parts[i].ApplyTransform(global[_groups[i].NodeIndex]);
        }

        private sealed class SurvivorAnimationBank
        {
            private const int QHeaderSize = 0x60;
            private const int SelectorPairSize = 8;
            private readonly Track[][] _selectors;
            public int SelectorCount => _selectors.Length;

            private SurvivorAnimationBank(Track[][] selectors) => _selectors = selectors;

            public static SurvivorAnimationBank? TryLoad(byte[] nab, string nacPath, int rootNodeOffset, int nodeCount, uint rootNodePointer)
            {
                int qCount = nodeCount - 1;
                if (qCount <= 0) return null;
                if (!TryFindQTable(nab, rootNodeOffset, qCount, 0, out int qStart, out int qDiskSize, out int selectorCount)) return null;

                byte[] nac = File.ReadAllBytes(nacPath);
                if (nac.Length < 8) return null;
                int recordCount = BitConverter.ToInt32(nac, 0);
                int commandCountOffset = checked(4 + recordCount * 0x70);
                if (recordCount <= 0 || commandCountOffset + 4 > nac.Length) return null;
                int commandCount = BitConverter.ToInt32(nac, commandCountOffset);
                int commandOffset = commandCountOffset + 4;
                if (commandCount <= 0 || commandOffset + commandCount * 8 != nac.Length) return null;

                var poses = new Pose[recordCount];
                for (int i = 0; i < recordCount; i++)
                {
                    int o = 4 + i * 0x70;
                    poses[i] = new Pose(BitConverter.ToSingle(nac, o + 0x24), BitConverter.ToSingle(nac, o + 0x28),
                        BitConverter.ToSingle(nac, o + 0x2C), BitConverter.ToSingle(nac, o + 0x14),
                        BitConverter.ToSingle(nac, o + 0x18), BitConverter.ToSingle(nac, o + 0x1C));
                }

                var selectors = new Track[selectorCount][];
                for (int selector = 0; selector < selectorCount; selector++)
                {
                    var tracks = new List<Track>();
                    for (int q = 0; q < qCount; q++)
                    {
                        int header = qStart + q * qDiskSize;
                        if (BitConverter.ToInt32(nab, header) != 4 || BitConverter.ToInt32(nab, header + 0x0C) != selectorCount)
                            return null;
                        int nodeIndex = q + 1;
                        int pair = header + QHeaderSize + selector * SelectorPairSize;
                        int cursor = BitConverter.ToInt32(nab, pair + 4) + 1;
                        Track? track = ReadTrack(nac, commandOffset, commandCount, poses, nodeIndex, cursor);
                        if (track != null) tracks.Add(track);
                    }
                    selectors[selector] = tracks.ToArray();
                }
                return new SurvivorAnimationBank(selectors);
            }

            private static Track? ReadTrack(byte[] nac, int commandOffset, int commandCount, Pose[] poses, int nodeIndex, int cursor)
            {
                var keys = new List<(Pose Pose, int Duration)>();
                var visited = new HashSet<int>();
                for (int budget = 0; budget < 4096 && (uint)cursor < (uint)commandCount && visited.Add(cursor); budget++)
                {
                    int o = commandOffset + cursor * 8;
                    uint command = BitConverter.ToUInt32(nac, o);
                    uint record = BitConverter.ToUInt32(nac, o + 4);
                    if ((command & 0x80000000u) != 0)
                    {
                        int jump = (int)(command & 0xFFFF);
                        if ((uint)jump >= (uint)commandCount || visited.Contains(jump)) break;
                        cursor = jump;
                        continue;
                    }
                    if (record >= poses.Length) break;
                    int duration = Math.Max(1, (int)(command >> 16)) * 2;
                    keys.Add((poses[record], duration));
                    cursor++;
                }
                return keys.Count == 0 ? null : new Track(nodeIndex, keys);
            }

            public int GetDuration(int selector) => (uint)selector < (uint)_selectors.Length
                ? Math.Max(1, _selectors[selector].Select(x => x.Duration).DefaultIfEmpty(1).Max()) : 0;

            public void ApplyLocalPose(int selector, int frame, Matrix4x4[] local)
            {
                if ((uint)selector >= (uint)_selectors.Length) return;
                foreach (Track track in _selectors[selector])
                    if ((uint)track.NodeIndex < (uint)local.Length) local[track.NodeIndex] = track.Sample(frame).ToMatrix();
            }

            private readonly record struct Pose(float X, float Y, float Z, float RX, float RY, float RZ)
            {
                public Matrix4x4 ToMatrix()
                {
                    const float unit = MathF.PI * 2 / 4096f;
                    return Matrix4x4.CreateRotationZ(RZ * unit) * Matrix4x4.CreateRotationY(-RY * unit)
                        * Matrix4x4.CreateRotationX(-RX * unit) * Matrix4x4.CreateTranslation(X, Y, -Z);
                }

                public static Pose Lerp(Pose a, Pose b, float t) => new(
                    a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t), a.Z + ((b.Z - a.Z) * t),
                    LerpAngle(a.RX, b.RX, t), LerpAngle(a.RY, b.RY, t), LerpAngle(a.RZ, b.RZ, t));

                private static float LerpAngle(float a, float b, float t)
                {
                    float delta = (b - a + 2048f) % 4096f - 2048f;
                    return a + delta * t;
                }
            }

            private sealed class Track
            {
                private readonly (Pose Pose, int Duration)[] _keys;
                public int NodeIndex { get; }
                public int Duration { get; }

                public Track(int nodeIndex, List<(Pose Pose, int Duration)> keys)
                {
                    NodeIndex = nodeIndex;
                    _keys = keys.ToArray();
                    Duration = Math.Max(1, _keys.Skip(1).Sum(x => x.Duration));
                }

                public Pose Sample(int frame)
                {
                    if (_keys.Length == 1) return _keys[0].Pose;
                    int remaining = Math.Clamp(frame, 0, Duration - 1);
                    for (int i = 0; i < _keys.Length - 1; i++)
                    {
                        int span = _keys[i + 1].Duration;
                        if (remaining < span) return Pose.Lerp(_keys[i].Pose, _keys[i + 1].Pose, remaining / (float)span);
                        remaining -= span;
                    }
                    return _keys[^1].Pose;
                }
            }
        }

        private sealed record SurvivorGroup(int TriangleStart, int TriangleCount, byte TexturePage, int NodeIndex, Matrix4x4 BindTransform);
        internal sealed record SurvivorPart(Vector3[] Vertices, Vector3[] Normals, Vector2[] UV, byte TexturePage,
            int NodeIndex, bool Textured = true);
    }

    // Clut < 0 marks an untextured (flat/vertex-coloured) face. VtColors holds
    // one PSX vertex colour per corner (RGB 0-255), interpolated across the
    // triangle and multiplied with the texture (or used directly when flat).
    // Texture, when set, overrides the viewport texture for this face (White Day
    // PET polygons pick one texture per polygon via their texture-map byte).
    private sealed record RenderFace(int[] Indices, Vector2[] UV, byte Page, int Clut, Color[]? VtColors = null, IViewerTexture? Texture = null);

    // Meditor text sources that accompany many PSX_DATA HMDs:
    // .PLY = "tex v0 v1 v2 v3 n0 n1 n2 n3" quads + vertex/normal tables,
    // .MAT = one line per polygon: idx ? F H/D ? 4x(u,v) uv pairs, then
    // 4 RGB triples (H) or one RGB (D). A zero 4th UV marks a triangle.
    // Meditor text sources that accompany many PSX_DATA HMDs:
    // .PLY = "form v0 v1 v2 v3 n0 n1 n2 n3" (form 0 = triangle, 1 = quad)
    // plus vertex/normal tables; .MAT = one line per polygon:
    // "idx flag F|G H|D|T page 4x(u,v) [colours]" where the material type is
    // H (textured + per-vertex colour), T (textured) or D (flat colour).
    private static class PlyMatParts
    {
        private static string[] Section(string[] lines, string marker, int count)
        {
            int start = Array.FindIndex(lines, l => l.TrimStart().StartsWith('#') &&
                l.TrimStart().StartsWith(marker, StringComparison.OrdinalIgnoreCase));
            if (start < 0) throw new InvalidDataException($"PLY/MAT section '{marker}' not found.");
            return lines.Skip(start + 1).Take(count).ToArray();
        }

        private static int[] SectionCounts(string[] lines)
        {
            // "@XXX..." then "# Number of Items" then counts: PLY carries
            // "v n p" on one line, MAT carries a single count line.
            var found = new List<int>();
            for (int i = 0; i < Math.Min(6, lines.Length); i++)
            {
                int[] nums = lines[i].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s, out int n) ? n : -1).ToArray();
                if (nums.Length >= 3 && nums.All(n => n > 0)) return nums;
                if (nums.Length == 1 && nums[0] > 0) found.Add(nums[0]);
            }
            if (found.Count > 0) return found.ToArray();
            throw new InvalidDataException("PLY/MAT item counts not found.");
        }

        private static int[] Ints(string line) =>
            line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        private static float[] Floats(string line) =>
            line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => float.Parse(s, CultureInfo.InvariantCulture)).ToArray();

        public static List<RenderPart> Load(string plyPath, string matPath,
            IReadOnlyDictionary<string, int> pageMap)
        {
            string[] plyLines = File.ReadAllLines(plyPath);
            string[] matLines = File.ReadAllLines(matPath);
            int[] counts = SectionCounts(plyLines);
            int vCount = counts[0], nCount = counts[1], pCount = counts[2];
            Vector3[] verts = Section(plyLines, "# Vertex", vCount).Select(l =>
            {
                float[] f = Floats(l);
                return new Vector3(f[0], f[1], f[2]);
            }).ToArray();
            Vector3[] normals = Section(plyLines, "# Normal", nCount).Select(l =>
            {
                float[] f = Floats(l);
                var v = new Vector3(f[0], f[1], f[2]);
                return v.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(v);
            }).ToArray();
            int[] matCounts = SectionCounts(matLines);
            string[] matRows = Section(matLines, "# Material", matCounts[0]);
            if (matRows.Length < pCount) throw new InvalidDataException("MAT has fewer rows than PLY polygons.");
            string[] polyRows = Section(plyLines, "# Polygon", pCount);

            var result = new List<RenderPart>(pCount);
            for (int i = 0; i < pCount; i++)
            {
                int[] poly = Ints(polyRows[i]);
                if (poly.Length != 9) throw new InvalidDataException($"PLY polygon {i} must have 9 fields.");
                // PLY field 0 is the polygon form: 0 = triangle, 1 = quad.
                bool triangle = poly[0] == 0;
                int useVerts = triangle ? 3 : 4;
                int[] vi = poly.Skip(1).Take(useVerts).ToArray();
                int[] ni = poly.Skip(5).Take(useVerts).ToArray();
                foreach (int v in vi)
                    if ((uint)v >= (uint)verts.Length) throw new InvalidDataException($"PLY polygon {i} has vertex {v} out of range.");
                foreach (int n in ni)
                    if ((uint)n >= (uint)normals.Length) throw new InvalidDataException($"PLY polygon {i} has normal {n} out of range.");
                // MAT row: "<index> <flag> <F|G> <H|D|T> <page/U0..>" where the
                // material token is H (textured + per-vertex colour), T
                // (textured, unmodulated) or D (flat colour). Tokens 5..12 are
                // four UV pairs; H rows append four RGB triples at 13..24 and
                // D rows append one RGB triple at 13..15.
                string[] mt = matRows[i].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (mt.Length < 5) throw new InvalidDataException($"MAT row {i} is too short.");
                string matType = mt[3];
                bool textured = matType is "H" or "T";
                bool hasVertexColors = matType == "H";
                bool hasFlatColor = matType == "D";
                if (!textured && !hasFlatColor)
                    throw new InvalidDataException($"MAT row {i} has unknown material type '{matType}'.");

                int Token(int index) => index < mt.Length
                    ? int.TryParse(mt[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0
                    : 0;

                // 4 UV pairs at tokens 5..12; triangles only use the first 3.
                Vector2[] uvs = Enumerable.Range(0, 4).Select(k =>
                    new Vector2(Token(5 + k * 2), Token(6 + k * 2))).ToArray();
                Vector3[] localVerts = vi.Select(v => verts[v]).ToArray();
                Vector3[] localNormals = ni.Select(n => normals[n]).ToArray();
                byte page = (byte)(pageMap.TryGetValue(string.Join(",", vi), out int slot) ? slot : 0);
                Color[] colors;
                if (hasVertexColors && mt.Length >= 25)
                    colors = Enumerable.Range(0, 4).Select(k => Color.FromArgb(255,
                        Math.Clamp(Token(13 + k * 3), 0, 255),
                        Math.Clamp(Token(14 + k * 3), 0, 255),
                        Math.Clamp(Token(15 + k * 3), 0, 255))).ToArray();
                else
                {
                    int r = 255, g = 255, b = 255;
                    if (hasFlatColor && mt.Length >= 16)
                    {
                        r = Math.Clamp(Token(13), 0, 255);
                        g = Math.Clamp(Token(14), 0, 255);
                        b = Math.Clamp(Token(15), 0, 255);
                    }
                    colors = Enumerable.Repeat(Color.FromArgb(255, r, g, b), 4).ToArray();
                }

                var faces = new List<RenderFace>();
                if (!textured)
                {
                    if (triangle)
                        faces.Add(new RenderFace(new[] { 0, 1, 2 }, Enumerable.Repeat(Vector2.Zero, 3).ToArray(),
                            page, -1, new[] { colors[0], colors[1], colors[2] }));
                    else
                    {
                        faces.Add(new RenderFace(new[] { 0, 1, 2 }, Enumerable.Repeat(Vector2.Zero, 3).ToArray(),
                            page, -1, new[] { colors[0], colors[1], colors[2] }));
                        faces.Add(new RenderFace(new[] { 3, 2, 1 }, Enumerable.Repeat(Vector2.Zero, 3).ToArray(),
                            page, -1, new[] { colors[3], colors[2], colors[1] }));
                    }
                }
                else if (triangle)
                    faces.Add(new RenderFace(new[] { 0, 1, 2 }, uvs.Take(3).ToArray(),
                        page, 0, colors.Take(3).ToArray()));
                else
                {
                    faces.Add(new RenderFace(new[] { 0, 1, 2 }, uvs.Take(3).ToArray(),
                        page, 0, colors.Take(3).ToArray()));
                    faces.Add(new RenderFace(new[] { 3, 2, 1 }, new[] { uvs[3], uvs[2], uvs[1] },
                        page, 0, new[] { colors[3], colors[2], colors[1] }));
                }
                var part = new RenderPart(localVerts, faces, localNormals);
                part.ApplyTransform(Matrix4x4.Identity);
                result.Add(part);
            }
            return result;
        }
    }

    private sealed class SurvivorHmd
    {
        private sealed record HmdMeshPart(int VertexTop, RenderPart RenderPart);

        private readonly byte[] _data;
        public byte[] Data => _data;
        public int PrimitiveHeaderOffset { get; }
        public int BlockCount => BlockPointers.Length;
        public uint[] BlockPointers { get; }

        private SurvivorHmd(byte[] data, int primitiveHeaderOffset, uint[] blockPointers)
        {
            _data = data;
            PrimitiveHeaderOffset = primitiveHeaderOffset;
            BlockPointers = blockPointers;
        }

        public static SurvivorHmd FromFile(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            if (data.Length < 16 || BitConverter.ToUInt32(data, 0) != 0x50)
                throw new InvalidDataException("This is not a PlayStation HMD file (version ID 0x50). ");
            uint mapFlag = BitConverter.ToUInt32(data, 4);
            if (mapFlag > 1) throw new InvalidDataException("The HMD map flag is invalid.");
            uint primitiveHeaderWords = BitConverter.ToUInt32(data, 8);
            uint blockCount = BitConverter.ToUInt32(data, 12);
            if (blockCount == 0 || blockCount > 4096 || 16L + blockCount * 4L > data.Length)
                throw new InvalidDataException("The HMD block table is invalid or truncated.");
            long primitiveHeaderOffset = primitiveHeaderWords * 4L;
            if (primitiveHeaderOffset < 0 || primitiveHeaderOffset >= data.Length)
                throw new InvalidDataException("The HMD primitive-header pointer is outside the file.");
            var pointers = new uint[blockCount];
            for (int i = 0; i < pointers.Length; i++) pointers[i] = BitConverter.ToUInt32(data, 16 + i * 4);
            return new SurvivorHmd(data, (int)primitiveHeaderOffset, pointers);
        }

        private int WordPointer(uint value)
        {
            long offset = (value & 0x7FFFFFFFu) * 4L;
            if (offset < 0 || offset >= _data.Length) throw new InvalidDataException($"HMD pointer 0x{value:X8} is outside the file.");
            return (int)offset;
        }

        private ushort U16(int offset)
        {
            if ((uint)(offset + 2) > (uint)_data.Length) throw new InvalidDataException("The HMD polygon data is truncated.");
            return BitConverter.ToUInt16(_data, offset);
        }

        private uint U32(int offset)
        {
            if ((uint)(offset + 4) > (uint)_data.Length) throw new InvalidDataException("The HMD data is truncated.");
            return BitConverter.ToUInt32(_data, offset);
        }

        // Packet layout: Size, vertex-index offsets, packed-UV offsets
        // (uint16: low byte U, high byte V; null = flat untextured packet),
        // RGB-triple offsets (null = no colour data), and the TPAGE word
        // offset (-1 if none).
        // Verified against the Meditor .PLY/.MAT sources of IO301_0/A.HMD
        // (types 0x49/0x4D/0x51/0x55) and KENK206/A.HMD (types
        // 0x09/0x0D/0x11/0x15). The 0x40 bit marks packets that carry
        // colour data; the uncoloured 0x0X variants leave the texture
        // unmodulated.
        private static (int Size, int[] VertexOffsets, int[]? UvOffsets, int[]? ColorOffsets, int TpageOffset)? PacketLayout(byte type)
        {
            // Standard SCE HMD category-0 polygon packets. Driver flags occupy
            // the upper bits; the low byte describes the GPU packet layout.
            return type switch
            {
                0x08 => (12, new[] { 6, 8, 10 }, null, new[] { 0 }, -1),
                0x09 => (20, new[] { 14, 16, 18 }, new[] { 0, 4, 8 }, null, 6),
                0x0A => (20, new[] { 14, 16, 18 }, null, new[] { 0 }, -1),
                0x0C => (16, new[] { 6, 10, 14 }, null, new[] { 0 }, -1),
                0x0D => (24, new[] { 14, 18, 22 }, new[] { 0, 4, 8 }, null, 6),
                0x0E => (24, new[] { 14, 18, 22 }, null, new[] { 0 }, -1),
                0x10 => (16, new[] { 6, 8, 10, 12 }, null, new[] { 0 }, -1),
                0x11 => (24, new[] { 16, 18, 20, 22 }, new[] { 0, 4, 8, 12 }, null, 6),
                0x12 => (28, new[] { 18, 20, 22, 24 }, null, new[] { 0 }, -1),
                0x14 => (20, new[] { 6, 10, 14, 18 }, null, new[] { 0 }, -1),
                0x15 => (28, new[] { 14, 18, 22, 26 }, new[] { 0, 4, 8, 12 }, null, 6),
                0x16 => (32, new[] { 18, 22, 26, 30 }, null, new[] { 0 }, -1),
                0x49 => (20, new[] { 14, 16, 18 }, new[] { 4, 8, 12 }, new[] { 0 }, 10),
                0x4D => (28, new[] { 22, 24, 26 }, new[] { 12, 16, 20 }, new[] { 0, 4, 8 }, 18),
                0x50 => (12, new[] { 4, 6, 8, 10 }, null, new[] { 0 }, -1),
                0x51 => (24, new[] { 14, 18, 20, 22 }, new[] { 4, 8, 12, 16 }, new[] { 0 }, 10),
                0x54 => (24, new[] { 16, 18, 20, 22 }, null, new[] { 0 }, -1),
                0x55 => (36, new[] { 26, 30, 32, 34 }, new[] { 16, 20, 24, 28 }, new[] { 0, 4, 8, 12 }, 22),
                _ => null
            };
        }

        private List<HmdMeshPart> DecodeMeshParts(Func<int, int>? pageMapper = null)
        {
            var result = new List<HmdMeshPart>();
            foreach (uint rawBlock in BlockPointers)
            {
                if (rawBlock == 0 || rawBlock == 0xFFFFFFFF) continue;
                int primitive = WordPointer(rawBlock);
                int guard = 0;
                while (primitive >= 0 && guard++ < 256)
                {
                    uint next = U32(primitive);
                    int header = WordPointer(U32(primitive + 4));
                    int typeCount = (int)(U32(primitive + 8) & 0x7FFFFFFF);
                    if (typeCount < 0 || typeCount > 256) throw new InvalidDataException("The HMD primitive type count is invalid.");
                    int headerSize = (int)U32(header);
                    if (headerSize < 2) throw new InvalidDataException("The HMD model primitive has no polygon/vertex header.");
                    int polygonTop = WordPointer(U32(header + 4));
                    int vertexTop = WordPointer(U32(header + 8));
                    var faces = new List<RenderFace>();
                    int maximumVertex = -1;
                    for (int t = 0; t < typeCount; t++)
                    {
                        int descriptor = primitive + 12 + t * 12;
                        uint typeWord = U32(descriptor);
                        uint countSize = U32(descriptor + 4);
                        int polygonCount = (int)((countSize >> 16) & 0x7FFF);
                        uint polygonIndex = U32(descriptor + 8) & 0x00FFFFFF;
                        var layoutNullable = PacketLayout((byte)typeWord);
                        if (layoutNullable == null || polygonCount == 0) continue;
                        var layout = layoutNullable.Value;
                        int packet = checked(polygonTop + (int)polygonIndex * 4);
                        // Non-polygon primitives (lights, items, skeletons) reuse the same
                        // descriptor shape; a packet range that runs past the file means this
                        // descriptor is not a polygon stream, so skip it instead of failing.
                        if (packet < 0 || (long)packet + (long)polygonCount * layout.Size > _data.Length) continue;
                        int numVerts = layout.VertexOffsets.Length;
                        Color[]? PacketColors(int pkt)
                        {
                            if (layout.ColorOffsets == null) return null;
                            if (layout.ColorOffsets.Length == 1)
                            {
                                int o = pkt + layout.ColorOffsets[0];
                                return Enumerable.Repeat(Color.FromArgb(255, _data[o], _data[o + 1], _data[o + 2]), numVerts).ToArray();
                            }
                            return layout.ColorOffsets
                                .Select(o => Color.FromArgb(255, _data[pkt + o], _data[pkt + o + 1], _data[pkt + o + 2]))
                                .ToArray();
                        }
                        for (int p = 0; p < polygonCount; p++, packet += layout.Size)
                        {
                            int[] indices = layout.VertexOffsets.Select(o => (int)U16(packet + o)).ToArray();
                            maximumVertex = Math.Max(maximumVertex, indices.Max());
                            Color[]? colors = PacketColors(packet);
                            if (layout.UvOffsets == null)
                            {
                                Color[]? flat = colors;
                                if (indices.Length == 3)
                                    faces.Add(new RenderFace(indices, Enumerable.Repeat(Vector2.Zero, 3).ToArray(), 0, -1, flat?.Take(3).ToArray()));
                                else
                                {
                                    faces.Add(new RenderFace(new[] { indices[0], indices[1], indices[2] },
                                        Enumerable.Repeat(Vector2.Zero, 3).ToArray(), 0, -1, flat == null ? null : new[] { colors![0], colors[1], colors[2] }));
                                    faces.Add(new RenderFace(new[] { indices[3], indices[2], indices[1] },
                                        Enumerable.Repeat(Vector2.Zero, 3).ToArray(), 0, -1, flat == null ? null : new[] { colors![3], colors[2], colors[1] }));
                                }
                                continue;
                            }
                            // Packed UV: low byte U, high byte V.
                            Vector2[] uvs = layout.UvOffsets.Select(o =>
                            {
                                ushort w = U16(packet + o);
                                return new Vector2((byte)(w & 0xFF), (byte)(w >> 8));
                            }).ToArray();
                            int tpageX = layout.TpageOffset >= 0 ? U16(packet + layout.TpageOffset) & 0xF : 0;
                            byte page = (byte)(pageMapper != null ? pageMapper(tpageX) : tpageX);
                            // Clut is unused by 16bpp TIMs; pass 0 (atlas slot selects the TIM).
                            if (indices.Length == 3)
                                faces.Add(new RenderFace(indices, uvs, page, 0, colors));
                            else
                            {
                                faces.Add(new RenderFace(new[] { indices[0], indices[1], indices[2] },
                                    new[] { uvs[0], uvs[1], uvs[2] }, page, 0, colors == null ? null : new[] { colors[0], colors[1], colors[2] }));
                                faces.Add(new RenderFace(new[] { indices[3], indices[2], indices[1] },
                                    new[] { uvs[3], uvs[2], uvs[1] }, page, 0, colors == null ? null : new[] { colors[3], colors[2], colors[1] }));
                            }
                        }
                    }
                    if (maximumVertex >= 0 && maximumVertex < 65536 && faces.Count > 0)
                    {
                        var vertices = new Vector3[maximumVertex + 1];
                        for (int i = 0; i < vertices.Length; i++)
                        {
                            int v = vertexTop + i * 8;
                            if (v + 8 > _data.Length) throw new InvalidDataException("The HMD vertex section is truncated.");
                            vertices[i] = new Vector3(BitConverter.ToInt16(_data, v), BitConverter.ToInt16(_data, v + 2), BitConverter.ToInt16(_data, v + 4));
                        }
                        var renderFaces = faces;
                        var part = new RenderPart(vertices, renderFaces);
                        part.ApplyTransform(Matrix4x4.Identity);
                        result.Add(new HmdMeshPart(vertexTop, part));
                    }
                    if (next == 0xFFFFFFFF || next == 0) break;
                    primitive = WordPointer(next);
                }
            }
            if (result.Count == 0) throw new InvalidDataException("No supported standard polygon primitives were found in this HMD.");
            return result;
        }

        public List<RenderPart> CreateRenderParts(Func<int, int>? pageMapper = null) =>
            DecodeMeshParts(pageMapper).Select(x => x.RenderPart).ToList();

        // HMD polygon packets carry topology, UVs, colours and texture-page state in fixed layouts.
        // OBJ replacement therefore updates positions only and requires the exported topology to stay
        // intact. This makes multipart HMD editing useful without rebuilding unrelated primitive,
        // animation, light or skeleton blocks in the same container.
        public void ExportObj(string path, int selectedPart = -1)
        {
            List<HmdMeshPart> parts = DecodeMeshParts();
            if (selectedPart >= parts.Count)
                throw new InvalidDataException("The selected HMD part no longer exists.");
            IEnumerable<int> indices = selectedPart >= 0 ? new[] { selectedPart } : Enumerable.Range(0, parts.Count);
            using var writer = new StreamWriter(path, false, new UTF8Encoding(false));
            writer.WriteLine("# Survivor HMD: one object per polygon primitive; edit positions without changing topology");
            int vertexBase = 1, normalBase = 1, textureBase = 1;
            foreach (int partIndex in indices)
            {
                RenderPart part = parts[partIndex].RenderPart;
                writer.WriteLine($"o part_{partIndex:D2}");
                foreach (Vector3 position in part.LocalVertices)
                    writer.WriteLine(FormattableString.Invariant(
                        $"v {position.X / 1000f:R} {position.Y / 1000f:R} {position.Z / 1000f:R}"));
                foreach (Vector3 normal in part.Normals)
                    writer.WriteLine(FormattableString.Invariant($"vn {normal.X:R} {normal.Y:R} {normal.Z:R}"));
                foreach (RenderFace face in part.Faces)
                    foreach (Vector2 uv in face.UV)
                        writer.WriteLine(FormattableString.Invariant($"vt {uv.X / 256f:R} {1f - uv.Y / 256f:R}"));

                int nextTexture = textureBase;
                foreach (RenderFace face in part.Faces)
                {
                    if (face.Indices.Length != 3 || face.UV.Length != 3)
                        throw new InvalidDataException($"HMD part {partIndex} contains a non-triangle render face.");
                    writer.Write("f");
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int local = face.Indices[corner];
                        if ((uint)local >= (uint)part.LocalVertices.Length)
                            throw new InvalidDataException($"HMD part {partIndex} contains an invalid vertex index.");
                        writer.Write($" {vertexBase + local}/{nextTexture++}/{normalBase + local}");
                    }
                    writer.WriteLine();
                }
                vertexBase += part.LocalVertices.Length;
                normalBase += part.Normals.Length;
                textureBase = nextTexture;
            }
        }

        public void ReplaceFromObj(string path, int selectedPart = -1)
        {
            var obj = new WavefrontObjFile(path);
            List<HmdMeshPart> targets = DecodeMeshParts();
            if (selectedPart >= targets.Count)
                throw new InvalidDataException("The selected HMD part no longer exists.");
            if (selectedPart >= 0 && obj.Objects.Count != 1)
                throw new InvalidDataException("A selected-part HMD replacement must contain exactly one OBJ object.");
            if (selectedPart < 0 && obj.Objects.Count != targets.Count)
                throw new InvalidDataException($"Expected {targets.Count} OBJ objects, one per HMD part; found {obj.Objects.Count}.");
            int expectedVertices = selectedPart >= 0
                ? targets[selectedPart].RenderPart.LocalVertices.Length
                : targets.Sum(p => p.RenderPart.LocalVertices.Length);
            if (obj.Vertices.Count != expectedVertices)
                throw new InvalidDataException(
                    $"The OBJ must retain all {expectedVertices} exported HMD vertices; found {obj.Vertices.Count}.");

            int vertexCursor = 0;
            for (int objectIndex = 0; objectIndex < obj.Objects.Count; objectIndex++)
            {
                int targetIndex = selectedPart >= 0 ? selectedPart : objectIndex;
                HmdMeshPart target = targets[targetIndex];
                var group = obj.Objects[objectIndex];
                if (group.Quads.Count != 0)
                    throw new InvalidDataException($"OBJ part {objectIndex} contains quads; keep the exported triangle topology.");
                if (group.Triangles.Count == 0)
                    throw new InvalidDataException($"OBJ part {objectIndex} contains no triangles.");

                int[] referenced = group.Triangles
                    .SelectMany(t => new[] { t.a.Vertex, t.b.Vertex, t.c.Vertex })
                    .ToArray();
                int vertexCount = target.RenderPart.LocalVertices.Length;
                int first = vertexCursor, last = first + vertexCount - 1;
                if (referenced.Any(v => v < first || v > last))
                    throw new InvalidDataException($"OBJ part {objectIndex} refers to a vertex outside its object range.");

                static (int A, int B, int C) Canonical(int a, int b, int c)
                {
                    if (b <= a && b <= c) return (b, c, a);
                    if (c <= a && c <= b) return (c, a, b);
                    return (a, b, c);
                }
                var expectedFaces = target.RenderPart.Faces
                    .Select(f => Canonical(f.Indices[0], f.Indices[1], f.Indices[2]))
                    .OrderBy(f => f.A).ThenBy(f => f.B).ThenBy(f => f.C).ToArray();
                var incomingFaces = group.Triangles
                    .Select(t => Canonical(t.a.Vertex - first, t.b.Vertex - first, t.c.Vertex - first))
                    .OrderBy(f => f.A).ThenBy(f => f.B).ThenBy(f => f.C).ToArray();
                if (!expectedFaces.SequenceEqual(incomingFaces))
                    throw new InvalidDataException(
                        $"OBJ part {objectIndex} changed polygon topology. HMD replacement supports position edits while preserving exported faces.");

                for (int i = 0; i < vertexCount; i++)
                {
                    WavefrontObjFile.Vertex position = obj.Vertices[first + i];
                    WriteVertex(target.VertexTop, i, position.x * 1000.0, position.y * 1000.0, position.z * 1000.0,
                        $"OBJ part {objectIndex}, vertex {i + 1}");
                }
                vertexCursor += vertexCount;
            }
        }

        public void ReplaceFromHmd(SurvivorHmd incoming, int selectedPart = -1)
        {
            List<HmdMeshPart> targets = DecodeMeshParts();
            List<HmdMeshPart> sources = incoming.DecodeMeshParts();
            if (selectedPart >= targets.Count)
                throw new InvalidDataException("The selected HMD part no longer exists.");
            if (selectedPart < 0 && sources.Count != targets.Count)
                throw new InvalidDataException($"The replacement HMD has {sources.Count} mesh parts; expected {targets.Count}.");
            IEnumerable<(HmdMeshPart Target, HmdMeshPart Source, int Index)> replacements;
            if (selectedPart >= 0)
            {
                int sourceIndex = sources.Count == 1 ? 0 : selectedPart;
                if (sourceIndex >= sources.Count)
                    throw new InvalidDataException("The replacement HMD does not contain the selected part.");
                replacements = new[] { (targets[selectedPart], sources[sourceIndex], selectedPart) };
            }
            else
            {
                replacements = targets.Select((target, index) => (target, sources[index], index));
            }
            foreach ((HmdMeshPart target, HmdMeshPart source, int index) in replacements)
            {
                Vector3[] vertices = source.RenderPart.LocalVertices;
                if (vertices.Length != target.RenderPart.LocalVertices.Length)
                    throw new InvalidDataException(
                        $"HMD part {index} has {vertices.Length} vertices; expected {target.RenderPart.LocalVertices.Length}.");
                for (int i = 0; i < vertices.Length; i++)
                    WriteVertex(target.VertexTop, i, vertices[i].X, vertices[i].Y, vertices[i].Z,
                        $"HMD part {index}, vertex {i + 1}");
            }
        }

        private void WriteVertex(int vertexTop, int index, double x, double y, double z, string context)
        {
            static short Coordinate(double value, string context)
            {
                if (!double.IsFinite(value)) throw new InvalidDataException($"{context} is not finite.");
                double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
                if (rounded < short.MinValue || rounded > short.MaxValue)
                    throw new InvalidDataException($"{context} is outside the HMD signed 16-bit coordinate range.");
                return (short)rounded;
            }
            int offset = checked(vertexTop + index * 8);
            if (offset < 0 || offset + 8 > _data.Length)
                throw new InvalidDataException("The HMD vertex section is truncated.");
            short[] coordinates =
            {
                Coordinate(x, context + " X"), Coordinate(y, context + " Y"), Coordinate(z, context + " Z")
            };
            for (int axis = 0; axis < 3; axis++)
            {
                byte[] bytes = BitConverter.GetBytes(coordinates[axis]);
                _data[offset + axis * 2] = bytes[0];
                _data[offset + axis * 2 + 1] = bytes[1];
            }
        }

        // Maps a polygon's (ordered) vertex-index key to the texture-page slot
        // its packet samples. Used by the PLY/MAT fallback, which has no TPAGE
        // word of its own. Never throws: malformed primitives are skipped.
        public Dictionary<string, int> BuildTexturePageMap(Func<int, int>? pageMapper = null)
        {
            var map = new Dictionary<string, int>(StringComparer.Ordinal);
            try
            {
                foreach (uint rawBlock in BlockPointers)
                {
                    if (rawBlock == 0 || rawBlock == 0xFFFFFFFF) continue;
                    int primitive = WordPointer(rawBlock);
                    int guard = 0;
                    while (primitive >= 0 && guard++ < 256)
                    {
                        uint next = U32(primitive);
                        int header = WordPointer(U32(primitive + 4));
                        int typeCount = (int)(U32(primitive + 8) & 0x7FFFFFFF);
                        if (typeCount < 0 || typeCount > 256) break;
                        int polygonTop = WordPointer(U32(header + 4));
                        for (int t = 0; t < typeCount; t++)
                        {
                            int descriptor = primitive + 12 + t * 12;
                            if (descriptor + 12 > _data.Length) break;
                            var layoutNullable = PacketLayout((byte)U32(descriptor));
                            if (layoutNullable == null) continue;
                            var layout = layoutNullable.Value;
                            if (layout.UvOffsets == null || layout.TpageOffset < 0) continue;
                            int polygonCount = (int)((U32(descriptor + 4) >> 16) & 0x7FFF);
                            uint polygonIndex = U32(descriptor + 8) & 0x00FFFFFF;
                            int packet = polygonTop + (int)polygonIndex * 4;
                            if (packet < 0 || (long)packet + (long)polygonCount * layout.Size > _data.Length) continue;
                            int numVerts = layout.VertexOffsets.Length;
                            for (int p = 0; p < polygonCount; p++, packet += layout.Size)
                            {
                                var key = new StringBuilder();
                                for (int i = 0; i < numVerts; i++)
                                {
                                    if (i != 0) key.Append(',');
                                    key.Append(U16(packet + layout.VertexOffsets[i]));
                                }
                                int tpageX = U16(packet + layout.TpageOffset) & 0xF;
                                map[key.ToString()] = pageMapper != null ? pageMapper(tpageX) : tpageX;
                            }
                        }
                        if (next == 0xFFFFFFFF || next == 0) break;
                        primitive = WordPointer(next);
                    }
                }
            }
            catch { /* best effort */ }
            return map;
        }
    }
    private sealed record AnimationChoice(IEdd Edd, Emr Skeleton, int Bank, int AnimationIndex);

    // A CheckedListBox toggles a row whenever that row is clicked while already
    // selected (CheckOnClick only widens this to the first click too), which made
    // selecting a part for highlighting also hide it. Here a click toggles only
    // when it lands on the check box; anywhere else in the row just selects.
    private sealed class PartListBox : CheckedListBox
    {
        private const int WmLeftButtonDown = 0x0201;
        private const int WmLeftButtonDoubleClick = 0x0203;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg != WmLeftButtonDown && m.Msg != WmLeftButtonDoubleClick)
            {
                base.WndProc(ref m);
                return;
            }

            int raw = unchecked((int)(long)m.LParam);
            var click = new Point((short)(raw & 0xFFFF), (short)((raw >> 16) & 0xFFFF));
            int index = IndexFromPoint(click);
            bool onGlyph = index >= 0 && IsOnGlyph(index, click);
            bool wasChecked = index >= 0 && GetItemChecked(index);
            base.WndProc(ref m);
            if (index < 0) return;

            bool isChecked = GetItemChecked(index);
            if (!onGlyph)
            {
                // The row click flipped the box on its own: put it back.
                if (isChecked != wasChecked) SetItemChecked(index, wasChecked);
            }
            else if (isChecked == wasChecked)
            {
                // A first click on an unselected row only selects it, so the
                // check box itself has to be applied here.
                SetItemChecked(index, !wasChecked);
            }
        }

        private bool IsOnGlyph(int index, Point click)
        {
            // The glyph is drawn at the left of the row and is 13 device pixels at
            // 96 DPI; the text starts a few pixels to its right.
            Rectangle bounds = GetItemRectangle(index);
            int glyphWidth = (DeviceDpi * 13 / 96) + 3;
            return click.X >= bounds.Left && click.X < bounds.Left + glyphWidth;
        }
    }

    private sealed class RenderPart
    {
        public Vector3[] LocalVertices { get; }
        public Vector3[]? LocalNormals { get; }
        public Vector3[] Vertices { get; private set; }
        public Vector3[] Normals { get; private set; }
        public List<RenderFace> Faces { get; }
        public bool Visible { get; set; } = true;
        // Transform most recently applied, so a preview can re-project the local
        // vertices without asking the owner for it again.
        public Matrix4x4 Transform { get; private set; } = Matrix4x4.Identity;
        // Source group this part came from (PET: dominant bone index; -1 = whole).
        public int Group { get; init; } = -1;

        public RenderPart(Vector3[] localVertices, List<RenderFace> faces, Vector3[]? localNormals = null)
        {
            LocalVertices = localVertices;
            LocalNormals = localNormals;
            Vertices = new Vector3[localVertices.Length];
            Normals = new Vector3[localVertices.Length];
            Faces = faces;
        }

        public void ApplyTransform(Matrix4x4 transform)
        {
            Transform = transform;
            for (int i = 0; i < LocalVertices.Length; i++)
            {
                Vector3 p = Vector3.Transform(LocalVertices[i], transform);
                Vertices[i] = p;
            }
            if (LocalNormals != null && LocalNormals.Length == Normals.Length)
            {
                for (int i = 0; i < Normals.Length; i++)
                {
                    Vector3 normal = Vector3.TransformNormal(LocalNormals[i], transform);
                    Normals[i] = normal.LengthSquared() == 0 ? Vector3.UnitY : Vector3.Normalize(normal);
                }
                return;
            }
            Array.Clear(Normals, 0, Normals.Length);
            foreach (RenderFace face in Faces)
            {
                if (face.Indices.Any(i => (uint)i >= (uint)Vertices.Length)) continue;
                Vector3 n = Vector3.Cross(Vertices[face.Indices[1]] - Vertices[face.Indices[0]], Vertices[face.Indices[2]] - Vertices[face.Indices[0]]);
                if (n.LengthSquared() == 0) continue;
                n = Vector3.Normalize(n);
                foreach (int index in face.Indices) Normals[index] += n;
            }
            for (int i = 0; i < Normals.Length; i++) if (Normals[i].LengthSquared() != 0) Normals[i] = Vector3.Normalize(Normals[i]);
        }
    }

    private sealed class ModelViewport : Control
    {
        private List<RenderPart> _parts = new();
        private float _yaw = -0.55f, _pitch = 0.25f, _zoom = 1;
        private Point _lastMouse;
        private bool _dragging;
        private Vector3 _center;
        private float _radius = 1;
        private bool _wireframe;
        private bool _smoothShading = true;
        private bool _texturesVisible = true;
        private IViewerTexture? _texture;
        private int _selectedPart = -1;
        private long _selectionStartTicks;
        private readonly System.Windows.Forms.Timer _selectionPulse = new() { Interval = 40 };
        private static readonly Color SelectionTint = Color.FromArgb(255, 255, 148, 48);

        public bool Wireframe { get => _wireframe; set { _wireframe = value; Invalidate(); } }
        public bool SmoothShading { get => _smoothShading; set { _smoothShading = value; Invalidate(); } }
        public bool TexturesVisible { get => _texturesVisible; set { _texturesVisible = value; Invalidate(); } }

        private bool _showGrid = true;
        public bool ShowGrid { get => _showGrid; set { _showGrid = value; Invalidate(); } }

        private bool _showBones;
        private List<Vector3> _joints = new();
        private List<int> _jointParents = new(); // -1 = root

        public bool ShowBones { get => _showBones; set { _showBones = value; Invalidate(); } }

        // Joint list in the same space as the rendered parts (PET joints are
        // Y-negated there). Pass null joints to hide the overlay.
        public void SetSkeleton(List<Vector3>? joints, List<int>? parents)
        {
            _joints = joints ?? new List<Vector3>();
            _jointParents = parents ?? new List<int>();
            Invalidate();
        }

        public ModelViewport()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(28, 30, 34);
            SetStyle(ControlStyles.ResizeRedraw, true);
            _selectionPulse.Tick += (_, _) =>
            {
                if (_selectedPart >= 0) Invalidate();
                else _selectionPulse.Stop();
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _selectionPulse.Dispose();
            base.Dispose(disposing);
        }

        // Blender-style active object: -1 means nothing is highlighted.
        public void SelectPart(int index)
        {
            if (index == _selectedPart) return;
            _selectedPart = index;
            _selectionStartTicks = Environment.TickCount64;
            if (index >= 0)
            {
                if (!_selectionPulse.Enabled) _selectionPulse.Start();
            }
            else
            {
                _selectionPulse.Stop();
            }
            Invalidate();
        }

        public void SetModel(List<RenderPart> parts, IViewerTexture? texture)
        {
            _parts = parts;
            _texture = texture;
            _selectedPart = -1;
            _selectionPulse.Stop();
            _joints.Clear();
            _jointParents.Clear();
            Vector3[] all = parts.SelectMany(x => x.Vertices).ToArray();
            if (all.Length > 0)
            {
                Vector3 min = all.Aggregate(Vector3.Min), max = all.Aggregate(Vector3.Max);
                _center = (min + max) / 2;
                _radius = Math.Max(1, Vector3.Distance(min, max) / 2);
            }
            ResetCamera();
        }

        public void SetPartVisible(int index, bool visible)
        {
            if ((uint)index < (uint)_parts.Count) _parts[index].Visible = visible;
            Invalidate();
        }

        public void RefitModel()
        {
            Vector3[] all = _parts.Where(x => x.Visible).SelectMany(x => x.Vertices).ToArray();
            if (all.Length == 0) return;
            Vector3 min = all.Aggregate(Vector3.Min), max = all.Aggregate(Vector3.Max);
            _center = (min + max) / 2;
            _radius = Math.Max(1, Vector3.Distance(min, max) / 2);
        }

        public void ResetCamera() { _yaw = ForwardYaw - 0.55f; _pitch = 0.25f; _zoom = 1; Invalidate(); }

        // Orthographic-ish presets for checking a port from one axis at a time.
        public void SetView(float yaw, float pitch) { _yaw = yaw; _pitch = Math.Clamp(pitch, -1.5f, 1.5f); Invalidate(); }

        // Each engine authors models facing a different axis: classic EMD/PLD face +X,
        // Survivor NAB/HMD face +Z and White Day PET faces -Z. Presets are expressed
        // relative to that axis so "Front" shows the character's face in every game.
        public float ForwardYaw { get; set; }

        public void SetViewPreset(float yawOffset, float pitch) => SetView(ForwardYaw + yawOffset, pitch);

        protected override void OnMouseDown(MouseEventArgs e) { _dragging = e.Button == MouseButtons.Left; _lastMouse = e.Location; Capture = _dragging; }
        protected override void OnMouseUp(MouseEventArgs e) { _dragging = false; Capture = false; }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_dragging)
            {
                _yaw += (e.X - _lastMouse.X) * 0.012f;
                _pitch = Math.Clamp(_pitch + (e.Y - _lastMouse.Y) * 0.012f, -1.5f, 1.5f);
                _lastMouse = e.Location;
                Invalidate();
            }
        }
        protected override void OnMouseWheel(MouseEventArgs e) { _zoom = Math.Clamp(_zoom * (e.Delta > 0 ? 1.12f : 0.89f), 0.08f, 12); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (_parts.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, "Open an EMD or PLD model", Font, ClientRectangle, Color.Gainsboro,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            Matrix4x4 rotation = Matrix4x4.CreateRotationY(_yaw) * Matrix4x4.CreateRotationX(_pitch);
            float scale = Math.Min(Width, Height) * 0.42f / _radius * _zoom;
            // The grid is painted first and the model bitmap is composited over it, so
            // the ground lines sit behind the character instead of across it.
            if (_showGrid)
                DrawGrid(e.Graphics, rotation, scale);
            int pixelCount = Math.Max(1, Width * Height);
            // Transparent but pre-blended with the background colour, so antialiased
            // edge pixels keep their old shade while the grid shows through.
            int[] pixels = Enumerable.Repeat(BackColor.ToArgb() & 0x00FFFFFF, pixelCount).ToArray();
            float[] depth = Enumerable.Repeat(float.PositiveInfinity, pixelCount).ToArray();
            int selectedPart = (uint)_selectedPart < (uint)_parts.Count ? _selectedPart : -1;
            // Pixels the selected part actually covers, filled during rasterisation
            // so the highlight follows the visible surfaces and stays occluded by
            // parts drawn in front of it.
            int[]? selectionMask = selectedPart >= 0 ? new int[pixelCount] : null;
            for (int partIndex = 0; partIndex < _parts.Count; partIndex++)
            {
                RenderPart part = _parts[partIndex];
                if (!part.Visible) continue;
                int[]? partMask = partIndex == selectedPart ? selectionMask : null;
                Vector3[] transformed = part.Vertices.Select(v => Vector3.Transform(v - _center, rotation)).ToArray();
                Vector3[] normals = part.Normals.Select(n => n.LengthSquared() == 0 ? Vector3.UnitZ : Vector3.Normalize(Vector3.TransformNormal(n, rotation))).ToArray();
                foreach (RenderFace face in part.Faces)
                {
                    if (face.Indices.Any(i => (uint)i >= (uint)transformed.Length)) continue;
                    Vector3 a = transformed[face.Indices[0]], b = transformed[face.Indices[1]], c = transformed[face.Indices[2]];
                    Vector3 normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
                    float light = Math.Clamp(0.25f + Math.Abs(Vector3.Dot(normal, Vector3.Normalize(new Vector3(-0.4f, -0.7f, -1)))) * 0.75f, 0, 1);
                    float[] lights = face.Indices.Select(i => SmoothShading
                        ? Math.Clamp(0.25f + Math.Abs(Vector3.Dot(normals[i], Vector3.Normalize(new Vector3(-0.4f, -0.7f, -1)))) * 0.75f, 0, 1)
                        : light).ToArray();
                    Vector3[] screen = face.Indices.Select(i => new Vector3(Width / 2f + transformed[i].X * scale,
                        Height / 2f + transformed[i].Y * scale, transformed[i].Z)).ToArray();
                    RasterTriangle(pixels, depth, screen, face, lights, ColorFromPart(partIndex), partMask);
                }
            }
            if (selectionMask != null)
                DrawSelection(pixels, selectionMask, SelectionPulseLevel());

            using (var bitmap = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
                var bits = bitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly, bitmap.PixelFormat);
                Marshal.Copy(pixels, 0, bits.Scan0, pixels.Length);
                bitmap.UnlockBits(bits);
                e.Graphics.DrawImageUnscaled(bitmap, 0, 0);
            }
            if (_showBones && _joints.Count > 0)
                DrawSkeleton(e.Graphics, rotation, scale);
            TextRenderer.DrawText(e.Graphics, "Drag: orbit   Wheel: zoom   Ctrl+R: reset   Ctrl+W: wireframe   Ctrl+B: bones", Font,
                new Point(10, Height - 26), Color.Silver);
        }

        // Ground grid on the model's lowest plane plus X/Z axes, drawn as an overlay
        // so orientation and size stay readable while porting between games.
        private void DrawGrid(Graphics g, Matrix4x4 rotation, float scale)
        {
            var visible = _parts.Where(p => p.Visible).ToArray();
            if (visible.Length == 0) return;
            // +Y renders lower on screen (feet), -Y renders higher (head), so the
            // grid must sit at maxY (the model's base) not minY (the head).
            float maxY = float.MinValue;
            foreach (var part in visible)
                foreach (var vertex in part.Vertices)
                    maxY = Math.Max(maxY, vertex.Y);
            if (maxY == float.MinValue) return;
            // Drop the grid a hair below the lowest vertex so the feet clearly
            // sit above it instead of the grid cutting through the model.
            maxY += Math.Max(1f, _radius * 0.02f);

            float extent = Math.Max(1f, _radius * 1.5f);
            float step = extent * 2f / 20f;

            PointF Project(Vector3 v)
            {
                Vector3 t = Vector3.Transform(v - _center, rotation);
                return new PointF(Width / 2f + t.X * scale, Height / 2f + t.Y * scale);
            }

            using var line = new Pen(Color.FromArgb(64, 150, 190, 240), 1f);
            using var axisX = new Pen(Color.FromArgb(170, 235, 90, 90), 1f);
            using var axisZ = new Pen(Color.FromArgb(170, 90, 130, 235), 1f);
            for (int i = -10; i <= 10; i++)
            {
                float offset = i * step;
                g.DrawLine(i == 0 ? axisZ : line,
                    Project(new Vector3(_center.X + offset, maxY, _center.Z - extent)),
                    Project(new Vector3(_center.X + offset, maxY, _center.Z + extent)));
                g.DrawLine(i == 0 ? axisX : line,
                    Project(new Vector3(_center.X - extent, maxY, _center.Z + offset)),
                    Project(new Vector3(_center.X + extent, maxY, _center.Z + offset)));
            }
        }

        private void DrawSkeleton(Graphics g, Matrix4x4 rotation, float scale)
        {
            var transformed = _joints.Select(v => Vector3.Transform(v - _center, rotation)).ToArray();
            var pts = new PointF[transformed.Length];
            for (int i = 0; i < transformed.Length; i++)
                pts[i] = new PointF(Width / 2f + transformed[i].X * scale, Height / 2f + transformed[i].Y * scale);
            using var bonePen = new Pen(Color.FromArgb(230, 90, 230, 130), 2f);
            using var jointFill = new SolidBrush(Color.FromArgb(230, 90, 230, 130));
            using var rootFill = new SolidBrush(Color.FromArgb(230, 255, 190, 80));
            for (int i = 0; i < pts.Length; i++)
            {
                int parent = i < _jointParents.Count ? _jointParents[i] : -1;
                if (parent >= 0 && parent < pts.Length)
                    g.DrawLine(bonePen, pts[parent], pts[i]);
            }
            for (int i = 0; i < pts.Length; i++)
            {
                bool isRoot = (i < _jointParents.Count ? _jointParents[i] : -1) < 0;
                int r = isRoot ? 5 : 3;
                g.FillEllipse(isRoot ? rootFill : jointFill, pts[i].X - r, pts[i].Y - r, r * 2, r * 2);
            }
        }

        private float SelectionPulseLevel()
        {
            double seconds = (Environment.TickCount64 - _selectionStartTicks) / 1000.0;
            return 0.5f - 0.5f * MathF.Cos((float)(seconds * 3.6));
        }

        // Soft tinted fill plus an outline around the selected part; both breathe
        // in and out so the selection reads like Blender's pulsing highlight.
        private void DrawSelection(int[] pixels, int[] mask, float pulse)
        {
            int w = Width, h = Height;
            int minX = w, minY = h, maxX = -1, maxY = -1;
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    if (mask[row + x] == 0) continue;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
            if (maxX < 0) return;

            float fillAlpha = 0.05f + 0.13f * pulse;
            float edgeAlpha = 0.55f + 0.45f * pulse;
            int x0 = Math.Max(0, minX - 1), x1 = Math.Min(w - 1, maxX + 1);
            int y0 = Math.Max(0, minY - 1), y1 = Math.Min(h - 1, maxY + 1);
            for (int y = y0; y <= y1; y++)
            {
                int row = y * w;
                for (int x = x0; x <= x1; x++)
                {
                    int index = row + x;
                    bool inside = mask[index] != 0;
                    bool edge = (x > 0 && (mask[index - 1] != 0) != inside)
                        || (x < w - 1 && (mask[index + 1] != 0) != inside)
                        || (y > 0 && (mask[index - w] != 0) != inside)
                        || (y < h - 1 && (mask[index + w] != 0) != inside);
                    if (edge) BlendPixel(pixels, index, SelectionTint, edgeAlpha);
                    else if (inside) BlendPixel(pixels, index, SelectionTint, fillAlpha);
                }
            }
        }

        private static void BlendPixel(int[] pixels, int index, Color color, float alpha)
        {
            if (alpha <= 0) return;
            int dst = pixels[index];
            int dr = (dst >> 16) & 0xFF, dg = (dst >> 8) & 0xFF, db = dst & 0xFF;
            int r = (int)(dr + (color.R - dr) * alpha);
            int g = (int)(dg + (color.G - dg) * alpha);
            int b = (int)(db + (color.B - db) * alpha);
            pixels[index] = unchecked((int)0xFF000000) | (r << 16) | (g << 8) | b;
        }

        private void RasterTriangle(int[] pixels, float[] depth, Vector3[] p, RenderFace face, float[] lights, Color fallback, int[]? selectionMask = null)
        {
            if (Wireframe)
            {
                DrawWire(pixels, p, selectionMask != null ? SelectionTint.ToArgb() : Color.Gainsboro.ToArgb());
                return;
            }
            float area = Edge(p[0], p[1], p[2].X, p[2].Y);
            if (Math.Abs(area) < 0.001f) return;
            int minX = Math.Clamp((int)MathF.Floor(p.Min(v => v.X)), 0, Width - 1);
            int maxX = Math.Clamp((int)MathF.Ceiling(p.Max(v => v.X)), 0, Width - 1);
            int minY = Math.Clamp((int)MathF.Floor(p.Min(v => v.Y)), 0, Height - 1);
            int maxY = Math.Clamp((int)MathF.Ceiling(p.Max(v => v.Y)), 0, Height - 1);

            for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float w0 = Edge(p[1], p[2], px, py) / area;
                float w1 = Edge(p[2], p[0], px, py) / area;
                float w2 = 1 - w0 - w1;
                if (w0 < 0 || w1 < 0 || w2 < 0) continue;
                float z = w0 * p[0].Z + w1 * p[1].Z + w2 * p[2].Z;
                int index = y * Width + x;
                if (z >= depth[index]) continue;
                float light = w0 * lights[0] + w1 * lights[1] + w2 * lights[2];
                // Vertex colours (PSX RGB) modulate the texture or colour flat faces.
                float vr = 1f, vg = 1f, vb = 1f;
                bool hasVertexColor = face.VtColors is { Length: 3 };
                if (hasVertexColor)
                {
                    vr = (w0 * face.VtColors![0].R + w1 * face.VtColors[1].R + w2 * face.VtColors[2].R) / 255f;
                    vg = (w0 * face.VtColors[0].G + w1 * face.VtColors[1].G + w2 * face.VtColors[2].G) / 255f;
                    vb = (w0 * face.VtColors[0].B + w1 * face.VtColors[1].B + w2 * face.VtColors[2].B) / 255f;
                }
                Color flat = Color.FromArgb(255,
                    (int)(fallback.R * light * vr), (int)(fallback.G * light * vg), (int)(fallback.B * light * vb));

                Color color = flat;
                if (face.Clut < 0)
                {
                    depth[index] = z; pixels[index] = flat.ToArgb();
                    if (selectionMask != null) selectionMask[index] = 1;
                    continue;
                }
                IViewerTexture? tex = face.Texture ?? _texture;
                if (tex != null && TexturesVisible)
                {
                    int u = (int)MathF.Round(w0 * face.UV[0].X + w1 * face.UV[1].X + w2 * face.UV[2].X) + face.Page * 128;
                    int v = (int)MathF.Round(w0 * face.UV[0].Y + w1 * face.UV[1].Y + w2 * face.UV[2].Y);
                    u = ((u % tex.Width) + tex.Width) % tex.Width;
                    v = ((v % tex.Height) + tex.Height) % tex.Height;
                    try
                    {
                        uint argb = tex.GetPixel(u, v, face.Clut);
                        color = Color.FromArgb(unchecked((int)argb));
                        if (color.A == 0) continue;
                        color = Color.FromArgb(color.A,
                            (int)(color.R * light * vr), (int)(color.G * light * vg), (int)(color.B * light * vb));
                    }
                    catch
                    {
                        try { color = Color.FromArgb(unchecked((int)tex.GetPixel(u, v, face.Page))); }
                        catch { color = flat; }
                    }
                }
                depth[index] = z;
                pixels[index] = color.ToArgb();
                if (selectionMask != null) selectionMask[index] = 1;
            }
        }

        private void DrawWire(int[] pixels, Vector3[] p, int color)
        {
            for (int edge = 0; edge < 3; edge++)
            {
                int x0 = (int)p[edge].X, y0 = (int)p[edge].Y;
                int x1 = (int)p[(edge + 1) % 3].X, y1 = (int)p[(edge + 1) % 3].Y;
                int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1, dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1, error = dx + dy;
                while (true)
                {
                    if ((uint)x0 < (uint)Width && (uint)y0 < (uint)Height) pixels[y0 * Width + x0] = color;
                    if (x0 == x1 && y0 == y1) break;
                    int e2 = error * 2;
                    if (e2 >= dy) { error += dy; x0 += sx; }
                    if (e2 <= dx) { error += dx; y0 += sy; }
                }
            }
        }

        private static float Edge(Vector3 a, Vector3 b, float x, float y) => (x - a.X) * (b.Y - a.Y) - (y - a.Y) * (b.X - a.X);

        private static Color ColorFromPart(int index)
        {
            Color[] colors = { Color.SteelBlue, Color.IndianRed, Color.SeaGreen, Color.Goldenrod, Color.MediumPurple, Color.CadetBlue };
            return colors[index % colors.Length];
        }
    }
}
