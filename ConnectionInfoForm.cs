using System.Net;

namespace TabPanel;

/// <summary>
/// Shows the local connection addresses, pairing PIN and paired-device count.
/// </summary>
sealed class ConnectionInfoForm : Form
{
    readonly int _port;
    readonly FlowLayoutPanel _content;
    readonly TableLayoutPanel _footer;
    readonly Label _pinValue;
    readonly Label _deviceCount;
    readonly Label _status;
    readonly TableLayoutPanel _addresses;
    readonly List<Image> _images = new(); // icon bitmaps, disposed with the form
    readonly Image _copyIcon;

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
        ClientSize = new Size(700, 690); // height adjusted to the content in OnLoad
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
        _copyIcon = Keep(Icons.Glyph(Icons.Copy, 20, TextColor, 6));

        var logo = new Label
        {
            Image = Keep(Icons.Logo(66)),
            Location = new Point(18, 20),
            Size = new Size(66, 66),
            BackColor = DeepBlue,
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
            Text = "Connesso",
            AutoSize = true,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(112, 235, 161),
        };
        // Right-aligned to the header's 18px inner margin, badge just before the text.
        connected.Location = new Point(header.Width - 18 - connected.PreferredWidth, 38);
        var connectedBadge = new Label
        {
            Image = Keep(Icons.ConnectedBadge(30)),
            Size = new Size(30, 30),
            Location = new Point(connected.Left - 40, 40),
            BackColor = DeepBlue,
        };
        header.Controls.Add(connectedBadge);
        header.Controls.Add(connected);
        _content.Controls.Add(header);

        _addresses = CreateCardTable();
        _addresses.BackColor = Color.White;
        AddCard("INDIRIZZO PC", Keep(Icons.Monitor(56, DeepBlue)), _addresses, 88);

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
        var copyPin = CreateButton("Copia PIN", 160, true, Keep(Icons.Glyph(Icons.Copy, 20, Color.White, 8)));
        copyPin.Click += (_, _) => CopyToClipboard(Remote.GetPin(), "PIN copiato negli appunti.");
        pinTable.Controls.Add(_pinValue, 0, 0);
        pinTable.Controls.Add(copyPin, 1, 0);
        AddCard("PIN DI ACCESSO", Keep(Icons.Lock(56, DeepBlue)), pinTable, 112, true);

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
        AddCard("DISPOSITIVI", Keep(Icons.People(56, DeepBlue)), devicesTable, 76);

        // Status and actions stay in a fixed footer, visible even when the cards scroll.
        _footer = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(22, 14, 22, 18),
            BackColor = Page,
        };
        _footer.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawLine(pen, 0, 0, _footer.Width, 0);
        };

        var info = new Panel
        {
            Width = 640,
            Height = 52,
            BackColor = Color.FromArgb(225, 239, 255),
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(14, 0, 12, 0),
        };
        _status = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = DeepBlue,
            Font = new Font("Segoe UI", 10.5f),
            Text = "Questa connessione può essere condivisa con altri dispositivi.",
        };
        var infoIcon = new Label
        {
            Image = Keep(Icons.Glyph(Icons.InfoSolid, 26, Blue)),
            Dock = DockStyle.Left,
            Width = 40,
            ImageAlign = ContentAlignment.MiddleLeft,
        };
        info.Controls.Add(_status);
        info.Controls.Add(infoIcon); // added after the Fill label so it docks first
        _footer.Controls.Add(info, 0, 0);

        // Fixed width (not AutoSize) so the right-to-left buttons line up with the cards' right edge.
        var actions = new FlowLayoutPanel
        {
            AutoSize = false,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Size = new Size(640, 50),
            Margin = new Padding(0),
        };
        var close = CreateButton("Chiudi", 178, true, Keep(Icons.Glyph(Icons.Close, 18, Color.White, 10)));
        close.DialogResult = DialogResult.Cancel;
        var regenerate = CreateButton("Rigenera PIN", 190, false, Keep(Icons.Glyph(Icons.Sync, 20, TextColor, 8)));
        regenerate.Click += RegeneratePin;
        var refresh = CreateButton("Aggiorna", 132, false, Keep(Icons.Glyph(Icons.Refresh, 20, TextColor, 8)));
        refresh.Click += (_, _) => RefreshInformation();
        actions.Controls.Add(close);
        actions.Controls.Add(regenerate);
        actions.Controls.Add(refresh);
        _footer.Controls.Add(actions, 0, 1);

        Controls.Add(_content);
        Controls.Add(_footer);
        _content.BringToFront(); // the Fill control must dock after the footer
        CancelButton = close;
        AcceptButton = close;

        RefreshInformation();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        FitHeightToContent();
    }

    /// <summary>
    /// Grows or shrinks the window to show every card without scrolling,
    /// within the screen's working area; past that the cards scroll.
    /// </summary>
    void FitHeightToContent()
    {
        int contentHeight = _content.Controls.Cast<Control>()
            .Max(c => c.Bottom + c.Margin.Bottom)
            - _content.AutoScrollPosition.Y + _content.Padding.Bottom;
        int chrome = Height - ClientSize.Height;
        int maxClient = Screen.FromControl(this).WorkingArea.Height - chrome;
        ClientSize = new Size(ClientSize.Width, Math.Min(contentHeight + _footer.Height, maxClient));
        if (StartPosition == FormStartPosition.CenterScreen) CenterToScreen();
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

    Image Keep(Image image)
    {
        _images.Add(image);
        return image;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            foreach (var image in _images) image.Dispose();
            _images.Clear();
        }
    }

    void AddCard(string title, Image icon, Control content, int minHeight, bool highlighted = false)
    {
        var card = new Panel
        {
            Width = 640,
            // A Dock=Top child gives the auto-sized panel no preferred width:
            // without a minimum the card shrinks to its 1px border padding.
            MinimumSize = new Size(640, 0),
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
            Image = icon,
            ImageAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            Dock = DockStyle.Fill,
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
        _addresses.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));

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
            var copy = CreateButton("Copia", 108, false, _copyIcon);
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

    static Button CreateButton(string text, int width, bool primary, Image icon) => new()
    {
        Text = text,
        Image = icon,
        ImageAlign = ContentAlignment.MiddleCenter,
        TextAlign = ContentAlignment.MiddleCenter,
        TextImageRelation = TextImageRelation.ImageBeforeText,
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
