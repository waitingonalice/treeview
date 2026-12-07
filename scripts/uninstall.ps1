$ErrorActionPreference = "Stop"

$InstallDir = Join-Path $env:LOCALAPPDATA "Programs\tv"
$Normalized = $InstallDir.TrimEnd("\")

$Exe = Join-Path $InstallDir "tv.exe"
if (Test-Path $InstallDir) {
    Remove-Item -Recurse -Force $InstallDir
    Write-Host "Removed $Exe"
} else {
    Write-Host "tv.exe not found in $InstallDir"
}

$UserPath = [Environment]::GetEnvironmentVariable("Path", "User")
$Entries = @($UserPath -split ";" | Where-Object { $_ })
$Kept = @($Entries | Where-Object { $_.TrimEnd("\") -ine $Normalized })
if ($Kept.Count -ne $Entries.Count) {
    [Environment]::SetEnvironmentVariable("Path", ($Kept -join ";"), "User")
    Write-Host "Removed $InstallDir from your user PATH."
}

Write-Host "tv uninstalled." -ForegroundColor Green
