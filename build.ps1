[CmdletBinding()]
param(
    [ValidateSet('All', 'Windows', 'Android')]
    [string]$Target = 'All',
    [string]$VersionTag
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'scripts/Versioning.ps1')
$version = Get-TabPanelVersion -VersionTag $VersionTag
Write-Host "Building LazarusDeck $($version.VersionName) from $($version.SourceTag) (Android versionCode $($version.VersionCode))."

if ($Target -in @('All', 'Windows')) {
    $output = Join-Path $PSScriptRoot 'artifacts/windows'
    New-Item -ItemType Directory -Force $output | Out-Null
    dotnet publish (Join-Path $PSScriptRoot 'pc/TabPanel.csproj') --configuration Release --runtime win-x64 --self-contained true "-p:Version=$($version.Version)" "-p:AssemblyVersion=$($version.Version)" "-p:FileVersion=$($version.Version)" "-p:InformationalVersion=$($version.VersionName)" --output $output
    if ($LASTEXITCODE -ne 0) { throw 'Windows publish failed.' }
}
if ($Target -in @('All', 'Android')) {
    & (Join-Path $PSScriptRoot 'android/build.ps1') -VersionCode $version.VersionCode -VersionName $version.VersionName
    if ($LASTEXITCODE -ne 0) { throw 'Android build failed.' }
}
Write-Host "Build completed for LazarusDeck $($version.VersionName)."
