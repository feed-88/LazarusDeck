namespace TabPanel;

/// <summary>PIN 3 management and the shared paired-device list.</summary>
sealed class Pin3Form : Form
{
    readonly Label _pinValue;
    readonly Label _countValue;
    readonly FlowLayoutPanel _devices;

    static readonly Color Navy = Color.FromArgb(24, 67, 117);
    static readonly Color Blue = Color.FromArgb(20, 105, 190);
    static readonly Color PaleBlue = Color.FromArgb(235, 244, 255);
    static readonly Color Border = Color.FromArgb(207, 220, 237);
    static readonly Color TextColor = Color.FromArgb(27, 43, 64);
    static readonly Color Muted = Color.FromArgb(92, 108, 128);

    public Pin3Form()
    {
        Text = "TabPanel - Gestione PIN 3";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(760, 620);
        Font = new Font("Segoe UI", 10f);
        BackColor = Color.FromArgb(247, 249, 252);

        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(760, 76),
            BackColor = Navy,
        };
        var title = new Label
        {
            Text = "Gestione PIN 3",
            Location = new Point(28, 17),
            AutoSize = true,
            Font = new Font("Segoe UI", 21f, FontStyle.Bold),
            ForeColor = Color.White,
        };
        var subtitle = new Label
        {
            Text = "Associazione e gestione dei dispositivi",
            Location = new Point(30, 49),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(218, 231, 248),
        };
        header.Controls.AddRange(new Control[] { title, subtitle });

