using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using NotepadApp;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var temp = Directory.CreateTempSubdirectory("NotepadChecks-");
        try
        {
            Depolama(Path.Combine(temp.FullName, "store.json"));
            Pencere(Path.Combine(temp.FullName, "ui.json"), args.Length == 0 ? null : args[0]);
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        finally
        {
            foreach (var file in temp.GetFiles()) file.Delete();
            temp.Delete();
        }
    }

    private static void Dogrula(bool uygun, string konu)
    {
        if (!uygun) throw new InvalidOperationException(konu);
        Console.WriteLine("OK  " + konu);
    }

    private static void HataBekle<T>(Action islem) where T : Exception
    {
        try { islem(); }
        catch (T) { return; }
        throw new InvalidOperationException(typeof(T).Name + " bekleniyordu.");
    }

    private static void Depolama(string dosya)
    {
        var defter = new NotDefteri(dosya);
        Dogrula(!defter.Yukle(true) && !File.Exists(dosya), "İlk açılış boş defter");
        HataBekle<FileNotFoundException>(() => defter.Yukle());
        HataBekle<ArgumentException>(() => defter.Kaydet(null, "  ", "Taslak"));
        var ilk = defter.Kaydet(null, "İstanbul", "Birinci satır\nİkinci satır");
        var diger = defter.Kaydet(null, "Okuma", "İSTANBUL üzerine bir deneme.");
        var yeni = defter.Kaydet(ilk.Id, "İstanbul rotası", ilk.Icerik + "\nÜçüncü satır.");
        Dogrula(yeni.Id == ilk.Id && yeni.Olusturulma == ilk.Olusturulma && yeni.Duzenlenme >= ilk.Duzenlenme,
            "Düzenleme kimliği ve oluşturma tarihini korudu");
        Dogrula(defter.Ara("istanbul").Count == 2, "Türkçe başlık ve içerikte arama");

        var ikinci = new NotDefteri(dosya);
        ikinci.Yukle();
        Dogrula(ikinci.Notlar.SequenceEqual(defter.Notlar), "JSON yeniden okununca tüm alanlar aynı");
        var txt = Path.ChangeExtension(dosya, ".txt");
        NotDefteri.DisariAktar(txt, yeni.Baslik, yeni.Icerik);
        Dogrula(File.ReadAllText(txt) == yeni.Baslik + Environment.NewLine + Environment.NewLine + yeni.Icerik,
            "Türkçe çok satırlı TXT çıktısı");
        HataBekle<ArgumentException>(() => NotDefteri.DisariAktar(dosya, "X", "Y"));

        defter.Sil(diger.Id);
        HataBekle<IOException>(() => ikinci.Kaydet(null, "Eski sürüm", ""));
        ikinci.Yukle();
        Dogrula(ikinci.Notlar.Count == 1 && ikinci.Notlar[0] == yeni, "Silme kalıcı ve eski oturum başka kaydı ezemedi");

        var once = File.ReadAllBytes(dosya);
        using (var kilit = new FileStream(dosya + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
            HataBekle<IOException>(() => defter.Sil(yeni.Id));
        Dogrula(once.SequenceEqual(File.ReadAllBytes(dosya)) && defter.Notlar.Count == 1, "Kilitli dosyada yarım kayıt oluşmadı");

        File.WriteAllText(dosya, "{bozuk");
        var bozuk = new NotDefteri(dosya);
        HataBekle<InvalidDataException>(() => bozuk.Yukle(true));
        HataBekle<InvalidOperationException>(() => bozuk.Kaydet(null, "Yedek", ""));
        Dogrula(File.ReadAllText(dosya) == "{bozuk", "Bozuk dosyanın üzerine yazılmadı");
        File.WriteAllText(dosya, "[{}]");
        HataBekle<InvalidDataException>(() => bozuk.Yukle());
        File.WriteAllBytes(dosya, once);
        Dogrula(bozuk.Yukle() && bozuk.Notlar.Single() == yeni, "Onarılan dosya tekrar yüklendi");
    }

    private static T Bul<T>(Form form, string isim) where T : Control =>
        (T)form.Controls.Find(isim, true).Single();

    private static void Pencere(string dosya, string? ekranlar)
    {
        using (var form = new MainForm(new NotDefteri(dosya)))
        {
            form.Show();
            Application.DoEvents();
            var baslik = Bul<TextBox>(form, "Baslik");
            var icerik = Bul<RichTextBox>(form, "Icerik");
            var kaydet = Bul<Button>(form, "Kaydet");
            var yeni = Bul<Button>(form, "Yeni");
            var liste = Bul<ListBox>(form, "NotListesi");
            foreach (var (ad, metin) in new[]{
                ("Okuma listesi", "Bu hafta için iki metin seç.\n\nOkurken her bölümden bir soruyu not al."),
                ("Kanyon yürüyüşü", "Rota notları\n\nSabah kıyı yolundan başlayıp seyir terasında mola ver.\nDönüşte çizim için bir manzara seç."),
                ("Proje notları", "Not defterinde veri akışı\n\n• Başlığı ve içeriği formdan al.\n• Not nesnesini JSON dosyasına kaydet.\n• Sonraki açılışta koleksiyonu dosyadan yükle.")})
            {
                yeni.PerformClick();
                baslik.Text = ad;
                icerik.Text = metin;
                kaydet.PerformClick();
            }
            Dogrula(liste.Items.Count == 3 && !kaydet.Enabled, "Pencereden üç not kaydedildi");
            Goruntu(form, ekranlar, "defter");
            Bul<TextBox>(form, "Arama").Text = "kanyon";
            Dogrula(liste.Items.Count == 1, "Liste arama alanından filtrelendi");
            liste.SelectedIndex = 0;
            Dogrula(baslik.Text == "Kanyon yürüyüşü", "Listeden seçilen not düzenleyicide");
            icerik.AppendText("\n\nYanıma alacaklarım: su, defter ve kalem.");
            kaydet.PerformClick();
            Goruntu(form, ekranlar, "arama");
            form.Close();
        }
        using var tekrar = new MainForm(new NotDefteri(dosya));
        tekrar.Show();
        Application.DoEvents();
        Dogrula(Bul<ListBox>(tekrar, "NotListesi").Items.Count == 3 &&
            Bul<RichTextBox>(tekrar, "Icerik").Text.Contains("kalem."), "Pencere kapatılıp açılınca düzenleme korundu");
        var taslak = Bul<RichTextBox>(tekrar, "Icerik");
        taslak.AppendText(" Taslak");
        Onayla(tekrar, "Kaydedilmemiş değişiklikler", 2, () => Bul<Button>(tekrar, "Yeni").PerformClick());
        Dogrula(taslak.Text.EndsWith(" Taslak"), "Vazgeçilen geçiş taslağı korudu");
        Onayla(tekrar, "Notu sil", 7, () => Bul<Button>(tekrar, "Sil").PerformClick());
        Dogrula(Bul<ListBox>(tekrar, "NotListesi").Items.Count == 3, "Silme reddedilince kayıt korundu");
        Onayla(tekrar, "Notu sil", 6, () => Bul<Button>(tekrar, "Sil").PerformClick());
        Bul<Button>(tekrar, "Yukle").PerformClick();
        Dogrula(Bul<ListBox>(tekrar, "NotListesi").Items.Count == 2, "Onaylı silme ve elle yeniden yükleme");
        tekrar.Close();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string sinif, string baslik);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr window, uint command);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

    private static void Onayla(Form sahip, string baslik, int yanit, Action goster)
    {
        // Yalnızca bu test penceresinin açtığı onay kutusuna yanıt ver.
        bool bulundu = false;
        using var timer = new System.Windows.Forms.Timer { Interval = 80 };
        timer.Tick += (_, _) =>
        {
            var dialog = FindWindow("#32770", baslik);
            if (dialog == IntPtr.Zero || GetWindow(dialog, 4) != sahip.Handle) return;
            timer.Stop();
            bulundu = true;
            SendMessage(dialog, 0x0111, (IntPtr)yanit, IntPtr.Zero);
        };
        timer.Start();
        goster();
        Dogrula(bulundu, baslik + " onay kutusu");
    }

    [DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr window, IntPtr dc, uint flags);

    private static void Goruntu(Form form, string? klasor, string ad)
    {
        if (klasor == null) return;
        Directory.CreateDirectory(klasor);
        form.Refresh();
        Application.DoEvents();
        using var image = new Bitmap(form.Width, form.Height);
        using var g = Graphics.FromImage(image);
        var dc = g.GetHdc();
        try { if (!PrintWindow(form.Handle, dc, 2)) throw new IOException("Pencere görüntüsü alınamadı."); }
        finally { g.ReleaseHdc(dc); }
        image.Save(Path.Combine(klasor, ad + ".png"), ImageFormat.Png);
    }
}