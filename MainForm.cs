namespace NotepadApp;

public sealed class MainForm : Form
{
    private readonly NotDefteri defter;
    private readonly NotListesi liste = new();
    private readonly TextBox arama = new() { Name = "Arama", AccessibleName = "Notlarda ara", PlaceholderText = "Başlık veya içerikte ara", Dock = DockStyle.Fill };
    private readonly TextBox baslik = new() { Name = "Baslik", AccessibleName = "Not başlığı", PlaceholderText = "Başlıksız not", Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = Gorunum.Kagit, Font = new Font("Georgia", 22) };
    private readonly RichTextBox icerik = new() { Name = "Icerik", AccessibleName = "Not içeriği", Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = Gorunum.Kagit, Font = new Font("Segoe UI", 12), DetectUrls = false, RichTextShortcutsEnabled = false };
    private readonly Label sayac = Gorunum.Etiket("", 15, Gorunum.Yesil, true);
    private readonly Label tarihler = Gorunum.Etiket("", 9, Gorunum.Soluk);
    private readonly Label durum = Gorunum.Etiket("", 10, Gorunum.Murekkep);
    private readonly Button kaydet = Gorunum.Dugme("Kaydet", "Kaydet", true);
    private readonly Button sil = Gorunum.Dugme("Sil", "Sil");
    private readonly Button aktar = Gorunum.Dugme("Aktar", "TXT dışa aktar");
    private Not? acik;
    private bool guncelleniyor;
    private bool hazir;

    public MainForm() : this(new NotDefteri(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219", "NotepadApp", "notlar.json"))) { }

    public MainForm(NotDefteri defter)
    {
        this.defter = defter;
        Text = "Fırat Not Defteri";
        using var simge = typeof(MainForm).Assembly.GetManifestResourceStream("NotepadApp.Icon")!;
        using var icon = new Icon(simge);
        Icon = (Icon)icon.Clone();
        Font = new Font("Segoe UI", 10);
        ForeColor = Gorunum.Murekkep;
        BackColor = Gorunum.Kagit;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(800, 550);
        AutoScaleMode = AutoScaleMode.Dpi;
        durum.Name = "Durum";
        durum.BackColor = Gorunum.Kenar;
        durum.Padding = new Padding(18, 0, 12, 0);
        durum.AutoEllipsis = false;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        var header = Gorunum.Etiket("Fırat Not Defteri", 23, Color.White, true);
        header.Padding = new Padding(22, 0, 0, 0);
        header.BackColor = Gorunum.Yesil;
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71));
        body.Controls.Add(KenarCubugu(), 0, 0);
        body.Controls.Add(YaziAlani(), 1, 0);
        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(body, 0, 1);
        layout.Controls.Add(durum, 0, 2);
        Controls.Add(layout);

        arama.TextChanged += (_, _) => Listele();
        liste.SelectedIndexChanged += (_, _) => SecimDegisti();
        baslik.TextChanged += (_, _) => Yazildi();
        icerik.TextChanged += (_, _) => Yazildi();
        kaydet.Click += (_, _) => Kaydet();
        sil.Click += (_, _) => Sil();
        aktar.Click += (_, _) => Aktar();
        Load += (_, _) => Yukle(true);
        FormClosing += (_, e) => { if (!TaslagiKapat()) e.Cancel = true; };
    }

