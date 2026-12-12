# Contributing to TabPanel / Contribuire a TabPanel

Thank you for considering a contribution! This document describes the development workflow currently supported by the repository.

Grazie per aver scelto di contribuire! Questo documento descrive il flusso di sviluppo attualmente supportato dal repository.

## Before you start / Prima di iniziare

- Read both [README.md](README.md) and [README.it.md](README.it.md) for the product overview and current limitations.
- Check existing [issues](https://github.com/feed-88/TabPanel/issues) and pull requests before starting substantial work.
- For security-sensitive findings, follow [SECURITY.md](SECURITY.md); do not open a public issue.

- Leggi [README.md](README.md) e [README.it.md](README.it.md) per conoscere il progetto e le limitazioni attuali.
- Prima di iniziare modifiche importanti, controlla le [issue](https://github.com/feed-88/TabPanel/issues) e le Pull Request esistenti.
- Per problemi di sicurezza, segui [SECURITY.md](SECURITY.md): non aprire una segnalazione pubblica.

## Development environment / Ambiente di sviluppo

The build and test workflow is Windows-based.

- Windows 64-bit.
- .NET SDK **10.0.404** (the version used by the CI workflows; see `pc/global.json`).
- For Android builds: JDK **17**, Android SDK platform **android-19**, and Android Build Tools **35.0.0**.
- PowerShell is used by the Android build script.

Il flusso di compilazione e test è basato su Windows.

- Windows a 64 bit.
- .NET SDK **10.0.404** (versione utilizzata dai workflow CI; vedi `pc/global.json`).
- Per compilare Android: JDK **17**, Android SDK platform **android-19** e Android Build Tools **35.0.0**.
- Lo script di compilazione Android utilizza PowerShell.

## Build / Compilazione

Run commands from the repository root unless stated otherwise.

Esegui i comandi dalla cartella principale del repository, salvo diversa indicazione.

### Windows application / Applicazione Windows

Restore dependencies, build Release and publish the self-contained x64 executable:

```powershell
dotnet restore pc/TabPanel.csproj
dotnet build pc/TabPanel.csproj --configuration Release --no-restore
dotnet publish pc/TabPanel.csproj --configuration Release --runtime win-x64 --self-contained true
```

The publish command creates the Windows output under `pc/bin/Release/net10.0-windows/win-x64/publish/`. The CI workflow validates the presence of `TabPanel.exe`.

Ripristina le dipendenze, compila in Release e pubblica l'eseguibile autonomo x64:

```powershell
dotnet restore pc/TabPanel.csproj
dotnet build pc/TabPanel.csproj --configuration Release --no-restore
dotnet publish pc/TabPanel.csproj --configuration Release --runtime win-x64 --self-contained true
```

L'output viene creato in `pc/bin/Release/net10.0-windows/win-x64/publish/`. Il workflow CI verifica la presenza di `TabPanel.exe`.

### Android application / Applicazione Android

The Android project is built by the repository script; it does not use Gradle. Install the Android SDK platform and build tools listed above. The script expects a sibling `tabpanel-tools` directory containing `jdk` and `sdk` folders, or the corresponding environment variables (`JAVA_HOME`, `ANDROID_SDK_ROOT` or `ANDROID_HOME`) to be configured.

For a local build, run:

```powershell
./android/build.ps1
```

The script writes `android/TabPanel.apk`. Without a configured release keystore it creates/uses a local debug keystore: that APK is for local testing only and must not be distributed as a release. The release workflow uses the repository's configured signing secrets and validates the signed APK.

Il progetto Android viene compilato tramite lo script del repository, senza Gradle. Installa la piattaforma Android SDK e i Build Tools indicati sopra. Lo script si aspetta una cartella `tabpanel-tools` adiacente al repository, contenente le cartelle `jdk` e `sdk`, oppure le corrispondenti variabili d'ambiente (`JAVA_HOME`, `ANDROID_SDK_ROOT` o `ANDROID_HOME`).

Per una compilazione locale:

```powershell
./android/build.ps1
```

Lo script genera `android/TabPanel.apk`. Se non è configurato un keystore di release, crea/utilizza un keystore debug locale: l'APK è soltanto per test e non deve essere distribuito come release. Il workflow di release utilizza i segreti di firma configurati nel repository e verifica la firma dell'APK.

## Tests / Test

Run the existing .NET unit-test project on Windows:

```powershell
dotnet test tests/TabPanel.Tests/TabPanel.Tests.csproj --configuration Release
```

The CI workflow runs this test command after building the Windows application. The Android workflow currently builds and validates the APK; it does not define an Android unit-test suite. Do not report Android unit tests as available unless such tests are added.

Esegui il progetto di test .NET esistente su Windows:

```powershell
dotnet test tests/TabPanel.Tests/TabPanel.Tests.csproj --configuration Release
```

Il workflow CI esegue questo comando dopo la compilazione dell'applicazione Windows. Il workflow Android attualmente compila e verifica l'APK; non definisce una suite di unit test Android. Non indicare test unitari Android come disponibili finché non saranno introdotti.

## Commits and pull requests / Commit e Pull Request

- Keep changes focused and avoid mixing unrelated work.
- Use concise commit messages with an imperative subject; prefixes such as `docs:`, `fix:`, `feat:` and `test:` are welcome. These prefixes are recommendations, not enforced repository rules.
- Open a pull request against `main`; explain the motivation, the user-visible impact and the implementation approach.
- Link related issues where applicable.
- Include the tests/build checks you ran and their results. If a check was not run, say so and explain why.
- Add screenshots for user-interface changes when useful.
- Do not include generated binaries, signing keys, passwords, tokens or other secrets.
- Keep README changes consistent in both English (`README.md`) and Italian (`README.it.md`) when product behavior or user instructions change.

- Mantieni le modifiche circoscritte ed evita di mescolare attività non correlate.
- Usa messaggi di commit brevi, con verbo all'imperativo; sono consigliati prefissi come `docs:`, `fix:`, `feat:` e `test:`. Sono convenzioni suggerite, non regole imposte dal repository.
- Apri una Pull Request verso `main`, spiegando motivazione, impatto visibile per l'utente e approccio adottato.
- Collega le issue pertinenti, se presenti.
- Indica i controlli di compilazione/test eseguiti e i relativi risultati. Se un controllo non è stato eseguito, dichiaralo e spiegane il motivo.
- Aggiungi screenshot per le modifiche all'interfaccia quando utili.
- Non includere binari generati, chiavi di firma, password, token o altri segreti.
- Mantieni coerenti README inglese (`README.md`) e italiano (`README.it.md`) quando cambiano funzionalità o istruzioni per gli utenti.

## Questions / Domande

For general questions, use the repository's public [GitHub issues](https://github.com/feed-88/TabPanel/issues). Do not use public issues to disclose security vulnerabilities.