        var info = new Panel
        {
            Location = new Point(24, 94),
            Size = new Size(712, 62),
            BackColor = PaleBlue,
        };
        info.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, info.ClientRectangle, Border, ButtonBorderStyle.Solid);
        var infoMark = new Label
        {
            Text = "i",
            Location = new Point(17, 12),
            Size = new Size(34, 34),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Blue,
        };
        var infoText = new Label
        {
            Text = "Il PIN 3 permette di associare nuovi dispositivi a TabPanel con un codice dedicato.",
            Location = new Point(64, 10),
            Size = new Size(630, 42),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10f),
            ForeColor = Navy,
        };
        info.Controls.AddRange(new Control[] { infoMark, infoText });

        var pinCard = CreateCard(new Point(24, 174), new Size(452, 144));
        var pinCaption = Caption("PIN 3 ATTUALE", 18, 15);
        _pinValue = new Label
        {
            Location = new Point(18, 48),
            AutoSize = true,
            Font = new Font("Consolas", 30f, FontStyle.Bold),
            ForeColor = Blue,
        };
        var regenerate = new Button
        {
            Text = "Rigenera PIN",
            Location = new Point(274, 49),
            Size = new Size(156, 42),
            BackColor = Blue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
        };
        regenerate.FlatAppearance.BorderSize = 0;
        regenerate.Click += (_, _) =>
        {
            if (MessageBox.Show("Generare un nuovo PIN 3? I dispositivi già associati resteranno collegati.",
                "Rigenerazione PIN 3", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _pinValue.Text = FormatPin(Remote.RegeneratePin3());
        };
        var pinHint = new Label
        {
            Text = "La rigenerazione non scollega i dispositivi già associati.",
            Location = new Point(18, 105),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Muted,
        };
        pinCard.Controls.AddRange(new Control[] { pinCaption, _pinValue, regenerate, pinHint });

        var countCard = CreateCard(new Point(492, 174), new Size(244, 144));
        var countCaption = Caption("DISPOSITIVI ASSOCIATI", 18, 15);
        _countValue = new Label
        {
            Location = new Point(18, 43),
            AutoSize = true,
            Font = new Font("Segoe UI", 32f, FontStyle.Bold),
            ForeColor = TextColor,
        };
        var countHint = new Label
        {
            Text = "Dispositivi autorizzati",
            Location = new Point(20, 99),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Muted,
        };
        countCard.Controls.AddRange(new Control[] { countCaption, _countValue, countHint });

        var devicesCard = CreateCard(new Point(24, 336), new Size(712, 208));
        var devicesTitle = new Label
        {
            Text = "Dispositivi associati",
            Location = new Point(18, 12),
            AutoSize = true,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = TextColor,
        };
        var devicesSubtitle = new Label
        {
            Text = "Seleziona Rimuovi per revocare l'accesso a un singolo dispositivo.",
            Location = new Point(19, 40),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Muted,
        };
        var separator = new Panel
        {
            Location = new Point(18, 68),
            Size = new Size(676, 1),
            BackColor = Border,
        };
        _devices = new FlowLayoutPanel
        {
            Location = new Point(18, 78),
            Size = new Size(676, 112),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(0),
            Margin = new Padding(0),
        };
        devicesCard.Controls.AddRange(new Control[] { devicesTitle, devicesSubtitle, separator, _devices });

        var footerNote = new Label
        {
            Text = "La rimozione di un dispositivo non interrompe il collegamento degli altri.",
            Location = new Point(26, 558),
            Size = new Size(510, 34),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Muted,
        };
        var close = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(616, 558),
            Size = new Size(120, 42),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            BackColor = Blue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
        };
        close.FlatAppearance.BorderSize = 0;

        Controls.AddRange(new Control[] { header, info, pinCard, countCard, devicesCard, footerNote, close });
        AcceptButton = close;
        CancelButton = close;
        RefreshDevices();
    }

    static Panel CreateCard(Point location, Size size)
    {
        var card = new Panel
        {
            Location = location,
            Size = size,
            BackColor = Color.White,
        };
        card.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Border, ButtonBorderStyle.Solid);
        return card;
    }

    static Label Caption(string text, int x, int y) => new()
    {
        Text = text,
        AutoSize = true,
        Location = new Point(x, y),
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
        ForeColor = Muted,
    };

    void RemoveDevice(string id)
    {
        if (MessageBox.Show(
            "Rimuovere il dispositivo selezionato? Non potrà più controllare TabPanel finché non verrà associato di nuovo.",
            "Conferma rimozione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        Remote.RemovePairedDevice(id);
        RefreshDevices();
    }

    void RefreshDevices()
    {
        _pinValue.Text = FormatPin(Remote.GetPin3());
        _countValue.Text = Remote.PairedCount().ToString();
        _devices.SuspendLayout();
        _devices.Controls.Clear();

        var ids = Remote.PairedDevices();
        if (ids.Count == 0)
        {
            _devices.Controls.Add(new Label
            {
                Text = "Nessun dispositivo associato",
                Size = new Size(650, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Muted,
            });
        }
        else
        {
            int index = 0;
            foreach (var id in ids)
            {
                index++;
                var row = new Panel
                {
                    Size = new Size(650, 38),
                    BackColor = index % 2 == 0 ? Color.FromArgb(247, 249, 252) : Color.White,
                    Margin = new Padding(0, 0, 0, 3),
                };
                var number = new Label
                {
                    Text = index.ToString("00"),
                    Location = new Point(8, 4),
                    Size = new Size(36, 28),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = Muted,
                };
                var device = new Label
                {
                    Text = id,
                    Location = new Point(54, 4),
                    Size = new Size(480, 28),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Consolas", 9.5f),
                    ForeColor = TextColor,
                    AutoEllipsis = true,
                };
                var remove = new Button
                {
                    Text = "Rimuovi",
                    Location = new Point(548, 3),
                    Size = new Size(94, 30),
                    BackColor = Color.FromArgb(255, 242, 242),
                    ForeColor = Color.FromArgb(180, 45, 45),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                };
                remove.FlatAppearance.BorderColor = Color.FromArgb(244, 205, 205);
                remove.Click += (_, _) => RemoveDevice(id);
                row.Controls.AddRange(new Control[] { number, device, remove });
                _devices.Controls.Add(row);
            }
        }

        _devices.ResumeLayout();
    }

    static string FormatPin(string pin) => pin.Length == 6 ? $"{pin[..3]} {pin[3..]}" : pin;
}
