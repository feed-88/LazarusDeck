# LazarusDeck

**English** | [Italiano](README.it.md)

Turn an Android tablet (including older Android 4.4 devices) or an Android TV into a control panel for your Windows PC. Monitor system performance in real time, use your tablet as a remote touchpad and keyboard, control media playback, and launch installed games — all over your local network.

[**Download the latest release**](https://github.com/feed-88/LazarusDeck/releases/latest) · [Report a bug](https://github.com/feed-88/LazarusDeck/issues) · [MIT License](LICENSE)

**Project guidelines:** [Contributing](CONTRIBUTING.md) · [Security policy](SECURITY.md) · [Code of Conduct](CODE_OF_CONDUCT.md)

## Features

- **Live system monitoring** — CPU (including individual cores), GPU, RAM, network, disk activity and disk space. View current, average and maximum values, plus charts covering the last five minutes.
- **Remote input** — multitouch touchpad, Italian keyboard layout, media keys, pointer and scrolling options, and shortcuts.
- **Game launcher** — discover installed games from Steam (including libraries across multiple drives), Epic Games, EA app and GOG, browse a visual library with game covers and search, inspect game details (store, detection status and local install path when available), and launch games on the PC with one tap.
- **Connection status** — a shared top bar shows whether the Android device is connected to the PC and displays the PC name when available.
- **Customizable navigation** — collapse the sidebar to an icon-only layout or hide it on small screens. Your sidebar preference is remembered.
- **Settings and information** — choose a light or dark theme (saved on the device), configure dashboard tab visibility and reorder hardware widgets with up/down controls. Dashboard preferences are stored locally on each Android device and can be reset to the default layout. You can also view app information, developer details, GitHub repository and installed version.
- **Android TV support** — navigate the interface and control the PC using a TV remote.
- **Automatic PC discovery** — the Android app discovers the PC on the local network and can find it again if its IP address changes; a manual address option is also available.
- **Hardware sensors** — temperature, power and voltage readings through LibreHardwareMonitor or a supported NVIDIA GPU.
- **Lightweight Android client** — a full-screen WebView that displays the PC-hosted interface, with native Android pairing.

## How it works

LazarusDeck has two components:

1. **Windows agent** — a self-contained Windows application that hosts the local HTTP server, collects system statistics, handles remote input and scans supported game launchers.
2. **Android app** — discovers and connects to the PC over the local network, asks for the pairing PIN at startup, and displays the monitoring, control and game-launching pages in a WebView.

The PC and Android device must be connected to the same local network. No cloud service is required.

## Download and install

Get the latest version from the [GitHub Releases page](https://github.com/feed-88/LazarusDeck/releases/latest).

| File | Install on | Requirements |
|---|---|---|
| `LazarusDeck.exe` | Windows PC | Windows 64-bit |
| `LazarusDeck.apk` | Android tablet or Android TV | Android 4.4 or later |

The version number is included in the Git tag and release title, not in the downloaded file names.

### Windows PC

1. Download and run `LazarusDeck.exe` from the release.
2. When Windows Firewall prompts you, allow access on **private networks**.
3. LazarusDeck appears in the system tray, near the clock. Open its menu to launch the panel, manage the pairing PIN, or enable startup with Windows.
4. To change the pairing PIN, open **Gestione PIN** from the tray menu and choose **Regenerate PIN**. The new PIN is required for future pairings; devices already paired remain connected.

### Android tablet or TV

1. Download and install `LazarusDeck.apk` from the release. You may need to allow installation from unknown sources.
2. Launch LazarusDeck. It automatically searches for PCs running the agent on the local network.
3. Select your PC. If it is not listed, choose **Manual address** and enter `IP:8765`.
4. Enter the six-digit PIN shown by the Windows agent when the native Android pairing prompt appears. The PIN is requested at app startup, even if the device has been paired before; a saved token does not bypass this check.
5. After successful pairing, the app opens the panel. You can then use monitoring, touchpad, keyboard and game-launching features.

## Updates and new versions

Windows and Android installation files are generated automatically when a version tag is pushed. Both files are published on the [GitHub Releases page](https://github.com/feed-88/LazarusDeck/releases/latest).

The Git tag is the source of truth for release versioning. The shared versioning logic derives the Windows assembly/file/informational versions and the Android versionName/versionCode from that tag. The tracked Android manifest intentionally contains no hard-coded version.

CI builds use a distinct `-ci.N` version based on the latest version tag and the GitHub Actions run number, so test APKs and Windows artifacts can be identified separately from releases. Release tags follow semantic versioning in the `vMAJOR.MINOR.PATCH` format, with supported prerelease suffixes.

For a reproducible local build, use the repository-root PowerShell script on Windows:

```powershell
./build.ps1 -VersionTag v1.2.1
```

Omit `-VersionTag` to use the latest available version tag. Use `-Target Windows` or `-Target Android` to build only one platform. Android builds use a local debug key unless a persistent signing keystore is configured; debug-signed APKs are for testing only. Never distribute a debug-signed APK as an update to an installation signed with the release key. See [CONTRIBUTING.md](CONTRIBUTING.md) for Android SDK setup and release-signing configuration.

For normal use, simply download the two release files:

- **Windows:** `LazarusDeck.exe`
- **Android:** `LazarusDeck.apk`

## Pairing and PIN

The six-digit PIN shown by the Windows agent is used to pair Android devices. At startup, the Android app prompts for the PIN before loading the panel, including on devices that already have a saved pairing token.

LazarusDeck uses a single six-digit PIN for pairing; there are no separate PIN 1, PIN 2 or PIN 3 codes. Each paired installation has its own device identity and token. The Windows agent validates the token against the associated device. A device must pair again if its own token is revoked; changing the PIN does not invalidate existing device tokens.

To regenerate the PIN, open **Gestione PIN** from the Windows tray menu and select **Regenerate PIN**. The new PIN is used for devices paired from that point onward. Devices already associated remain authorized and do not need to pair again.

Failed PIN attempts are rate-limited per device and also by source address to make it harder to bypass the limit by changing device identifiers.

## Network and security

- LazarusDeck uses **unencrypted HTTP** on the local network. Use it only on a trusted network; pairing and CSRF protections do not encrypt LAN traffic.
- The Windows agent binds HTTP to loopback and selected private IPv4 LAN addresses, and UDP discovery only to the selected LAN addresses, instead of listening on every network interface. Selection is based on active Ethernet/Wi-Fi adapters with RFC 1918 IPv4 addresses; adapter names and VPNs are not inspected, and a default gateway is not required. Listeners are refreshed when Windows reports an address change.
- Remote control and game launching require a valid device pairing and token.
- PIN attempts are rate-limited: repeated failures trigger temporary throttling per device and per source address.
- Browser-based POST requests are checked for same-origin context and JSON content. The native Android pairing request has a narrowly scoped exception because it does not send browser Origin/Referer headers; it still requires the PIN and is rate-limited.
- The PIN reset endpoint requires a same-origin request and a loopback host/connection.
- Read-only web pages and the system statistics endpoint are accessible to devices on the same local network and do not require pairing.
- LazarusDeck has one pairing PIN. Regenerating it changes the code required for new pairings but does not revoke tokens or disconnect devices already paired.
- The Android app can launch only games discovered by the installed-game scan; it does not accept arbitrary commands or paths.

**Important:** do not expose LazarusDeck directly to the internet or use it on an untrusted network. HTTP traffic on the LAN is not encrypted, so use a trusted network. LAN selection is intentionally simple: active Ethernet/Wi-Fi adapters with RFC 1918 private IPv4 addresses are included, without inspecting adapter names or detecting VPNs. A VPN that exposes such an address through an Ethernet/Wi-Fi interface may therefore be included.

## Tests and development

The repository includes automated .NET tests for HTTP request parsing, security validation, pairing-related behavior and route handling. The Windows CI workflow runs the .NET test suite and versioning regression checks. Android CI builds and validates the APK; it is not an Android unit-test suite.

For build instructions, test commands, Android signing and contribution guidelines, see [CONTRIBUTING.md](CONTRIBUTING.md).

## Known limitations

- Windows does not allow remote control of elevated (administrator) windows, the lock screen or UAC prompts.
- Games launch in the currently logged-in Windows session; they cannot be started while the PC is locked.
- Game detection relies on launcher manifests and local installation registrations; future changes to those formats may require updates.
- LazarusDeck is not a desktop or game streaming solution. For streaming, consider tools such as Sunshine and Moonlight.

## License

LazarusDeck is released under the [MIT License](LICENSE).
