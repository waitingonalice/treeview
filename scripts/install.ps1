$ErrorActionPreference = "Stop"

# --- Configuration ---
$ToolName = "tv"
$InstallDir = "$env:LOCALAPPDATA\Programs\$ToolName"

# 1. Detect System Architecture
$Arch = switch ($env:PROCESSOR_ARCHITECTURE) {
    "AMD64" { "x64" }
    # "ARM64" { "arm64" }
    default { throw "Unsupported architecture: $env:PROCESSOR_ARCHITECTURE" }
}

# 2. Fetch Latest Release Tag from GitHub API
$ReleaseUrl = "https://api.github.com/repos/waitingonalice/treeview/releases/latest"
$LatestRelease = Invoke-RestMethod -Uri $ReleaseUrl
$Version = $LatestRelease.tag_name

# 3. Download and Extract Archive
$ZipName = "${ToolName}-win-${Arch}.zip"
$DownloadUrl = "https://github.com/waitingonalice/treeview/releases/download/$Version/$ZipName"

$TempZip = Join-Path $env:TEMP $ZipName

Write-Host "Downloading $ToolName $Version ($Arch)..."
Invoke-WebRequest -Uri $DownloadUrl -OutFile $TempZip

if (!(Test-Path $InstallDir)) {
    New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
}

Expand-Archive -Path $TempZip -DestinationPath $InstallDir -Force
Remove-Item $TempZip -Force

# 4. Update User PATH Environment Variable
$UserPath = [Environment]::GetEnvironmentVariable("Path", "User")
if ($UserPath -notlike "*$InstallDir*") {
    [Environment]::SetEnvironmentVariable("Path", "$UserPath;$InstallDir", "User")
    $env:Path += ";$InstallDir" # Update current session immediately
}

Write-Host "$ToolName installed successfully to $InstallDir!" -ForegroundColor Green
