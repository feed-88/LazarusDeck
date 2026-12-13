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

    static readonly Color Accent = Color.FromArgb(35, 91, 150);
    static readonly Color HeaderBackground = Color.FromArgb(27, 55, 86);
    static readonly Color CardBorder = Color.FromArgb(218, 225, 233);
    static readonly Color PageBackground = Color.FromArgb(242, 245, 249);

    public ConnectionInfoForm(int port)
    {
        _port = port;

        Text = "TabPanel - Connessione";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(520, 500);
        MinimumSize = new Size(520, 500);
        Font = new Font("Segoe UI", 9f);
        BackColor = PageBackground;

        _content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(18, 16, 18, 14),
            BackColor = PageBackground,
        };

        var header = new Panel
        {
            Width = 470,
            Height = 72,
            BackColor = HeaderBackground,
            Margin = new Padding(0, 0, 0, 12),
        };
        header.Controls.Add(new Label
        {
            Text = "TabPanel",
            AutoSize = true,
            Location = new Point(14, 9),
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Color.White,
        });
        header.Controls.Add(new Label
        {
            Text = "Connessione alla rete locale",
            AutoSize = true,
            Location = new Point(16, 42),
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(218, 229, 241),
        });
        _content.Controls.Add(header);

        _addresses = CreateCardTable();
        AddCard("INDIRIZZO DEL PC", _addresses);

        var pinTable = CreateCardTable();
        pinTable.ColumnCount = 2;
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        _pinValue = new Label
        {
            AutoSize = true,
            Font = new Font("Consolas", 24f, FontStyle.Bold),
            ForeColor = HeaderBackground,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 2, 0, 2),
        };
        var copyPin = CreateButton("Copia PIN", 92);
        copyPin.Click += (_, _) => CopyToClipboard(Remote.GetPin(), "PIN copiato.");
        pinTable.Controls.Add(_pinValue, 0, 0);
        pinTable.Controls.Add(copyPin, 1, 0);
        AddCard("PIN DI ASSOCIAZIONE", pinTable);

        var devicesTable = CreateCardTable();
        var devicesLabel = new Label
        {
            Text = "Dispositivi associati",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 3, 0, 3),
        };
        _deviceCount = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Accent,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 3, 0, 3),
        };
        devicesTable.ColumnCount = 2;
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        devicesTable.Controls.Add(devicesLabel, 0, 0);
        devicesTable.Controls.Add(_deviceCount, 1, 0);
        AddCard("DISPOSITIVI", devicesTable);

        _status = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(460, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(2, 0, 2, 6),
        };
        _content.Controls.Add(_status);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Width = 470,
            Margin = new Padding(0, 2, 0, 0),
        };

        var close = CreateButton("Chiudi", 82);
        close.DialogResult = DialogResult.Cancel;
        var refresh = CreateButton("Aggiorna", 88);
        refresh.Click += (_, _) => RefreshInformation();
        var regenerate = CreateButton("Rigenera PIN", 108);
        regenerate.Click += RegeneratePin;
        actions.Controls.Add(close);
        actions.Controls.Add(refresh);
        actions.Controls.Add(regenerate);
        _content.Controls.Add(actions);

        Controls.Add(_content);
        CancelButton = close;
        AcceptButton = close;

        RefreshInformation();
    }

    static TableLayoutPanel CreateCardTable() => new()
    {
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Dock = DockStyle.Top,
        ColumnCount = 1,
        RowCount = 0,
        Padding = new Padding(0),
        BackColor = Color.White,
        Margin = new Padding(0),
    };

    void AddCard(string title, Control content)
    {
        var card = new Panel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = 470,
            Padding = new Padding(1),
            BackColor = CardBorder,
            Margin = new Padding(0, 0, 0, 10),
        };
        var inner = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Width = 466,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(12, 8, 12, 10),
            BackColor = Color.White,
            Margin = new Padding(0),
        };
        inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inner.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = Accent,
            Margin = new Padding(0, 0, 0, 5),
        }, 0, 0);
        content.Margin = new Padding(0);
        content.Dock = DockStyle.Top;
        inner.Controls.Add(content, 0, 1);
        card.Controls.Add(inner);
        _content.Controls.Add(card);
    }

    void RefreshInformation()
    {
        _addresses.SuspendLayout();
        _addresses.Controls.Clear();
        _addresses.RowStyles.Clear();
        _addresses.RowCount = 0;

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
            _addresses.ColumnCount = 2;
            if (_addresses.ColumnStyles.Count == 0)
            {
                _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82));
            }

            var address = new Label
            {
                Text = url,
                AutoSize = true,
                MaximumSize = new Size(310, 0),
                Font = new Font("Consolas", 9f),
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 6, 4),
            };
            var copy = CreateButton("Copia", 72);
            copy.Click += (_, _) => CopyToClipboard(url, "Indirizzo copiato.");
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
            _status.ForeColor = SystemColors.ControlText;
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
            _status.ForeColor = SystemColors.ControlText;
            _status.Text = message;
        }
        catch (Exception ex)
        {
            _status.ForeColor = SystemColors.ControlText;
            _status.Text = "Impossibile copiare negli appunti: " + ex.Message;
        }
    }

    static Button CreateButton(string text, int width) => new()
    {
        Text = text,
        Width = width,
        Height = 30,
        AutoSize = false,
        FlatStyle = FlatStyle.System,
        Margin = new Padding(4, 2, 0, 2),
    };
}
