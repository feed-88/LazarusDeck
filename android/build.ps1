[CmdletBinding()]
param([int]$VersionCode = 0, [string]$VersionName, [string]$VersionTag)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $here
. (Join-Path $repoRoot 'scripts/Versioning.ps1')

if ($VersionCode -le 0 -or [string]::IsNullOrWhiteSpace($VersionName)) {
    if ($VersionCode -ne 0 -or -not [string]::IsNullOrWhiteSpace($VersionName)) { throw 'Pass both -VersionCode and -VersionName, or neither.' }
    $version = Get-TabPanelVersion -VersionTag $VersionTag
    $VersionCode = $version.VersionCode
    $VersionName = $version.VersionName
}

# Local builds use a debug key unless a persistent release key is configured
# through ANDROID_KEYSTORE_PATH, ANDROID_KEYSTORE_PASSWORD, ANDROID_KEY_ALIAS
# and ANDROID_KEY_PASSWORD environment variables.
$tools = Join-Path (Split-Path -Parent $repoRoot) 'lazarusdeck-tools'
$jdk = if ($env:JAVA_HOME) { $env:JAVA_HOME } else {
    $jdkDirectory = Get-ChildItem (Join-Path $tools 'jdk') -Directory | Select-Object -First 1
    if (-not $jdkDirectory) { throw 'JDK not found. Set JAVA_HOME or install it under ..\lazarusdeck-tools\jdk.' }
    $jdkDirectory.FullName
}
$sdk = if ($env:ANDROID_SDK_ROOT) { $env:ANDROID_SDK_ROOT } elseif ($env:ANDROID_HOME) { $env:ANDROID_HOME } else { Join-Path $tools 'sdk' }
$buildToolsRoot = Join-Path $sdk 'build-tools'
$buildTools = Get-ChildItem $buildToolsRoot -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1
if (-not $buildTools) { throw "Android Build Tools not found under $buildToolsRoot." }
$bt = $buildTools.FullName
$jar = Join-Path $sdk 'platforms\android-19\android.jar'
if (-not (Test-Path $jar)) { throw "Android SDK platform not found: $jar" }
$env:JAVA_HOME = $jdk

$out = Join-Path $here 'build'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out, (Join-Path $out 'classes') | Out-Null

# Inject versions into a generated manifest; never rewrite the tracked source.
$manifest = Get-Content (Join-Path $here 'AndroidManifest.xml') -Raw
if ($manifest -match 'android:version(Code|Name)=') { throw 'AndroidManifest.xml must remain version-neutral.' }
$versionAttributes = '<manifest android:versionCode="' + $VersionCode + '" android:versionName="' + $VersionName + '"'
$manifest = [regex]::Replace($manifest, '<manifest\b', $versionAttributes, 1)
$generatedManifest = Join-Path $out 'AndroidManifest.xml'
[IO.File]::WriteAllText($generatedManifest, $manifest, [Text.UTF8Encoding]::new($false))

& (Join-Path $bt 'aapt2.exe') compile --dir (Join-Path $here 'res') -o (Join-Path $out 'res.zip')
if ($LASTEXITCODE -ne 0) { throw 'aapt2 compile failed.' }
& (Join-Path $bt 'aapt2.exe') link -o (Join-Path $out 'app.apk') -I $jar --manifest $generatedManifest --min-sdk-version 19 --target-sdk-version 19 (Join-Path $out 'res.zip')
if ($LASTEXITCODE -ne 0) { throw 'aapt2 link failed.' }

$sourceFiles = Get-ChildItem (Join-Path $here 'src') -Recurse -Filter *.java | ForEach-Object FullName
& (Join-Path $jdk 'bin/javac.exe') -source 8 -target 8 -Xlint:-options -bootclasspath $jar -d (Join-Path $out 'classes') $sourceFiles
if ($LASTEXITCODE -ne 0) { throw 'javac failed.' }
$classFiles = Get-ChildItem (Join-Path $out 'classes') -Recurse -Filter *.class | ForEach-Object FullName
& (Join-Path $bt 'd8.bat') --lib $jar --min-api 19 --output $out $classFiles
if ($LASTEXITCODE -ne 0) { throw 'd8 failed.' }

Push-Location $out
try {
    & (Join-Path $jdk 'bin/jar.exe') uf app.apk classes.dex
    if ($LASTEXITCODE -ne 0) { throw 'Adding classes.dex to APK failed.' }
} finally { Pop-Location }

$keystorePath = $env:ANDROID_KEYSTORE_PATH
if ($keystorePath) {
    $required = @('ANDROID_KEYSTORE_PASSWORD', 'ANDROID_KEY_ALIAS', 'ANDROID_KEY_PASSWORD')
    foreach ($name in $required) {
        if ([string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($name))) { throw "Missing required environment variable: $name" }
    }
    if (-not (Test-Path $keystorePath)) { throw "Keystore not found: $keystorePath" }
    $ksArgs = @('--ks', $keystorePath, '--ks-pass', "pass:$env:ANDROID_KEYSTORE_PASSWORD", '--ks-key-alias', $env:ANDROID_KEY_ALIAS, '--key-pass', "pass:$env:ANDROID_KEY_PASSWORD")
} else {
    # Convenient for local testing only. Never distribute debug-signed APKs.
    $keystorePath = Join-Path $here 'debug.keystore'
    if (-not (Test-Path $keystorePath)) {
        & (Join-Path $jdk 'bin/keytool.exe') -genkeypair -keystore $keystorePath -storepass android -keypass android -alias key -keyalg RSA -keysize 2048 -validity 10000 -dname 'CN=LazarusDeck'
        if ($LASTEXITCODE -ne 0) { throw 'Debug keystore generation failed.' }
    }
    $ksArgs = @('--ks', $keystorePath, '--ks-pass', 'pass:android', '--ks-key-alias', 'key', '--key-pass', 'pass:android')
}

$alignedApk = Join-Path $out 'aligned.apk'
& (Join-Path $bt 'zipalign.exe') -f 4 (Join-Path $out 'app.apk') $alignedApk
if ($LASTEXITCODE -ne 0) { throw 'zipalign failed.' }
& (Join-Path $bt 'apksigner.bat') sign @ksArgs --out (Join-Path $here 'LazarusDeck.apk') $alignedApk
if ($LASTEXITCODE -ne 0) { throw 'apksigner failed.' }
Write-Host "OK -> $(Join-Path $here 'LazarusDeck.apk') ($VersionName, versionCode $VersionCode)"