    private Control KenarCubugu()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Gorunum.Kenar, Padding = new Padding(14, 12, 14, 8), ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 41));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(sayac, 0, 0);
        panel.Controls.Add(arama, 0, 1);
        panel.Controls.Add(liste, 0, 2);
        return panel;
    }

    private Control YaziAlani()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22, 15, 18, 10), ColumnCount = 1, RowCount = 6, Margin = Padding.Empty };
        foreach (int height in new[] { 49, 25, 48, 27 })
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
        var yeni = Gorunum.Dugme("Yeni", "Yeni not");
        var yukle = Gorunum.Dugme("Yukle", "Yeniden yükle");
        yeni.Click += (_, _) => Yeni();
        yukle.Click += (_, _) => { if (TaslagiKapat()) Yukle(false); };
        sil.ForeColor = Gorunum.Kiremit;
        actions.Controls.AddRange([yeni, kaydet, aktar, yukle, sil]);
        panel.Controls.Add(actions, 0, 0);
        panel.Controls.Add(Gorunum.Etiket("BAŞLIK", 9, Gorunum.Soluk, true), 0, 1);
        panel.Controls.Add(baslik, 0, 2);
        panel.Controls.Add(Gorunum.Etiket("NOT İÇERİĞİ", 9, Gorunum.Soluk, true), 0, 3);
        panel.Controls.Add(icerik, 0, 4);
        panel.Controls.Add(tarihler, 0, 5);
        return panel;
    }

    private bool Degisti => baslik.Text != (acik?.Baslik ?? "") || icerik.Text != (acik?.Icerik ?? "").ReplaceLineEndings("\n");

    private void Bildir(string metin, bool hata = false)
    {
        durum.Text = metin;
        durum.ForeColor = hata ? Gorunum.Kiremit : Gorunum.Murekkep;
        durum.AccessibleDescription = metin;
    }

    private void Yukle(bool ilk)
    {
        try
        {
            bool dosyaVar = defter.Yukle(ilk);
            hazir = true;
            var sec = defter.Ara(arama.Text);
            Ac(sec.FirstOrDefault(n => n.Id == acik?.Id) ?? sec.FirstOrDefault());
            Bildir(dosyaVar ? "Notlar diskten yüklendi." : "Yeni defter hazır. İlk notunuzu yazabilirsiniz.");
        }
        catch (Exception ex) when (DosyaHatasi(ex))
        {
            DugmeleriAyarla();
            Bildir(ex.Message + "  •  Dosyayı kontrol edip yeniden yükleyin.", true);
        }
    }

    private void Listele()
    {
        var bulunan = defter.Ara(arama.Text);
        guncelleniyor = true;
        liste.BeginUpdate();
        try
        {
            liste.Items.Clear();
            liste.Items.AddRange(bulunan.ToArray());
            liste.SelectedIndex = bulunan.FindIndex(n => n.Id == acik?.Id);
            sayac.Text = arama.Text.Trim().Length == 0 ? $"Notlarım  ·  {bulunan.Count}" : $"Sonuçlar  ·  {bulunan.Count}";
        }
        finally { liste.EndUpdate(); guncelleniyor = false; }
    }

    private void Ac(Not? not)
    {
        guncelleniyor = true;
        acik = not;
        baslik.Text = not?.Baslik ?? "";
        icerik.Text = not?.Icerik ?? "";
        icerik.ClearUndo();
        tarihler.Text = not is null ? "Yeni not" : $"Oluşturma  {not.Olusturulma.ToLocalTime():dd.MM.yyyy HH:mm}     •     Düzenleme  {not.Duzenlenme.ToLocalTime():dd.MM.yyyy HH:mm}";
        Listele();
        DugmeleriAyarla();
    }

    private void SecimDegisti()
    {
        if (guncelleniyor || liste.SelectedItem is not Not secim || secim.Id == acik?.Id) return;
        if (TaslagiKapat()) Ac(secim);
        else Listele();
    }

    private void Yeni()
    {
        if (!hazir || !TaslagiKapat()) return;
        Ac(null);
        baslik.Focus();
        Bildir("Yeni not için başlık ve içerik yazın.");
    }

    private bool TaslagiKapat()
    {
        if (!Degisti) return true;
        var karar = MessageBox.Show(this, "Bu nottaki değişiklikleri kaydetmek ister misiniz?", "Kaydedilmemiş değişiklikler",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        return karar == DialogResult.No || (karar == DialogResult.Yes && Kaydet());
    }

    private void Yazildi()
    {
        if (guncelleniyor) return;
        DugmeleriAyarla();
        Bildir(Degisti ? "Kaydedilmemiş değişiklikler  •  Ctrl+S ile kaydedin." : "Değişiklik yok.");
    }

    private void DugmeleriAyarla()
    {
        baslik.ReadOnly = icerik.ReadOnly = !hazir;
        kaydet.Enabled = hazir && Degisti;
        kaydet.BackColor = kaydet.Enabled ? Gorunum.Yesil : Gorunum.Kenar;
        sil.Enabled = hazir && acik != null;
        aktar.Enabled = !string.IsNullOrWhiteSpace(baslik.Text) || icerik.TextLength > 0;
        Text = (Degisti ? "* " : "") + (acik?.Baslik ?? "Yeni not") + " — Fırat Not Defteri";
    }

    private bool Kaydet()
    {
        if (!hazir) return false;
        if (!Degisti) return true;
        try
        {
            var saved = defter.Kaydet(acik?.Id, baslik.Text, icerik.Text);
            if (!defter.Ara(arama.Text).Any(n => n.Id == saved.Id)) arama.Clear();
            Ac(saved);
            Bildir("Kaydedildi  •  " + saved.Baslik);
            return true;
        }
        catch (Exception ex) when (DosyaHatasi(ex))
        {
            Bildir(ex.Message, true);
            if (string.IsNullOrWhiteSpace(baslik.Text)) baslik.Focus();
            return false;
        }
    }

    private void Sil()
    {
        if (acik == null) return;
        string soru = $"“{acik.Baslik}” notu silinsin mi?" + (Degisti ? " Kaydedilmemiş düzenlemeler de silinecek." : "");
        if (MessageBox.Show(this, soru, "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try
        {
            defter.Sil(acik.Id);
            Ac(defter.Ara(arama.Text).FirstOrDefault());
            Bildir("Not silindi.");
        }
        catch (Exception ex) when (DosyaHatasi(ex)) { Bildir(ex.Message, true); }
    }

    private void Aktar()
    {
        string ad = string.Concat(baslik.Text.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim();
        using var dialog = new SaveFileDialog { Title = "Notu dışa aktar", Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt", AddExtension = true, FileName = (ad.Length == 0 ? "Not" : ad[..Math.Min(80, ad.Length)]) + ".txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            NotDefteri.DisariAktar(dialog.FileName, baslik.Text, icerik.Text);
            Bildir("TXT kaydedildi  •  " + Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex) when (DosyaHatasi(ex)) { Bildir(ex.Message, true); }
    }

    private static bool DosyaHatasi(Exception ex) => ex is IOException or UnauthorizedAccessException
        or InvalidDataException or ArgumentException or InvalidOperationException;

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.N: Yeni(); return true;
            case Keys.Control | Keys.S: Kaydet(); return true;
            case Keys.Control | Keys.F: arama.Focus(); arama.SelectAll(); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}