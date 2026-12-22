# LazarusDeck Development Specification / Specifica di sviluppo

This document defines the development rules that keep LazarusDeck reliable, secure, maintainable and accurately documented. It is the reference for contributors and automated checks.

Questo documento definisce le regole di sviluppo per mantenere LazarusDeck affidabile, sicuro, manutenibile e documentato correttamente. È il riferimento per chi contribuisce al progetto e per i controlli automatici.

## 1. Product and architecture principles / Principi di prodotto e architettura

- Preserve the two-part product model: the Windows agent hosts the local service and the Android client provides the touch-oriented interface.
- Keep the product usable on supported older Android devices. Android 4.4 / API 19 is the documented minimum; do not raise it without an explicit compatibility decision and matching documentation.
- LazarusDeck is designed for a trusted local network and does not require a cloud service. Do not silently introduce cloud dependencies or external network exposure.
- Keep responsibilities clear between Windows, Android and the web interface. Avoid duplicating business rules or version calculations across components.
- Prefer small, focused changes that preserve existing user workflows unless a deliberate behavior change is part of the task.

- Preservare il modello composto da due parti: l'agente Windows ospita il servizio locale e il client Android fornisce l'interfaccia touch.
- Mantenere la compatibilità con i dispositivi Android meno recenti supportati. Android 4.4 / API 19 è il requisito minimo documentato: non elevarlo senza una decisione esplicita e il relativo aggiornamento della documentazione.
- LazarusDeck è progettato per una rete locale fidata e non richiede servizi cloud. Non introdurre silenziosamente dipendenze cloud o esposizione verso reti esterne.
- Mantenere chiare le responsabilità tra Windows, Android e interfaccia web. Evitare di duplicare regole applicative o calcoli delle versioni nei diversi componenti.
- Preferire modifiche piccole e circoscritte, preservando i flussi d'uso esistenti salvo quando un cambiamento intenzionale del comportamento fa parte dell'attività.

## 2. Security and network behavior / Sicurezza e comportamento di rete

- Treat all network input as untrusted. Validate request methods, paths, headers, origins, content types and payloads at the relevant boundary.
- Keep remote-control and game-launching operations protected by the established pairing/authentication mechanism. Do not add a new control endpoint that bypasses it.
- Preserve per-installation device identity and token revocation behavior. Any change to pairing, PIN handling, token lifetime or rate limiting requires security review and documentation.
- Keep browser-origin protections and the narrowly scoped native Android pairing flow intentional and covered by tests.
- The local HTTP connection is not encrypted. Never describe it as encrypted, safe on public Wi-Fi, or suitable for direct Internet exposure.
- Bind HTTP to loopback and selected private IPv4 LAN addresses, and UDP discovery only to selected private IPv4 LAN addresses; do not use wildcard binds. Select active Ethernet/Wi-Fi adapters with RFC 1918 private IPv4 addresses. Do not require a default gateway and do not inspect adapter names or attempt VPN detection. Refresh bindings after network-address changes. A VPN exposing an RFC 1918 address through an Ethernet/Wi-Fi interface may be included.
- Do not log PINs, authentication tokens, signing secrets or other credentials. Never commit secrets, keystores or generated credentials.

- Considerare non attendibili tutti i dati ricevuti dalla rete. Validare metodi HTTP, percorsi, header, origini, content type e payload nel punto di ingresso appropriato.
- Mantenere le operazioni di controllo remoto e avvio giochi protette dal meccanismo di pairing/autenticazione esistente. Non aggiungere endpoint di controllo che lo aggirino.
- Preservare identità dei dispositivi per installazione e revoca dei token. Ogni modifica a pairing, gestione PIN, durata dei token o rate limiting richiede una revisione di sicurezza e l'aggiornamento della documentazione.
- Mantenere intenzionali le protezioni sull'origine del browser e il flusso circoscritto di pairing nativo Android, coprendoli con test.
- La connessione HTTP locale non è cifrata. Non descriverla mai come cifrata, sicura su Wi-Fi pubblici o adatta all'esposizione diretta su Internet.
- Associare HTTP e discovery UDP a loopback e agli indirizzi IPv4 privati LAN selezionati; non utilizzare bind wildcard. Escludere tunnel e schede VPN/virtuali identificabili e aggiornare i bind dopo i cambi di indirizzo di rete. I controlli sui nomi delle schede sono euristici: non dichiarare che ogni driver VPN di terze parti sia identificabile se si presenta come una scheda Ethernet/Wi-Fi fisica.
- Non registrare nei log PIN, token di autenticazione, segreti di firma o altre credenziali. Non inserire nel repository segreti, keystore o credenziali generate.

