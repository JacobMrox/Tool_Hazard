using System.Text.Json;

namespace Tool_Hazard.Updater
{
    /// <summary>A downloadable file attached to a GitHub release.</summary>
    internal sealed class ReleaseAsset
    {
        public required string Name { get; init; }
        public required string DownloadUrl { get; init; }
        public long Size { get; init; }
    }

    /// <summary>The subset of a GitHub release that the updater needs.</summary>
    internal sealed class ReleaseInfo
    {
        public required string TagName { get; init; }
        public string? Name { get; init; }
        public string? Body { get; init; }
        public required string HtmlUrl { get; init; }
        public DateTimeOffset? PublishedAt { get; init; }
        public bool Draft { get; init; }
        public bool Prerelease { get; init; }
        public IReadOnlyList<ReleaseAsset> Assets { get; init; } = Array.Empty<ReleaseAsset>();

        /// <summary>The release version parsed from the tag (null for non-version tags).</summary>
        public Version? Version => UpdateService.ParseVersion(TagName);

        /// <summary>The tag without its "v" prefix, for display.</summary>
        public string DisplayVersion => TagName.TrimStart('v', 'V');

        public static ReleaseInfo FromJson(JsonElement element)
        {
            var assets = new List<ReleaseAsset>();
            if (element.TryGetProperty("assets", out JsonElement assetsElement) &&
                assetsElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement asset in assetsElement.EnumerateArray())
                {
                    string? name = GetString(asset, "name");
                    string? url = GetString(asset, "browser_download_url");
                    if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(url))
                        continue;

                    assets.Add(new ReleaseAsset
                    {
                        Name = name,
                        DownloadUrl = url,
                        Size = asset.TryGetProperty("size", out JsonElement size) ? size.GetInt64() : 0
                    });
                }
            }

            return new ReleaseInfo
            {
                TagName = GetString(element, "tag_name") ?? "",
                Name = GetString(element, "name"),
                Body = GetString(element, "body"),
                HtmlUrl = GetString(element, "html_url") ?? UpdateService.ReleasesPage,
                PublishedAt = DateTimeOffset.TryParse(GetString(element, "published_at"), out DateTimeOffset published)
                    ? published
                    : null,
                Draft = element.TryGetProperty("draft", out JsonElement draft) && draft.GetBoolean(),
                Prerelease = element.TryGetProperty("prerelease", out JsonElement prerelease) && prerelease.GetBoolean(),
                Assets = assets
            };
        }

        private static string? GetString(JsonElement element, string property)
            => element.TryGetProperty(property, out JsonElement value) && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
    }
}
