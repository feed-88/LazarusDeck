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

        var addresses = GetAddresses();
        var addressLines = addresses.Split(Environment.NewLine).Length;
        var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1024, 768);
        const int horizontalPadding = 24;
        const int addressTop = 94;
        const int footerHeight = 126;
        const int minimumAddressHeight = 42;
        const int lineHeight = 23;

        // Grow the dialog to show every address when possible. On shorter screens,
        // keep the window within the work area and let the address field scroll.
        var maxAddressHeight = Math.Max(minimumAddressHeight,
            workingArea.Height - addressTop - footerHeight - 70);
        var addressHeight = Math.Min(Math.Max(minimumAddressHeight, addressLines * lineHeight + 8),
            maxAddressHeight);
        var pinCaptionY = addressTop + addressHeight + 18;
        var pinValueY = pinCaptionY + 20;
        var dialogHeight = pinValueY + 66;

        Text = "TabPanel - Gestione PIN 1";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(520, dialogHeight);
        MaximumSize = new Size(workingArea.Width, workingArea.Height);
        Font = new Font("Segoe UI", 10f);
        BackColor = Color.White;

        var title = new Label
        {
            Text = "Gestione PIN 1",
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 45, 80),
            AutoSize = true,
            Location = new Point(horizontalPadding, 20),
        };

        var ipCaption = CreateCaption("INDIRIZZO IP DEL PC", horizontalPadding, 70);
        var ipValue = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            TabStop = false,
            WordWrap = false,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(horizontalPadding, addressTop),
            Size = new Size(472, addressHeight),
            Font = new Font("Consolas", 10.5f),
            ForeColor = Color.FromArgb(35, 48, 65),
            BackColor = Color.FromArgb(248, 250, 252),
            Text = addresses,
        };

        var pinCaption = CreateCaption("PIN", horizontalPadding, pinCaptionY);
        var pinValue = new Label
        {
            AutoSize = true,
            Location = new Point(horizontalPadding, pinValueY),
            Font = new Font("Consolas", 25f, FontStyle.Bold),
            ForeColor = Color.FromArgb(17, 91, 174),
            Text = FormatPin(Remote.GetPin()),
        };

        var countValue = new Label
        {
            AutoSize = true,
            Location = new Point(270, pinValueY + 10),
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Color.FromArgb(35, 48, 65),
            Text = "Dispositivi associati: " + Remote.PairedCount(),
        };

        var ok = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Size = new Size(100, 34),
            Location = new Point(396, dialogHeight - 48),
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