## 3. Compatibility and user experience / Compatibilità ed esperienza utente

- Keep Windows and Android behavior aligned with the documented feature set and supported environments.
- Consider touch, different screen sizes and Android TV remote navigation when changing shared web UI.
- Follow [the shared web layout guide](WEB_UI_LAYOUT.md) when adding or migrating pages; keep page-specific controls and behavior in their owning page.
- Preserve accessibility and clear error states. Do not make a control appear available if the corresponding operation cannot be performed.
- Changes to permissions, firewall requirements, startup behavior, discovery, pairing or installation steps must be reflected in both user-facing READMEs.
- Do not claim support for operating systems, devices, launchers or hardware sensors that have not been verified.

- Mantenere il comportamento Windows e Android coerente con le funzionalità documentate e gli ambienti supportati.
- Considerare touch, dimensioni differenti degli schermi e navigazione tramite telecomando Android TV quando si modifica l'interfaccia web condivisa.
- Preservare accessibilità e messaggi di errore chiari. Non mostrare un controllo come disponibile se l'operazione corrispondente non può essere eseguita.
- Le modifiche a permessi, requisiti firewall, avvio automatico, discovery, pairing o installazione devono essere riportate in entrambi i README destinati agli utenti.
- Non dichiarare il supporto di sistemi operativi, dispositivi, launcher o sensori hardware che non siano stati verificati.

## 4. Build, versioning and releases / Build, versionamento e release

- Git release tags are the source of truth for release versions.
- Reuse the shared implementation in `scripts/Versioning.ps1`. Do not add independent version calculations to application projects or workflows.
- Keep local builds, CI artifacts and release artifacts distinguishable. CI versions must not be presented as official releases.
- Preserve the Android signing identity across releases. Never replace the persistent release key as part of routine development.
- Changes to build scripts, SDK/toolchain requirements, signing, artifact names or release procedures must update `CONTRIBUTING.md` and, when user-relevant, both READMEs.

- I tag Git di release sono la fonte di verità per le versioni pubblicate.
- Riutilizzare l'implementazione condivisa in `scripts/Versioning.ps1`. Non aggiungere calcoli indipendenti delle versioni nei progetti applicativi o nei workflow.
- Mantenere distinguibili build locali, artefatti CI e artefatti di release. Le versioni CI non devono essere presentate come release ufficiali.
- Preservare l'identità di firma Android tra le release. Non sostituire la chiave persistente di release durante il normale sviluppo.
- Le modifiche a script di build, requisiti SDK/toolchain, firma, nomi degli artefatti o procedure di rilascio devono aggiornare `CONTRIBUTING.md` e, quando rilevanti per gli utenti, entrambi i README.

## 5. Tests and validation / Test e verifiche

- Add or update tests whenever behavior, parsing, security boundaries, pairing, versioning or failure handling changes.
- Run the relevant tests and builds before requesting review. Report exactly what was run and its result; never claim a check passed if it was not run.
- For HTTP and pairing changes, include positive, negative and boundary cases where practical.
- For Android changes, distinguish APK build/validation from Android unit tests. Do not claim an Android unit-test suite exists unless one is actually added.
- A documentation-only change does not require an application build, but links, required README sections and the documentation workflow must be checked.

