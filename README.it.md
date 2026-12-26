# LazarusDeck

[English](README.md) | **Italiano**

Trasforma un tablet Android (anche datato, da Android 4.4) o una Android TV in un pannello di controllo per il tuo PC Windows. Monitora le prestazioni del sistema in tempo reale, usa il tablet come touchpad e tastiera remoti, controlla la riproduzione multimediale e avvia i giochi installati: tutto attraverso la rete locale.

[**Scarica l'ultima versione**](https://github.com/feed-88/LazarusDeck/releases/latest) · [Segnala un problema](https://github.com/feed-88/LazarusDeck/issues) · [Licenza MIT](LICENSE)

**Linee guida del progetto:** [Contribuire](CONTRIBUTING.md) · [Politica di sicurezza](SECURITY.md) · [Codice di condotta](CODE_OF_CONDUCT.md)

## Funzionalità

- **Monitoraggio in tempo reale** — CPU (anche per singolo core), GPU, RAM, rete, attività e spazio dei dischi. Visualizza valori attuali, medie, massimi e grafici degli ultimi cinque minuti.
- **Controllo remoto** — touchpad multitouch, tastiera con layout italiano, tasti multimediali, opzioni per puntatore e scorrimento e scorciatoie.
- **Avvio dei giochi** — rileva i giochi installati tramite Steam (incluse librerie su più dischi), Epic Games, EA app e GOG; permette di consultare una libreria visuale con copertine e ricerca, aprire i dettagli dei giochi (store, stato di rilevamento e percorso locale quando disponibili) e avviarli sul PC con un tocco.
- **Stato della connessione** — una barra superiore condivisa mostra se il dispositivo Android è connesso al PC e, quando disponibile, il nome del computer.
- **Navigazione personalizzabile** — puoi ridurre il menu laterale alla sola visualizzazione delle icone oppure nasconderlo sugli schermi più piccoli. La preferenza viene memorizzata.
- **Impostazioni e Info** — scegli il tema chiaro o scuro, configura la visibilità delle schede del Pannello e riordina i widget hardware con gli appositi pulsanti. Le preferenze della dashboard vengono salvate localmente su ciascun dispositivo Android e puoi ripristinare la disposizione predefinita. Puoi inoltre consultare le informazioni sull'app, lo sviluppatore, il repository GitHub e la versione installata.
- **Supporto Android TV** — naviga nell'interfaccia e controlla il PC con il telecomando della TV.
- **Ricerca automatica del PC** — l'app Android individua il PC sulla rete locale e può ritrovarlo se cambia indirizzo IP; è disponibile anche l'inserimento manuale dell'indirizzo.
- **Sensori hardware** — temperature, potenza e tensione tramite LibreHardwareMonitor oppure una GPU NVIDIA supportata.
- **Client Android leggero** — una WebView a schermo intero che mostra l'interfaccia ospitata dal PC, con procedura di associazione nativa Android.

## Come funziona

LazarusDeck è composto da due parti:

1. **Agente Windows** — un'applicazione autonoma che ospita il server HTTP locale, raccoglie le statistiche del sistema, gestisce gli input remoti e cerca i giochi nei launcher supportati.
2. **App Android** — individua e raggiunge il PC attraverso la rete locale, richiede il PIN di associazione all'avvio e mostra le pagine di monitoraggio, controllo e avvio dei giochi tramite WebView.

Il PC e il dispositivo Android devono essere collegati alla stessa rete locale. Non è necessario alcun servizio cloud.

## Download e installazione

Scarica l'ultima versione dalla pagina [GitHub Releases](https://github.com/feed-88/LazarusDeck/releases/latest).

| File | Dove installarlo | Requisiti |
|---|---|---|
| `LazarusDeck.exe` | PC Windows | Windows a 64 bit |
| `LazarusDeck.apk` | Tablet Android o Android TV | Android 4.4 o superiore |

Il numero di versione è indicato nel tag Git e nel titolo della release, non nel nome dei file scaricati.

### PC Windows

1. Scarica e avvia il file `LazarusDeck.exe` dalla release.
2. Quando Windows Firewall lo richiede, consenti l'accesso sulle **reti private**.
3. LazarusDeck compare nell'area di notifica, vicino all'orologio. Dal menu puoi aprire il pannello, gestire il PIN di associazione oppure attivare l'avvio automatico con Windows.
4. Per cambiare il PIN di associazione, apri **Gestione PIN** dal menu dell'area di notifica e seleziona **Rigenera PIN**. Il nuovo PIN sarà richiesto per le associazioni future; i dispositivi già associati resteranno collegati.

### Tablet Android o TV

1. Scarica e installa `LazarusDeck.apk` dalla release. Potrebbe essere necessario consentire l'installazione da origini sconosciute.
2. Avvia LazarusDeck: l'app cerca automaticamente i PC con l'agente attivo sulla rete locale.
3. Seleziona il tuo PC. Se non compare, scegli **Indirizzo manuale** e inserisci `IP:8765`.
4. Quando compare la richiesta nativa Android, inserisci il PIN a sei cifre mostrato dall'agente Windows. Il PIN viene richiesto all'avvio dell'app anche se il dispositivo era già stato associato: un token salvato non salta questo controllo.
5. Dopo l'associazione corretta, si apre il pannello. Puoi utilizzare monitoraggio, touchpad, tastiera e avvio dei giochi.

## Aggiornamenti e nuove versioni

I file di installazione per Windows e Android vengono generati automaticamente quando viene pubblicato un tag di versione e sono disponibili nella pagina [GitHub Releases](https://github.com/feed-88/LazarusDeck/releases/latest).

Il tag Git è la fonte di verità per la versione delle release. La logica di versionamento condivisa ricava da quel tag le versioni dell'assembly, del file e delle informazioni Windows, oltre a versionName e versionCode Android. Il manifest Android mantenuto nel repository non contiene volutamente numeri di versione fissi.

Le build CI utilizzano una versione distinta con suffisso `-ci.N`, calcolata a partire dall'ultimo tag e dal numero di esecuzione GitHub Actions: gli APK e gli eseguibili di test sono così distinguibili dalle release. I tag di release seguono il formato semantico `vMAJOR.MINOR.PATCH`, con i suffissi prerelease supportati.

Per una compilazione locale riproducibile, esegui da Windows lo script PowerShell nella cartella principale:

```powershell
./build.ps1 -VersionTag v1.2.1
```

Se ometti `-VersionTag`, viene utilizzato l'ultimo tag disponibile. Puoi usare `-Target Windows` o `-Target Android` per compilare una sola piattaforma. Le build Android utilizzano un keystore debug locale se non è configurato un keystore di firma persistente: gli APK debug sono soltanto per test. Non distribuire mai un APK firmato con chiave debug come aggiornamento di un'installazione firmata con la chiave di release. Per configurare SDK Android e firma consulta [CONTRIBUTING.md](CONTRIBUTING.md).

Per l'utilizzo normale è sufficiente scaricare i due file della release:

- **Windows:** `LazarusDeck.exe`
- **Android:** `LazarusDeck.apk`

## Associazione e PIN

Il PIN a sei cifre mostrato dall'agente Windows serve ad associare i dispositivi Android. All'avvio, l'app Android richiede il PIN prima di caricare il pannello, anche sui dispositivi che dispongono già di un token di associazione salvato.

LazarusDeck utilizza un unico PIN a sei cifre per l'associazione: non esistono codici PIN 1, PIN 2 o PIN 3 separati. Ogni installazione associata dispone di una propria identità e di un token dedicato. L'agente Windows verifica il token rispetto al dispositivo a cui è associato. Un dispositivo deve essere associato nuovamente se viene revocato il suo token; la modifica del PIN non invalida i token dei dispositivi già associati.

Per rigenerare il PIN, apri **Gestione PIN** dal menu dell'area di notifica di Windows e seleziona **Rigenera PIN**. Il nuovo PIN sarà utilizzato per le associazioni successive. I dispositivi già associati restano autorizzati e non devono essere associati nuovamente.

I tentativi PIN errati sono limitati sia per dispositivo sia per indirizzo sorgente, così da rendere più difficile aggirare il limite cambiando identificativo del dispositivo.

## Rete e sicurezza

- LazarusDeck utilizza **HTTP non cifrato** sulla rete locale. Usalo soltanto su una rete fidata: l'associazione e le protezioni CSRF non cifrano il traffico LAN.
- L'agente Windows associa il server HTTP a loopback e agli indirizzi IPv4 privati LAN selezionati, e la discovery UDP soltanto agli indirizzi LAN, invece di ascoltare su tutte le interfacce. La selezione considera le schede Ethernet/Wi-Fi attive con indirizzi IPv4 privati RFC 1918: non analizza i nomi delle schede e non rileva le VPN. Non è necessario avere un gateway predefinito. I listener vengono aggiornati quando Windows segnala un cambio di indirizzo.
- Il controllo remoto e l'avvio dei giochi richiedono un'associazione valida e il relativo token del dispositivo.
- I tentativi PIN sono soggetti a limitazione: ripetuti errori attivano un blocco temporaneo per dispositivo e per indirizzo sorgente.
- Le richieste POST provenienti dal browser vengono controllate per verificare l'origine e il contenuto JSON. La richiesta di associazione nativa Android ha un'eccezione circoscritta perché non invia gli header browser Origin/Referer; continua comunque a richiedere il PIN ed è soggetta al rate limiting.
- L'endpoint di rigenerazione del PIN richiede una richiesta same-origin e una connessione/host loopback.
- Le pagine web di sola consultazione e l'endpoint delle statistiche di sistema sono accessibili ai dispositivi sulla stessa rete locale e non richiedono l'associazione.
- LazarusDeck utilizza un solo PIN di associazione. La sua rigenerazione cambia il codice richiesto per le nuove associazioni, ma non revoca i token né scollega i dispositivi già associati.
- L'app Android può avviare soltanto i giochi individuati dalla scansione: non accetta comandi o percorsi arbitrari.

**Importante:** non esporre direttamente LazarusDeck a Internet e non utilizzarlo su reti non fidate. Il traffico HTTP sulla rete locale non è cifrato. La selezione LAN è volutamente semplice: include le schede Ethernet/Wi-Fi attive con indirizzi IPv4 privati RFC 1918, senza analizzare i nomi delle schede né rilevare le VPN. Una VPN che espone un indirizzo di questo tipo tramite un'interfaccia Ethernet/Wi-Fi potrebbe quindi essere inclusa.

## Test e sviluppo

Il repository include test automatici .NET per il parsing delle richieste HTTP, i controlli di sicurezza, i comportamenti legati all'associazione e la gestione delle route. Il workflow CI Windows esegue la suite di test .NET e i controlli di regressione sul versionamento. La CI Android compila e verifica l'APK; non è una suite di unit test Android.

Per le istruzioni di compilazione, i comandi di test, la firma Android e le linee guida per contribuire, consulta [CONTRIBUTING.md](CONTRIBUTING.md).

## Limitazioni note

- Windows non consente il controllo remoto delle finestre avviate come amministratore, della schermata di blocco o delle richieste UAC.
- I giochi vengono avviati nella sessione Windows attualmente aperta; non possono partire se il PC è bloccato.
- Il rilevamento dei giochi dipende dai manifest e dalle registrazioni locali dei launcher: modifiche future ai relativi formati potrebbero richiedere aggiornamenti.
- LazarusDeck non è un sistema di streaming del desktop o dei giochi. Per lo streaming puoi valutare strumenti come Sunshine e Moonlight.

## Licenza

LazarusDeck è distribuito con [licenza MIT](LICENSE).
