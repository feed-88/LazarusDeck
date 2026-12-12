# Shared TabPanel version calculation. Git tags are the release source of truth.
function Get-TabPanelVersion {
    [CmdletBinding()]
    param([string]$VersionTag, [ValidateRange(0, 2147483647)][int]$CiRunNumber = 0)

    if ([string]::IsNullOrWhiteSpace($VersionTag)) {
        $availableTags = @(git tag --list 'v*' --sort=-version:refname)
        if ($LASTEXITCODE -ne 0) { throw 'Unable to read Git tags. Fetch tags or pass -VersionTag explicitly.' }
        if ($availableTags.Count -gt 0) { $VersionTag = $availableTags[0] }
    }
    if ([string]::IsNullOrWhiteSpace($VersionTag)) { throw 'No version tag is available. Fetch a vMAJOR.MINOR.PATCH tag or pass -VersionTag.' }

    $pattern = '^v?(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-(alpha|beta|rc)\.(0|[1-9]\d*))?$'
    if ($VersionTag -notmatch $pattern) { throw "Invalid version tag '$VersionTag'. Use vMAJOR.MINOR.PATCH or vMAJOR.MINOR.PATCH-(alpha|beta|rc).N." }

    $major = [int]$Matches[1]; $minor = [int]$Matches[2]; $patch = [int]$Matches[3]
    $channel = $Matches[4]; $sequence = if ($Matches[5]) { [int]$Matches[5] } else { 0 }
    if ($channel -and ($sequence -lt 1 -or $sequence -gt 19)) { throw 'Pre-release sequence must be between 1 and 19 for alpha, beta, and rc.' }
    if ($major -gt 20 -or $minor -gt 999 -or $patch -gt 999) { throw 'Version components exceed the supported Android versionCode range.' }
    if ($major -gt 65534 -or $minor -gt 65534 -or $patch -gt 65534) { throw 'Version components exceed the .NET assembly version range.' }

    $isPrerelease = $false
    if ($CiRunNumber -gt 0) {
        # CI snapshots follow the latest prerelease; after stable, target next patch.
        if (-not $channel) { $patch++ }
        $versionName = "$major.$minor.$patch-ci.$CiRunNumber"
        $suffix = 60 + ($CiRunNumber % 39)
        $isPrerelease = $true
    } else {
        $versionName = "$major.$minor.$patch"; $suffix = 99
        if ($channel) {
            if ($sequence -lt 1 -or $sequence -gt 19) { throw 'Pre-release sequence must be between 1 and 19 for alpha, beta, and rc.' }
            $isPrerelease = $true
            $versionName = "$major.$minor.$patch-$channel.$sequence"
            $channelOffset = switch ($channel) { 'alpha' { 0 } 'beta' { 20 } 'rc' { 40 } }
            $suffix = $channelOffset + $sequence
        }
    }

    if ($patch -gt 999) { throw 'Calculated patch version exceeds the supported Android versionCode range.' }
    $version = "$major.$minor.$patch"
    $versionCode = ($major * 1000000 + $minor * 1000 + $patch) * 100 + $suffix
    if ($versionCode -gt 2100000000) { throw 'Android versionCode cannot exceed 2100000000.' }

    [pscustomobject]@{
        Version = $version
        VersionName = $versionName
        VersionCode = [int]$versionCode
        IsPrerelease = $isPrerelease
        SourceTag = $VersionTag
    }
}
