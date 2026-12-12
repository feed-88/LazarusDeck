using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Microsoft.Win32;

namespace TabPanel;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        int port = args.Length > 0 && int.TryParse(args[0], out var p) ? p : 8765;

        using var mutex = new Mutex(true, @"Local\\TabPanelAgent", out bool first);
        if (!first)
        {
            MessageBox.Show("TabPanel è già in esecuzione: cerca l'icona vicino all'orologio.", "TabPanel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();

        var stats = new Stats();
        var server = new HttpServer(port, stats);
        try { server.Start(); }
        catch (Exception e)
        {
            MessageBox.Show($"Impossibile usare la porta {port}: {e.Message}\nUn'altra copia di TabPanel (o il vecchio agente Python) è in esecuzione?",
                "TabPanel", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        stats.Start();
        Discovery.Start(port);

        var tray = new TrayContext(port);
        Application.ApplicationExit += (_, _) => stats.Shutdown();
        Application.Run(tray);
    }
}

sealed class TrayContext : ApplicationContext
{
    const string RunKey = @"Software\\Microsoft\\Windows\\CurrentVersion\\Run";
    const string RunName = "TabPanel";

    readonly int _port;
    readonly NotifyIcon _icon;
    readonly ToolStripMenuItem _autostart;

    public TrayContext(int port)
    {
        _port = port;
        var ips = LanIps();
        string url = ips.Count > 0 ? $"http://{ips[0]}:{port}/" : $"http://localhost:{port}/";

        using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("tabpanel.ico")!;
        _autostart = new ToolStripMenuItem("Avvia con Windows") { CheckOnClick = true, Checked = AutostartEnabled() };
        _autostart.Click += (_, _) => SetAutostart(_autostart.Checked);

        var menu = new ContextMenuStrip();
        menu.Items.Add(new ToolStripMenuItem("Apri pannello nel browser", null, (_, _) => OpenPanel()));
        menu.Items.Add(new ToolStripMenuItem("Mostra PIN e indirizzi", null, (_, _) => ShowInfo()));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_autostart);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Esci", null, (_, _) => Quit()));

        _icon = new NotifyIcon
        {
            Icon = new Icon(s),
            Text = "TabPanel - " + url.Replace("http://", ""),
            ContextMenuStrip = menu,
            Visible = true,
        };
        _icon.MouseDoubleClick += (_, e) => { if (e.Button == MouseButtons.Left) ShowInfo(); };
        _icon.BalloonTipTitle = "TabPanel attivo";
        _icon.BalloonTipText = "Sul tablet apri " + url;
        _icon.ShowBalloonTip(4000);
    }

    static List<string> LanIps()
    {
        try
        {
            return Dns.GetHostEntry(Dns.GetHostName()).AddressList
                .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                .Select(a => a.ToString()).Distinct().OrderBy(x => x).ToList();
        }
        catch { return new List<string>(); }
    }

    void OpenPanel()
    {
        try { Process.Start(new ProcessStartInfo($"http://localhost:{_port}/") { UseShellExecute = true }); } catch { }
    }

    void ShowInfo()
    {
        string BuildInfoText()
        {
            var ips = LanIps();
            string addr = ips.Count > 0
                ? string.Join(Environment.NewLine, ips.Select(i => $"   http://{i}:{_port}/"))
                : $"   http://localhost:{_port}/";

            return $"Indirizzo da aprire sul tablet (stessa rete Wi-Fi):\r\n{addr}\r\n\r\nPIN per il controllo da tablet:  {Remote.GetPin()}\r\nDispositivi già associati: {Remote.PairedCount()}";
        }

        using var dialog = new Form
        {
            Text = "TabPanel - PIN e connessione",
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(540, 330),
        };

        var description = new Label
        {
            Text = "Informazioni di connessione e gestione del PIN",
            AutoSize = true,
            Location = new Point(12, 14),
        };

        var details = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 10),
            Location = new Point(12, 42),
            Size = new Size(516, 220),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Text = BuildInfoText(),
        };

        var status = new Label
        {
            AutoSize = true,
            Location = new Point(12, 282),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };

        var createPin = new Button
        {
            Text = "Crea nuovo PIN",
            Size = new Size(125, 30),
            Location = new Point(268, 286),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
        };
        createPin.Click += (_, _) =>
        {
            var confirm = MessageBox.Show(
                dialog,
                "Vuoi creare un nuovo PIN? Tutti i dispositivi attualmente associati verranno scollegati e dovranno essere associati di nuovo.",
                "TabPanel - Nuovo PIN",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            try
            {
                Remote.RegeneratePin();
                details.Text = BuildInfoText();
                status.Text = "PIN aggiornato. Associa nuovamente i tablet con il nuovo PIN.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(dialog, "Impossibile creare un nuovo PIN: " + ex.Message,
                    "TabPanel", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        var close = new Button
        {
            Text = "Chiudi",
            DialogResult = DialogResult.Cancel,
            Size = new Size(80, 30),
            Location = new Point(448, 286),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
        };

        dialog.Controls.AddRange(new Control[] { description, details, status, createPin, close });
        dialog.CancelButton = close;
        dialog.ShowDialog();
    }

    static bool AutostartEnabled()
    {
        using var k = Registry.CurrentUser.OpenSubKey(RunKey);
        return k?.GetValue(RunName) != null;
    }

    static void SetAutostart(bool on)
    {
        try
        {
            using var k = Registry.CurrentUser.CreateSubKey(RunKey);
            if (on) k.SetValue(RunName, "\"" + Environment.ProcessPath + "\"");
            else k.DeleteValue(RunName, false);
        }
        catch (Exception e)
        {
            MessageBox.Show("Impossibile modificare l'avvio automatico: " + e.Message, "TabPanel");
        }
    }

    void Quit()
    {
        _icon.Visible = false;
        _icon.Dispose();
        Application.Exit();
    }
}