- Aggiungere o aggiornare test quando cambiano comportamento, parsing, confini di sicurezza, pairing, versionamento o gestione degli errori.
- Eseguire i test e le build pertinenti prima di richiedere la revisione. Dichiarare esattamente cosa è stato eseguito e con quale risultato; non affermare che un controllo è superato se non è stato eseguito.
- Per modifiche HTTP e pairing, includere quando possibile casi positivi, negativi e casi limite.
- Per le modifiche Android, distinguere la compilazione/verifica dell'APK dagli unit test Android. Non dichiarare l'esistenza di una suite di unit test Android se non è stata realmente aggiunta.
- Una modifica di sola documentazione non richiede la build dell'applicazione, ma richiede il controllo dei link, delle sezioni README obbligatorie e del workflow documentale.

## 6. Documentation is part of the change / La documentazione fa parte della modifica

The documentation must describe the behavior that is actually implemented, not planned behavior or assumptions.

La documentazione deve descrivere il comportamento realmente implementato, non funzionalità previste o supposizioni.

| Change / Modifica | Required documentation / Documentazione richiesta |
|---|---|
| New or changed user-facing feature / Nuova o modificata funzione visibile | `README.md` and `README.it.md` |
| Installation, requirements, permissions or setup / Installazione, requisiti, permessi o configurazione | Both READMEs; `CONTRIBUTING.md` when developer setup changes / Entrambi i README; anche `CONTRIBUTING.md` se cambia l'ambiente di sviluppo |
| Pairing, PIN, authentication, network or security / Pairing, PIN, autenticazione, rete o sicurezza | Both READMEs and `SECURITY.md` when the security policy or reporting guidance changes / Entrambi i README e `SECURITY.md` se cambia la policy o la procedura di segnalazione |
| Build, tests, SDKs, signing or release process / Build, test, SDK, firma o processo di release | `CONTRIBUTING.md`; both READMEs if user-facing / `CONTRIBUTING.md`; entrambi i README se rilevante per gli utenti |
| Internal refactoring with no user-visible impact / Refactoring interno senza impatto visibile | No README change required; explain the decision in the PR / Nessun aggiornamento README; motivare la scelta nella PR |
| Changed limitations or supported platforms / Modifica delle limitazioni o piattaforme supportate | Both READMEs and relevant technical guidance / Entrambi i README e le istruzioni tecniche pertinenti |

When a README update is required, update the English and Italian files in the same pull request. Keep their meaning, feature coverage, warnings and instructions aligned; literal word-for-word translation is not required. Do not add a feature to either README until it is implemented and verified.

Quando è necessario aggiornare il README, modificare i file inglese e italiano nella stessa Pull Request. Mantenere allineati significato, funzionalità descritte, avvertenze e istruzioni; non è richiesta una traduzione letterale. Non inserire nei README funzionalità non ancora implementate e verificate.

Every pull request must explicitly select one documentation-impact option in the pull request template. The documentation workflow checks that selection and verifies that both README files are included when the author declares them updated. The workflow does not generate or translate documentation automatically: technical accuracy remains the contributor's responsibility.

Ogni Pull Request deve selezionare esplicitamente una delle opzioni relative all'impatto documentale nel modello della PR. Il workflow verifica la scelta e controlla che entrambi i README siano inclusi quando l'autore dichiara di averli aggiornati. Il workflow non genera né traduce automaticamente la documentazione: la correttezza tecnica resta responsabilità di chi contribuisce.

## 7. Pull request quality / Qualità delle Pull Request

- Keep each pull request focused and describe motivation, implementation, user impact, tests and known risks.
- Identify security-sensitive changes explicitly.
- Include screenshots or short recordings for meaningful UI changes when useful.
- Do not merge based solely on a green documentation check: review the code, tests and behavior as appropriate.

- Mantenere ogni Pull Request circoscritta e descrivere motivazione, implementazione, impatto sugli utenti, test e rischi noti.
- Segnalare esplicitamente le modifiche rilevanti per la sicurezza.
- Aggiungere screenshot o brevi registrazioni per modifiche significative all'interfaccia, quando utili.
- Non eseguire il merge basandosi soltanto sul superamento del controllo documentale: revisionare codice, test e comportamento secondo necessità.
