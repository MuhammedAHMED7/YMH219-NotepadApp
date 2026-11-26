using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NotepadApp;

public sealed class NotDefteri(string dosya)
{
    private static readonly JsonSerializerOptions Bicim = new() { WriteIndented = true };
    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
    private List<Not> notlar = [];
    private string? surum;
    private bool yuklendi;

    public string Dosya { get; } = Path.GetFullPath(dosya);
    public IReadOnlyList<Not> Notlar => notlar.AsReadOnly();

    private byte[]? Oku()
    {
        try
        {
            using var file = new FileStream(Dosya, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            using var buffer = new MemoryStream();
            file.CopyTo(buffer);
            return buffer.ToArray();
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    private static string? Imza(byte[]? data) => data is null ? null : Convert.ToHexString(SHA256.HashData(data));

    public bool Yukle(bool ilkAcilis = false)
    {
        var bytes = Oku();
        if (bytes is null && !ilkAcilis)
            throw new FileNotFoundException("Not dosyası bulunamadı. İlk kayıtta oluşturulur.", Dosya);

        List<Not> okunan = [];
        if (bytes is not null)
        {
            try
            {
                okunan = JsonSerializer.Deserialize<List<Not>>(bytes, Bicim)
                    ?? throw new InvalidDataException("Not listesi boş bir JSON değerinden oluşuyor.");
            }
            catch (JsonException ex) { throw new InvalidDataException("Not dosyası geçerli JSON içermiyor.", ex); }

            var ids = new HashSet<Guid>();
            foreach (var n in okunan)
                if (n is null || n.Id == Guid.Empty || !ids.Add(n.Id) || string.IsNullOrWhiteSpace(n.Baslik)
                    || n.Icerik is null || n.Olusturulma == default || n.Duzenlenme < n.Olusturulma)
                    throw new InvalidDataException("Dosyada eksik, yinelenen veya geçersiz bir not var.");
        }

        notlar = okunan;
        surum = Imza(bytes);
        yuklendi = true;
        return bytes is not null;
    }

    public Not Kaydet(Guid? id, string baslik, string icerik)
    {
        if (string.IsNullOrWhiteSpace(baslik)) throw new ArgumentException("Not için bir başlık yazın.");
        var now = DateTimeOffset.Now;
        var eski = id.HasValue ? Bul(id.Value) : null;
        var yeni = new Not(eski?.Id ?? Guid.NewGuid(), baslik.Trim(), icerik,
            eski?.Olusturulma ?? now, eski is not null && now < eski.Duzenlenme ? eski.Duzenlenme : now);
        var liste = new List<Not>(notlar);
        if (eski is null) liste.Add(yeni);
        else liste[liste.IndexOf(eski)] = yeni;
        Yaz(liste);
        return yeni;
    }

    public void Sil(Guid id)
    {
        var secilen = Bul(id);
        var liste = new List<Not>(notlar);
        liste.Remove(secilen);
        Yaz(liste);
    }

    private Not Bul(Guid id) => notlar.FirstOrDefault(n => n.Id == id)
        ?? throw new InvalidOperationException("Seçilen not bulunamadı. Listeyi yeniden yükleyin.");

    public List<Not> Ara(string sorgu)
    {
        string aranan = sorgu.Trim();
        return notlar.Where(n => Turkce.IndexOf(n.Baslik, aranan, CompareOptions.IgnoreCase) >= 0
            || Turkce.IndexOf(n.Icerik, aranan, CompareOptions.IgnoreCase) >= 0)
            .OrderByDescending(n => n.Duzenlenme).ToList();
    }

    private void Yaz(List<Not> aday)
    {
        if (!yuklendi) throw new InvalidOperationException("Dosya okunamadı. Onarıp yeniden yükleyin.");
        Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
        using var kilit = new FileStream(Dosya + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        if (Imza(Oku()) != surum)
            throw new IOException("Dosya başka bir işlemde değişti. Taslağınızı TXT olarak dışa aktarıp yeniden yükleyin.");

        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(aday, Bicim);
        AtomikYaz(Dosya, bytes);
        notlar = aday;
        surum = Imza(bytes);
    }

    private static void AtomikYaz(string hedef, byte[] bytes)
    {
        string gecici = hedef + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var file = new FileStream(gecici, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes);
                file.Flush(true);
            }
            File.Move(gecici, hedef, true);
        }
        finally { File.Delete(gecici); }
    }

    public static void DisariAktar(string hedef, string baslik, string icerik)
    {
        if (!Path.GetExtension(hedef).Equals(".txt", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Dışa aktarmak için .txt uzantılı bir dosya seçin.");
        AtomikYaz(hedef, Encoding.UTF8.GetBytes(baslik + Environment.NewLine + Environment.NewLine + icerik));
    }
}