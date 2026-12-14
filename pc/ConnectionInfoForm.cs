using System.Net;

namespace TabPanel;

/// <summary>
/// Shows the local connection addresses, pairing PIN and paired-device count.
/// </summary>
sealed class ConnectionInfoForm : Form
{
    readonly int _port;
    readonly FlowLayoutPanel _content;
    readonly Label _pinValue;
    readonly Label _deviceCount;
    readonly Label _status;
    readonly TableLayoutPanel _addresses;

    static readonly Color Blue = Color.FromArgb(17, 91, 174);
    static readonly Color DeepBlue = Color.FromArgb(10, 54, 112);
    static readonly Color Page = Color.FromArgb(244, 247, 252);
    static readonly Color Border = Color.FromArgb(211, 222, 237);
    static readonly Color TextColor = Color.FromArgb(18, 42, 78);

    public ConnectionInfoForm(int port)
    {
        _port = port;

        Text = "TabPanel - Connessione";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(700, 690);
        MinimumSize = new Size(700, 690);
        Font = new Font("Segoe UI", 10f);
        BackColor = Page;

        _content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(22, 20, 22, 18),
            BackColor = Page,
        };

        var header = new Panel
        {
            Width = 640,
            Height = 112,
            BackColor = DeepBlue,
            Margin = new Padding(0, 0, 0, 18),
        };
        var logo = new Label
        {
            Text = "T",
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, 20),
            Size = new Size(66, 66),
            BackColor = Blue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 30f, FontStyle.Bold),
        };
        header.Controls.Add(logo);
        header.Controls.Add(new Label
        {
            Text = "TabPanel",
            AutoSize = true,
            Location = new Point(102, 18),
            Font = new Font("Segoe UI", 27f, FontStyle.Bold),
            ForeColor = Color.White,
        });
        header.Controls.Add(new Label
        {
            Text = "Connessione attiva e PIN disponibile",
            AutoSize = true,
            Location = new Point(104, 67),
            Font = new Font("Segoe UI", 12f),
            ForeColor = Color.FromArgb(225, 237, 252),
        });
        var connected = new Label
        {
            Text = "●  Connesso",
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(492, 40),
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(112, 235, 161),
        };
        header.Controls.Add(connected);
        _content.Controls.Add(header);

        _addresses = CreateCardTable();
        _addresses.BackColor = Color.White;
        AddCard("INDIRIZZO PC", "▣", _addresses, 88);

        var pinTable = CreateCardTable();
        pinTable.BackColor = Color.FromArgb(232, 243, 255);
        pinTable.ColumnCount = 2;
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        _pinValue = new Label
        {
            AutoSize = true,
            Font = new Font("Consolas", 38f, FontStyle.Bold),
            ForeColor = TextColor,
            BackColor = Color.FromArgb(232, 243, 255),
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, 0, 0),
        };
        var copyPin = CreateButton("▢  Copia PIN", 142, true);
        copyPin.Click += (_, _) => CopyToClipboard(Remote.GetPin(), "PIN copiato negli appunti.");
        pinTable.Controls.Add(_pinValue, 0, 0);
        pinTable.Controls.Add(copyPin, 1, 0);
        AddCard("PIN DI ACCESSO", "▣", pinTable, 112, true);

        var devicesTable = CreateCardTable();
        devicesTable.BackColor = Color.White;
        devicesTable.ColumnCount = 2;
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        devicesTable.Controls.Add(new Label
        {
            Text = "Dispositivi associati",
            AutoSize = true,
            ForeColor = TextColor,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 13f),
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 0, 4),
        }, 0, 0);
        _deviceCount = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Blue,
            BackColor = Color.White,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 4, 0, 4),
        };
        devicesTable.Controls.Add(_deviceCount, 1, 0);
        AddCard("DISPOSITIVI", "●", devicesTable, 76);

        var info = new Panel
        {
            Width = 640,
            Height = 52,
            BackColor = Color.FromArgb(225, 239, 255),
            Margin = new Padding(0, 2, 0, 18),
            Padding = new Padding(14, 0, 12, 0),
        };
        _status = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = DeepBlue,
            Font = new Font("Segoe UI", 10.5f),
            Text = "ⓘ  Questa connessione può essere condivisa con altri dispositivi.",
        };
        info.Controls.Add(_status);
        _content.Controls.Add(info);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Width = 640,
            Margin = new Padding(0, 0, 0, 0),
        };
        var close = CreateButton("✕  Chiudi", 178, true);
        close.DialogResult = DialogResult.Cancel;
        var regenerate = CreateButton("⟳  Rigenera PIN", 190, false);
        regenerate.Click += RegeneratePin;
        var refresh = CreateButton("Aggiorna", 100, false);
        refresh.Click += (_, _) => RefreshInformation();
        actions.Controls.Add(close);
        actions.Controls.Add(regenerate);
        actions.Controls.Add(refresh);
        _content.Controls.Add(actions);

        Controls.Add(_content);
        CancelButton = close;
        AcceptButton = close;

        RefreshInformation();
    }

    static TableLayoutPanel CreateCardTable() => new()
    {
        Width = 526,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Dock = DockStyle.Top,
        ColumnCount = 1,
        RowCount = 0,
        Padding = new Padding(0),
        BackColor = Color.Transparent,
        Margin = new Padding(0),
    };

    void AddCard(string title, string glyph, Control content, int minHeight, bool highlighted = false)
    {
        var card = new Panel
        {
            Width = 640,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(1),
            BackColor = highlighted ? Color.FromArgb(139, 190, 250) : Border,
            Margin = new Padding(0, 0, 0, 14),
        };
        var inner = new TableLayoutPanel
        {
            Width = 638,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(18, 13, 18, 13),
            BackColor = highlighted ? Color.FromArgb(232, 243, 255) : Color.White,
            Margin = new Padding(0),
        };
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.Controls.Add(new Label
        {
            Text = glyph,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Blue,
            Font = new Font("Segoe UI Symbol", 29f, FontStyle.Bold),
        }, 0, 0);

        var body = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = 526,
            Dock = DockStyle.Top,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = highlighted ? Color.FromArgb(232, 243, 255) : Color.White,
            Margin = new Padding(0),
            MinimumSize = new Size(0, minHeight),
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = DeepBlue,
            BackColor = highlighted ? Color.FromArgb(232, 243, 255) : Color.White,
            Margin = new Padding(0, 0, 0, 7),
        }, 0, 0);
        content.Margin = new Padding(0);
        content.Dock = DockStyle.Top;
        body.Controls.Add(content, 0, 1);
        inner.Controls.Add(body, 1, 0);
        card.Controls.Add(inner);
        _content.Controls.Add(card);
    }

    void RefreshInformation()
    {
        _addresses.SuspendLayout();
        _addresses.Controls.Clear();
        _addresses.RowStyles.Clear();
        _addresses.RowCount = 0;
        _addresses.Width = 526;
        _addresses.ColumnCount = 2;
        _addresses.ColumnStyles.Clear();
        _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));

        IReadOnlyList<IPAddress> ips;
        try { ips = LanNetwork.GetLanAddresses(); }
        catch { ips = Array.Empty<IPAddress>(); }

        var urls = ips.Count > 0
            ? ips.Select(ip => $"http://{ip}:{_port}/").ToArray()
            : new[] { $"http://localhost:{_port}/" };

        foreach (string url in urls)
        {
            int row = _addresses.RowCount++;
            _addresses.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var address = new Label
            {
                Text = url,
                AutoSize = true,
                MaximumSize = new Size(390, 0),
                Font = new Font("Consolas", 13f),
                ForeColor = TextColor,
                BackColor = Color.White,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 5, 8, 5),
            };
            var copy = CreateButton("Copia", 82, false);
            copy.Click += (_, _) => CopyToClipboard(url, "Indirizzo copiato negli appunti.");
            _addresses.Controls.Add(address, 0, row);
            _addresses.Controls.Add(copy, 1, row);
        }

        _addresses.ResumeLayout();
        string pin = Remote.GetPin();
        _pinValue.Text = pin.Length == 6 ? $"{pin[..3]} {pin[3..]}" : pin;
        _deviceCount.Text = Remote.PairedCount().ToString();
    }

    void RegeneratePin(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show(
            this,
            "Vuoi davvero rigenerare il PIN? Tutti i dispositivi attualmente associati verranno scollegati e dovranno essere associati di nuovo.",
            "Rigenerazione PIN",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes) return;

        try
        {
            Remote.RegeneratePin();
            RefreshInformation();
            _status.Text = "PIN aggiornato. Associa nuovamente i tablet con il nuovo PIN.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile rigenerare il PIN: " + ex.Message,
                "TabPanel", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void CopyToClipboard(string value, string message)
    {
        try
        {
            Clipboard.SetText(value);
            _status.Text = message;
        }
        catch (Exception ex)
        {
            _status.Text = "Impossibile copiare negli appunti: " + ex.Message;
        }
    }

    static Button CreateButton(string text, int width, bool primary) => new()
    {
        Text = text,
        Width = width,
        Height = 44,
        AutoSize = false,
        FlatStyle = FlatStyle.Flat,
        BackColor = primary ? Blue : Color.FromArgb(235, 240, 247),
        ForeColor = primary ? Color.White : TextColor,
        Font = new Font("Segoe UI", 10f, FontStyle.Bold),
        FlatAppearance = { BorderColor = primary ? Blue : Border, BorderSize = 1 },
        Cursor = Cursors.Hand,
        Margin = new Padding(8, 3, 0, 3),
    };
}
