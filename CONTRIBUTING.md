# Contributing to LazarusDeck / Contribuire a LazarusDeck

Thank you for considering a contribution! This document describes the development workflow currently supported by the repository.

Grazie per aver scelto di contribuire! Questo documento descrive il flusso di sviluppo attualmente supportato dal repository.

## Before you start / Prima di iniziare

- Read both [README.md](README.md) and [README.it.md](README.it.md) for the product overview and current limitations.
- Check existing [issues](https://github.com/feed-88/LazarusDeck/issues) and pull requests before starting substantial work.
- For security-sensitive findings, follow [SECURITY.md](SECURITY.md); do not open a public issue.

- Leggi [README.md](README.md) e [README.it.md](README.it.md) per conoscere il progetto e le limitazioni attuali.
- Prima di iniziare modifiche importanti, controlla le [issue](https://github.com/feed-88/LazarusDeck/issues) e le Pull Request esistenti.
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

### Reproducible builds / Build riproducibili

Use the repository-root build.ps1 script to build one or both applications with version metadata derived from the same Git tag:

```powershell
./build.ps1 -VersionTag v1.2.0
./build.ps1 -VersionTag v1.2.0 -Target Windows
./build.ps1 -VersionTag v1.2.0 -Target Android
```

If -VersionTag is omitted, the script uses the latest available v* Git tag. Fetch tags before building a shallow clone. Release tags follow vMAJOR.MINOR.PATCH or vMAJOR.MINOR.PATCH-(alpha|beta|rc).N. The shared implementation is in scripts/Versioning.ps1; do not duplicate version calculations in build scripts or workflows.

The Windows executable receives the tag's numeric version as Version, AssemblyVersion and FileVersion, and the complete tag version as InformationalVersion. The Android build injects the matching versionCode and versionName into a generated manifest under android/build/; the tracked manifest remains version-neutral.

For Android, install JDK 17, Android SDK platform android-19 and Android Build Tools 35.0.0. Configure JAVA_HOME and ANDROID_SDK_ROOT (or ANDROID_HOME), or place the tools in the sibling lazarusdeck-tools/jdk and lazarusdeck-tools/sdk directories. The script writes android/LazarusDeck.apk.

Without a configured keystore, Android builds use a local debug key and are suitable only for testing. Never distribute a debug-signed APK as an update to a release-signed installation.

### Android release signing

### Firma delle release Android

GitHub Actions requires four repository secrets to sign CI APK artifacts and official releases with the same persistent key:

| Secret | Value |
|---|---|
| ANDROID_KEYSTORE_BASE64 | Base64-encoded contents of the release keystore file |
| ANDROID_KEYSTORE_PASSWORD | Keystore password |
| ANDROID_KEY_ALIAS | Alias of the signing key |
| ANDROID_KEY_PASSWORD | Password of the signing key |

Create or use the existing release keystore and keep a secure backup. Do not regenerate it between releases: Android updates must be signed with the same key. Convert the keystore to a single-line Base64 value in PowerShell:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes('C:\secure\lazarusdeck-release.keystore')) | Set-Clipboard
```

In GitHub, open Settings → Secrets and variables → Actions → New repository secret and add the four values above. Never commit the keystore, passwords or Base64 value to the repository. For local release-signed builds, set ANDROID_KEYSTORE_PATH, ANDROID_KEYSTORE_PASSWORD, ANDROID_KEY_ALIAS and ANDROID_KEY_PASSWORD in the build process environment; otherwise the script deliberately falls back to a debug key.

### Build version behavior / Comportamento delle versioni

Release tags are authoritative. The existing Android versionCode layout is preserved: alpha uses suffixes 1–19, beta 21–39, release candidates 41–59, CI snapshots 60–98, and stable releases 99 within each MAJOR.MINOR.PATCH block. CI snapshots after a stable tag target the next patch version; after a prerelease they follow that prerelease's numeric version. The version calculation and boundary checks are shared by local builds and GitHub Actions.

I tag di release sono autorevoli. La struttura esistente di Android versionCode resta invariata: alpha usa i suffissi 1–19, beta 21–39, release candidate 41–59, snapshot CI 60–98 e release stabili 99 all'interno di ogni blocco MAJOR.MINOR.PATCH. Dopo un tag stabile le snapshot CI passano alla patch successiva; dopo una prerelease seguono la relativa versione numerica. Calcolo e controlli dei limiti sono condivisi tra build locali e GitHub Actions.

## Tests / Test

Run the existing .NET unit-test project on Windows:

```powershell
dotnet test tests/TabPanel.Tests/TabPanel.Tests.csproj --configuration Release
```

The CI workflow runs this test command and the PowerShell versioning regression checks in tests/Versioning.Tests.ps1. The Android workflow currently builds and validates the APK; it does not define an Android unit-test suite. Do not report Android unit tests as available unless such tests are added.

Esegui il progetto di test .NET esistente su Windows:

```powershell
dotnet test tests/TabPanel.Tests/TabPanel.Tests.csproj --configuration Release
```

Il workflow CI esegue questo comando e i controlli di regressione PowerShell sul versionamento definiti in tests/Versioning.Tests.ps1. Il workflow Android attualmente compila e verifica l'APK; non definisce una suite di unit test Android. Non indicare test unitari Android come disponibili finché non saranno introdotti.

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


## Documentation maintenance / Manutenzione della documentazione

The documentation is part of every change, not a separate activity to postpone until a release.

- Read [docs/DEVELOPMENT_SPEC.md](docs/DEVELOPMENT_SPEC.md) before making architectural, security, compatibility or release-process changes.
- For every pull request, select exactly one documentation-impact option in [.github/pull_request_template.md](.github/pull_request_template.md).
- If user-facing behavior, installation, requirements, security warnings or limitations change, update both [README.md](README.md) and [README.it.md](README.it.md) in the same pull request.
- Update `CONTRIBUTING.md` when developer setup, build, tests, SDKs, signing or release procedures change. Update `SECURITY.md` when security policy or vulnerability-reporting guidance changes.
- Keep the two README files aligned in meaning and coverage. Do not document planned or unverified behavior.
- The [Documentation checks workflow](.github/workflows/documentation-check.yml) validates required README sections, reciprocal language links and the PR documentation declaration. It does not write or translate documentation automatically.
- If a change is internal-only, select the no-README option and explain why in the pull request.

La documentazione fa parte di ogni modifica: non è un'attività separata da rimandare alla release.

- Leggi [docs/DEVELOPMENT_SPEC.md](docs/DEVELOPMENT_SPEC.md) prima di modificare architettura, sicurezza, compatibilità o processo di rilascio.
- Per ogni Pull Request, seleziona esattamente un'opzione sull'impatto documentale nel [modello della PR](.github/pull_request_template.md).
- Se cambiano comportamento visibile, installazione, requisiti, avvertenze di sicurezza o limitazioni, aggiorna entrambi [README.md](README.md) e [README.it.md](README.it.md) nella stessa PR.
- Aggiorna `CONTRIBUTING.md` quando cambiano ambiente di sviluppo, build, test, SDK, firma o procedure di rilascio. Aggiorna `SECURITY.md` quando cambia la policy di sicurezza o la procedura di segnalazione delle vulnerabilità.
- Mantieni i due README allineati per significato e contenuti. Non documentare comportamenti pianificati o non verificati.
- Il [workflow di controllo documentale](.github/workflows/documentation-check.yml) verifica sezioni README obbligatorie, collegamenti reciproci tra le lingue e dichiarazione documentale della PR. Non scrive né traduce automaticamente la documentazione.
- Se una modifica è soltanto interna, seleziona l'opzione che esclude l'aggiornamento README e spiega il motivo nella Pull Request.


## Questions / Domande

For general questions, use the repository's public [GitHub issues](https://github.com/feed-88/LazarusDeck/issues). Do not use public issues to disclose security vulnerabilities.
