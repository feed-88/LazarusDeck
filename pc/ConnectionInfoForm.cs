using System.Net;

namespace TabPanel;

/// <summary>
/// Simple first version of PIN management: local addresses, pairing PIN and paired-device count.
/// </summary>
sealed class ConnectionInfoForm : Form
{
    readonly int _port;

    public ConnectionInfoForm(int port)
    {
        _port = port;

        Text = "TabPanel - Gestione PIN 1";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(480, 300);
        Font = new Font("Segoe UI", 10f);
        BackColor = Color.White;

        var title = new Label
        {
            Text = "Gestione PIN 1",
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 45, 80),
            AutoSize = true,
            Location = new Point(24, 20),
        };

        var ipCaption = CreateCaption("INDIRIZZO IP DEL PC", 24, 70);
        var ipValue = new Label
        {
            AutoSize = false,
            Location = new Point(24, 94),
            Size = new Size(432, 58),
            Font = new Font("Consolas", 10.5f),
            ForeColor = Color.FromArgb(35, 48, 65),
            Text = GetAddresses(),
        };

        var pinCaption = CreateCaption("PIN", 24, 164);
        var pinValue = new Label
        {
            AutoSize = true,
            Location = new Point(24, 184),
            Font = new Font("Consolas", 25f, FontStyle.Bold),
            ForeColor = Color.FromArgb(17, 91, 174),
            Text = FormatPin(Remote.GetPin()),
        };

        var countValue = new Label
        {
            AutoSize = true,
            Location = new Point(260, 193),
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Color.FromArgb(35, 48, 65),
            Text = "Dispositivi associati: " + Remote.PairedCount(),
        };

        var ok = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Size = new Size(100, 34),
            Location = new Point(356, 246),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            BackColor = Color.FromArgb(17, 91, 174),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
        };
        ok.FlatAppearance.BorderSize = 0;

        Controls.AddRange(new Control[] { title, ipCaption, ipValue, pinCaption, pinValue, countValue, ok });
        AcceptButton = ok;
        CancelButton = ok;
    }

    string GetAddresses()
    {
        IReadOnlyList<IPAddress> addresses;
        try { addresses = LanNetwork.GetLanAddresses(); }
        catch { addresses = Array.Empty<IPAddress>(); }

        if (addresses.Count == 0)
            return $"http://localhost:{_port}/";

        return string.Join(Environment.NewLine,
            addresses.Select(address => $"http://{address}:{_port}/"));
    }

    static Label CreateCaption(string text, int x, int y) => new()
    {
        Text = text,
        AutoSize = true,
        Location = new Point(x, y),
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
        ForeColor = Color.FromArgb(95, 108, 125),
    };

    static string FormatPin(string pin) =>
        pin.Length == 6 ? $"{pin[..3]} {pin[3..]}" : pin;
}
