$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../scripts/Versioning.ps1')
function Assert-Equal { param([string]$Name, $Expected, $Actual); if ($Expected -ne $Actual) { throw "$Name failed. Expected '$Expected', got '$Actual'." } }
function Assert-Throws { param([string]$Name, [scriptblock]$Action); try { & $Action } catch { return }; throw "$Name failed. Expected an exception." }

$stable = Get-TabPanelVersion -VersionTag 'v1.2.0'
Assert-Equal 'Stable version' '1.2.0' $stable.Version
Assert-Equal 'Stable versionName' '1.2.0' $stable.VersionName
Assert-Equal 'Stable versionCode' 100200099 $stable.VersionCode
Assert-Equal 'Stable prerelease flag' $false $stable.IsPrerelease

$rc = Get-TabPanelVersion -VersionTag 'v1.2.0-rc.2'
Assert-Equal 'RC versionName' '1.2.0-rc.2' $rc.VersionName
Assert-Equal 'RC versionCode' 100200042 $rc.VersionCode
Assert-Equal 'RC prerelease flag' $true $rc.IsPrerelease

$ciStable = Get-TabPanelVersion -VersionTag 'v1.2.0' -CiRunNumber 123
Assert-Equal 'Stable CI versionName' '1.2.1-ci.123' $ciStable.VersionName
Assert-Equal 'Stable CI versionCode' 100200166 $ciStable.VersionCode
$ciRc = Get-TabPanelVersion -VersionTag 'v1.2.0-rc.2' -CiRunNumber 123
Assert-Equal 'RC CI versionName' '1.2.0-ci.123' $ciRc.VersionName
Assert-Equal 'RC CI versionCode' 100200066 $ciRc.VersionCode

Assert-Throws 'Malformed tag' { Get-TabPanelVersion -VersionTag 'release-1.2' }
Assert-Throws 'Zero prerelease sequence' { Get-TabPanelVersion -VersionTag 'v1.2.0-rc.0' }
Assert-Throws 'Unsupported major version' { Get-TabPanelVersion -VersionTag 'v21.0.0' }

$manifest = Get-Content (Join-Path $PSScriptRoot '../android/AndroidManifest.xml') -Raw
if ($manifest -match 'android:version(Code|Name)=') { throw 'The tracked Android manifest must not duplicate version values.' }
Write-Host 'Versioning tests passed.'
