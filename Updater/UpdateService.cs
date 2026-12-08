using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Text.Json;

namespace Tool_Hazard.Updater
{
    /// <summary>
    /// Checks GitHub Releases for a newer Tool Hazard build, downloads it and
    /// hands the running install over to a small updater script that replaces
    /// the files once the app has exited.
    /// </summary>
    internal static class UpdateService
    {
        public const string Owner = "mehrqarox";
        public const string Repository = "Tool_Hazard";
        public const string ExecutableName = "Tool Hazard.exe";

        public static string ReleasesPage => $"https://github.com/{Owner}/{Repository}/releases";

        private static string ReleasesApi =>
            $"https://api.github.com/repos/{Owner}/{Repository}/releases?per_page=100";

        /// <summary>The version of the running executable (from the csproj &lt;Version&gt;).</summary>
        public static Version CurrentVersion { get; } = GetCurrentVersion();

        public static string CurrentVersionText
        {
            get
            {
                Version v = CurrentVersion;
                return v.Build >= 0 ? $"{v.Major}.{v.Minor}.{v.Build}" : $"{v.Major}.{v.Minor}";
            }
        }

        private static Version GetCurrentVersion()
        {
            Assembly assembly = Assembly.GetEntryAssembly() ?? typeof(UpdateService).Assembly;

            // Prefer the informational version (from <Version> in the csproj) because
            // AssemblyVersion is pinned so that user settings survive updates.
            string? informational = assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion;
            Version? parsed = ParseVersion(informational);
            if (parsed is not null)
                return parsed;

            Version? version = assembly.GetName().Version;
            if (version is null)
                return new Version(0, 0, 0);

            return version.Build < 0
                ? new Version(version.Major, version.Minor)
                : new Version(version.Major, version.Minor, version.Build, Math.Max(version.Revision, 0));
        }

