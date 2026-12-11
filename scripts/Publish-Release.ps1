<#
.SYNOPSIS
    Builds Tool Hazard from a git tag and publishes it as a GitHub release.

.DESCRIPTION
    Does locally what .github/workflows/release.yml does in CI, for when the
    workflow cannot run (for example when the tag points at a commit that is
    not reachable from the default branch).

    Requires the .NET SDK and a GitHub token with "contents: write" access.
    The token is read from $env:GITHUB_TOKEN, or from git's credential manager
    (the same credential "git push" uses).

.EXAMPLE
    .\scripts\Publish-Release.ps1 -Tag v1.0.1
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$Tag,

    [string]$Token = $env:GITHUB_TOKEN
)

$ErrorActionPreference = 'Stop'

$owner = 'mehrqarox'
$repo = 'Tool_Hazard'
$repoRoot = Split-Path $PSScriptRoot -Parent
$projectPath = Join-Path $repoRoot 'Tool Hazard.csproj'
$notesPath = Join-Path $repoRoot 'RELEASE_NOTES.md'

# --- Validate the tag against the project version -------------------------
[xml]$projectXml = [IO.File]::ReadAllText($projectPath)
$version = ($projectXml.Project.PropertyGroup | Where-Object { $_.Version }).Version
if ($version -ne $Tag.TrimStart('v')) {
    throw "Tag '$Tag' does not match <Version>$version</Version> in Tool Hazard.csproj."
}

if (-not (git -C $repoRoot tag -l $Tag)) {
    throw "Tag '$Tag' does not exist locally. Create it first: git tag $Tag"
}

# --- GitHub token ---------------------------------------------------------
if (-not $Token) {
    $env:GCM_INTERACTIVE = 'never'
    $credential = "protocol=https`nhost=github.com`n`n" | git credential fill
    $match = $credential | Select-String '^password=(.+)$'
    if ($match) { $Token = $match.Matches.Groups[1].Value }
}
if (-not $Token) {
    throw 'No GitHub token found. Set $env:GITHUB_TOKEN or sign in with git''s credential manager.'
}

$headers = @{ Authorization = "token $Token"; 'User-Agent' = 'Tool-Hazard-Release' }
$api = "https://api.github.com/repos/$owner/$repo"

# --- Build the tag in a clean worktree ------------------------------------
$worktree = Join-Path ([IO.Path]::GetTempPath()) "ToolHazard-release-$Tag"
if (Test-Path $worktree) { git -C $repoRoot worktree remove $worktree --force }
git -C $repoRoot worktree add $worktree $Tag | Out-Null

try {
    $publishDir = Join-Path $worktree 'publish'
    dotnet publish (Join-Path $worktree 'Tool Hazard.csproj') -c Release -r win-x64 --self-contained false -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }

    $zip = Join-Path ([IO.Path]::GetTempPath()) "ToolHazard-$Tag-win-x64.zip"
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
    Compress-Archive -Path (Join-Path $publishDir '*') -DestinationPath $zip
    Write-Host "Package: $zip"

    # --- Create (or reuse) the release ------------------------------------
    $release = $null
    try {
        $release = Invoke-RestMethod -Uri "$api/releases/tags/$Tag" -Headers $headers
    }
    catch {
        if (-not ($_.ErrorDetails.Message -match 'Not Found') -and
            -not ($_.Exception.Message -match '404')) { throw }
    }

    if (-not $release) {
        $payload = @{
            tag_name   = $Tag
            name       = "Tool Hazard $Tag"
            body       = [IO.File]::ReadAllText($notesPath)
            draft      = $false
            prerelease = $false
        } | ConvertTo-Json
        $release = Invoke-RestMethod -Method Post -Uri "$api/releases" -Headers $headers `
            -Body ([Text.Encoding]::UTF8.GetBytes($payload)) -ContentType 'application/json; charset=utf-8'
        Write-Host "Created release: $($release.html_url)"
    }
    else {
        Write-Host "Release already exists: $($release.html_url)"
    }

    # --- Upload the zip (replace an existing asset of the same name) ------
    $assetName = Split-Path $zip -Leaf
    $existing = $release.assets | Where-Object { $_.name -eq $assetName }
    if ($existing) {
        Invoke-RestMethod -Method Delete -Uri "$api/releases/assets/$($existing.id)" -Headers $headers | Out-Null
        Write-Host "Removed existing asset $assetName"
    }

    $upload = Invoke-RestMethod -Method Post `
        -Uri "https://uploads.github.com/repos/$owner/$repo/releases/$($release.id)/assets?name=$assetName" `
        -Headers $headers -InFile $zip -ContentType 'application/zip'
    Write-Host "Uploaded $($upload.name) ($([math]::Round($upload.size / 1MB, 2)) MB)"
    Write-Host "Download: $($upload.browser_download_url)"
}
finally {
    git -C $repoRoot worktree remove $worktree --force
}
