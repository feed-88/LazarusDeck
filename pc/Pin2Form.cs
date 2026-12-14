namespace TabPanel;

/// <summary>PIN 2 management and the shared paired-device list.</summary>
sealed class Pin2Form : Form
{
    readonly Label _pinValue;
    readonly Label _countValue;
    readonly ListBox _devices;

    public Pin2Form()
    {
        Text = "TabPanel - Gestione PIN 2";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(520, 430);
        Font = new Font("Segoe UI", 10f);
        BackColor = Color.White;

        var title = new Label
        {
            Text = "Gestione PIN 2",
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 45, 80),
            AutoSize = true,
            Location = new Point(24, 20),
        };
        var pinCaption = Caption("PIN DI ASSOCIAZIONE", 24, 76);
        _pinValue = new Label
        {
            AutoSize = true,
            Location = new Point(24, 100),
            Font = new Font("Consolas", 25f, FontStyle.Bold),
            ForeColor = Color.FromArgb(17, 91, 174),
        };
        var regenerate = new Button
        {
            Text = "Rigenera PIN 2",
            Location = new Point(330, 100),
            Size = new Size(166, 36),
            BackColor = Color.FromArgb(17, 91, 174),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
        };
        regenerate.FlatAppearance.BorderSize = 0;
        regenerate.Click += (_, _) =>
        {
            if (MessageBox.Show("Generare un nuovo PIN 2?", "Conferma",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _pinValue.Text = FormatPin(Remote.RegeneratePin2());
        };

        _countValue = new Label
        {
            AutoSize = true,
            Location = new Point(24, 158),
            ForeColor = Color.FromArgb(35, 48, 65),
        };
        var devicesCaption = Caption("DISPOSITIVI ASSOCIATI", 24, 192);
        _devices = new ListBox
        {
            Location = new Point(24, 216),
            Size = new Size(472, 132),
            Font = new Font("Consolas", 9.5f),
            IntegralHeight = false,
        };
        var remove = new Button
        {
            Text = "Rimuovi dispositivo",
            Location = new Point(24, 362),
            Size = new Size(166, 34),
        };
        remove.Click += (_, _) => RemoveSelected();

        var close = new Button
        {
            Text = "Chiudi",
            DialogResult = DialogResult.OK,
            Location = new Point(396, 362),
            Size = new Size(100, 34),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            BackColor = Color.FromArgb(17, 91, 174),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
        };
        close.FlatAppearance.BorderSize = 0;

        Controls.AddRange(new Control[] { title, pinCaption, _pinValue, regenerate,
            _countValue, devicesCaption, _devices, remove, close });
        AcceptButton = close;
        CancelButton = close;
        RefreshDevices();
    }

    void RemoveSelected()
    {
        if (_devices.SelectedItem is not string id) return;
        if (MessageBox.Show("Rimuovere il dispositivo selezionato? Non potrà più controllare TabPanel finché non verrà associato di nuovo.",
            "Conferma rimozione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        Remote.RemovePairedDevice(id);
        RefreshDevices();
    }

    void RefreshDevices()
    {
        _pinValue.Text = FormatPin(Remote.GetPin2());
        _countValue.Text = "Dispositivi associati: " + Remote.PairedCount();
        _devices.BeginUpdate();
        _devices.Items.Clear();
        foreach (var id in Remote.PairedDevices()) _devices.Items.Add(id);
        _devices.EndUpdate();
        if (_devices.Items.Count == 0) _devices.Items.Add("Nessun dispositivo associato");
    }

    static Label Caption(string text, int x, int y) => new()
    {
        Text = text,
        AutoSize = true,
        Location = new Point(x, y),
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
        ForeColor = Color.FromArgb(95, 108, 125),
    };

    static string FormatPin(string pin) => pin.Length == 6 ? $"{pin[..3]} {pin[3..]}" : pin;
}