        /// <summary>
        /// Parses a release tag such as "v1.2.3", "1.2.3.0" or "v1.2.3-beta1"
        /// into a comparable <see cref="Version"/>.
        /// </summary>
        public static Version? ParseVersion(string? tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return null;

            string text = tag.Trim();
            if (text.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                text = text[1..];

            // Drop pre-release / build metadata suffixes: 1.2.3-beta1 -> 1.2.3
            int suffix = text.IndexOfAny(new[] { '-', '+' });
            if (suffix >= 0)
                text = text[..suffix];

            return Version.TryParse(text, out Version? parsed) ? parsed : null;
        }

        /// <summary>True when <paramref name="latest"/> is a newer release than <paramref name="current"/>.</summary>
        public static bool IsNewer(Version latest, Version current)
        {
            static Version Normalize(Version v) => new(
                v.Major,
                v.Minor,
                Math.Max(v.Build, 0),
                Math.Max(v.Revision, 0));

            return Normalize(latest) > Normalize(current);
        }

        /// <summary>
        /// Returns the newest published (non-draft, non-prerelease) release. Releases are
        /// compared by version rather than by publish date so a late hotfix never hides a
        /// newer feature release.
        /// </summary>
        public static async Task<ReleaseInfo?> GetLatestReleaseAsync(
            HttpClient? client = null,
            CancellationToken cancellationToken = default)
        {
            bool ownsClient = client is null;
            client ??= CreateHttpClient();

            try
            {
                using HttpResponseMessage response = await client
                    .GetAsync(ReleasesApi, cancellationToken)
                    .ConfigureAwait(false);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;

                if (response.StatusCode == HttpStatusCode.Forbidden &&
                    response.Headers.TryGetValues("X-RateLimit-Remaining", out var remaining) &&
                    remaining.FirstOrDefault() == "0")
                {
                    throw new InvalidOperationException(
                        "The GitHub API rate limit was reached. Please try again later, " +
                        $"or download the latest release from {ReleasesPage}.");
                }

                response.EnsureSuccessStatusCode();

                using Stream stream = await response.Content
                    .ReadAsStreamAsync(cancellationToken)
                    .ConfigureAwait(false);
                using JsonDocument document = await JsonDocument
                    .ParseAsync(stream, cancellationToken: cancellationToken)
                    .ConfigureAwait(false);

                ReleaseInfo? best = null;
                Version? bestVersion = null;
                foreach (JsonElement element in document.RootElement.EnumerateArray())
                {
                    ReleaseInfo release = ReleaseInfo.FromJson(element);
                    if (release.Draft || release.Prerelease)
                        continue;

                    Version? version = release.Version;
                    if (version is null)
                        continue;

                    if (bestVersion is null || IsNewer(version, bestVersion))
                    {
                        best = release;
                        bestVersion = version;
                    }
                }

                return best;
            }
            finally
            {
                if (ownsClient)
                    client.Dispose();
            }
        }

        public static HttpClient CreateHttpClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd($"Tool-Hazard-Updater/{CurrentVersionText}");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        /// <summary>Picks the Windows x64 zip asset (falling back to any zip).</summary>
        public static ReleaseAsset? SelectAsset(ReleaseInfo release)
        {
            List<ReleaseAsset> zips = release.Assets
                .Where(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                .ToList();

            return zips.FirstOrDefault(a => a.Name.Contains("win-x64", StringComparison.OrdinalIgnoreCase))
                ?? zips.FirstOrDefault(a => a.Name.Contains("ToolHazard", StringComparison.OrdinalIgnoreCase))
                ?? zips.FirstOrDefault();
        }

        public static async Task DownloadAsync(
            ReleaseAsset asset,
            string destinationPath,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default)
        {
            using HttpClient client = CreateHttpClient();
            using HttpResponseMessage response = await client
                .GetAsync(asset.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            long? total = response.Content.Headers.ContentLength;
            await using Stream source = await response.Content
                .ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);
            await using var target = new FileStream(
                destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

            byte[] buffer = new byte[81920];
            long received = 0;
            int read;
            while ((read = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
            {
                await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                received += read;
                if (total is > 0)
                    progress?.Report((double)received / total.Value);
            }

            progress?.Report(1.0);
        }

        /// <summary>
        /// Extracts the downloaded release next to the updater script and starts the
        /// script. It waits for this process to exit, copies the new files over
        /// <paramref name="installDirectory"/> and relaunches the app. The caller is
        /// responsible for exiting the application afterwards.
        /// </summary>
        public static void StartApplyAndRestart(string archivePath, string installDirectory)
        {
            string workRoot = Path.Combine(Path.GetTempPath(), "ToolHazard-update", Guid.NewGuid().ToString("N"));
            string payload = Path.Combine(workRoot, "payload");
            Directory.CreateDirectory(payload);
            ZipFile.ExtractToDirectory(archivePath, payload, overwriteFiles: true);

            string source = FindExecutableRoot(payload);
            string target = installDirectory.TrimEnd(Path.DirectorySeparatorChar);

            string script = Path.Combine(workRoot, "apply-update.ps1");
            File.WriteAllText(script, ApplyScript);

            string arguments =
                $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\" " +
                $"-ProcessId {Environment.ProcessId} -Source \"{source}\" -Target \"{target}\" -ExeName \"{ExecutableName}\"";

            // Installing into a protected folder (Program Files) needs elevation.
            bool elevated = !CanWriteTo(target);
            var startInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = elevated ? arguments : "-WindowStyle Hidden " + arguments,
                UseShellExecute = elevated,
                CreateNoWindow = !elevated,
                WindowStyle = elevated ? ProcessWindowStyle.Normal : ProcessWindowStyle.Hidden
            };
            if (elevated)
                startInfo.Verb = "runas";

            Process.Start(startInfo);
        }

        private static bool CanWriteTo(string directory)
        {
            try
            {
                string probe = Path.Combine(directory, $".toolhazard-write-{Guid.NewGuid():N}.tmp");
                using (File.Create(probe, 1, FileOptions.DeleteOnClose)) { }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string FindExecutableRoot(string extracted)
        {
            if (File.Exists(Path.Combine(extracted, ExecutableName)))
                return extracted;

            string? exe = Directory.EnumerateFiles(extracted, ExecutableName, SearchOption.AllDirectories)
                .FirstOrDefault();
            if (exe is not null)
                return Path.GetDirectoryName(exe)!;

            throw new FileNotFoundException($"The update archive does not contain {ExecutableName}.");
        }

        /// <summary>
        /// Runs outside the app: waits for the process to exit, copies the payload
        /// over the install folder and relaunches it. On failure the old build is
        /// started again so the user is never left without a working tool.
        /// Logs to update.log next to this script.
        /// </summary>
        private const string ApplyScript = """
            param(
                [int]$ProcessId,
                [string]$Source,
                [string]$Target,
                [string]$ExeName
            )

            $ErrorActionPreference = 'Stop'
            $log = Join-Path $PSScriptRoot 'update.log'

            function Write-Log([string]$message) {
                "$(Get-Date -Format 's') $message" | Add-Content -LiteralPath $log
            }

            Write-Log "Waiting for Tool Hazard (PID $ProcessId) to exit."
            $deadline = (Get-Date).AddMinutes(3)
            while ((Get-Date) -lt $deadline) {
                if (-not (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue)) { break }
                Start-Sleep -Milliseconds 500
            }
            Start-Sleep -Milliseconds 800

            try {
                Write-Log "Copying update from '$Source' to '$Target'."
                Copy-Item -Path (Join-Path $Source '*') -Destination $Target -Recurse -Force
                Write-Log "Update copied successfully."
            }
            catch {
                Write-Log "Update failed: $_"
                Start-Process -FilePath (Join-Path $Target $ExeName)
                exit 1
            }

            Start-Process -FilePath (Join-Path $Target $ExeName)
            Remove-Item -LiteralPath $Source -Recurse -Force -ErrorAction SilentlyContinue
            """;
    }
}
