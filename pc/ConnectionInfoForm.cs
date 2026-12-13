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

    public ConnectionInfoForm(int port)
    {
        _port = port;

        Text = "TabPanel - Connessione";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(600, 570);
        MinimumSize = new Size(600, 570);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = SystemColors.Control;

        _content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(22),
            BackColor = SystemColors.Control,
        };

        var header = new Label
        {
            Text = "TabPanel",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 19f, FontStyle.Bold),
            ForeColor = SystemColors.ControlText,
            Margin = new Padding(2, 0, 0, 2),
        };
        _content.Controls.Add(header);
        _content.Controls.Add(new Label
        {
            Text = "Apri questo indirizzo sul tablet collegato alla stessa rete locale.",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(2, 0, 0, 16),
        });

        _addresses = CreateCardTable();
        AddCard("INDIRIZZO DEL PC", _addresses);

        var pinTable = CreateCardTable();
        pinTable.ColumnCount = 2;
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pinTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        _pinValue = new Label
        {
            AutoSize = true,
            Font = new Font("Consolas", 27f, FontStyle.Bold),
            ForeColor = SystemColors.ControlText,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 5, 0, 3),
        };
        var copyPin = CreateButton("Copia PIN", 92);
        copyPin.Click += (_, _) => CopyToClipboard(Remote.GetPin(), "PIN copiato.");
        pinTable.Controls.Add(_pinValue, 0, 0);
        pinTable.Controls.Add(copyPin, 1, 0);
        AddCard("PIN DI ASSOCIAZIONE", pinTable);

        var devicesTable = CreateCardTable();
        var devicesIcon = new Label
        {
            Text = "Dispositivi associati",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 0, 4),
        };
        _deviceCount = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold),
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 4, 0, 4),
        };
        devicesTable.ColumnCount = 2;
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        devicesTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        devicesTable.Controls.Add(devicesIcon, 0, 0);
        devicesTable.Controls.Add(_deviceCount, 1, 0);
        AddCard("DISPOSITIVI", devicesTable);

        _status = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(540, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(2, 4, 2, 8),
        };
        _content.Controls.Add(_status);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Width = 550,
            Margin = new Padding(0, 4, 0, 0),
        };

        var close = CreateButton("Chiudi", 88);
        close.DialogResult = DialogResult.Cancel;
        var refresh = CreateButton("Aggiorna", 92);
        refresh.Click += (_, _) => RefreshInformation();
        var regenerate = CreateButton("Rigenera PIN", 112);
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
        Padding = new Padding(12),
        BackColor = SystemColors.Window,
        Margin = new Padding(0),
    };

    void AddCard(string title, Control content)
    {
        var card = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = 550,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14, 10, 14, 12),
            BackColor = SystemColors.Window,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            Margin = new Padding(0, 0, 0, 12),
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 0, 0, 8),
        }, 0, 0);
        content.Margin = new Padding(0);
        content.Dock = DockStyle.Top;
        card.Controls.Add(content, 0, 1);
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
                _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            }

            var address = new Label
            {
                Text = url,
                AutoSize = true,
                MaximumSize = new Size(390, 0),
                Font = new Font("Consolas", 10f),
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 5, 8, 5),
            };
            var copy = CreateButton("Copia", 78);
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
        Height = 32,
        AutoSize = false,
        FlatStyle = FlatStyle.System,
        Margin = new Padding(4, 2, 0, 2),
    };
}
