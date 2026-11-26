# Fırat Not Defteri

Başlık ve içerikten oluşan notları Windows üzerinde düzenlemek, aramak ve düz metin olarak dışa aktarmak için hazırlanmış bir masaüstü uygulaması. Notlar kullanıcının bilgisayarında JSON dosyasında saklanır.

**YMH219 Nesne Tabanlı Programlama · Muhammed AHMED · 250541604**

## Teknolojiler

C#, .NET 10, Windows Forms, `System.IO` ve `System.Text.Json`. Haricî NuGet paketi veya çevrimiçi hizmet gerekmez.

## Kurulum ve çalıştırma

Kaynak koddan çalıştırmak için Windows x64, Git ve .NET 10 SDK gerekir. [Microsoft .NET 10 indirmeleri](https://dotnet.microsoft.com/download/dotnet/10.0)

```powershell
git clone https://github.com/MuhammedAHMED7/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet build NotepadApp.csproj -c Release
dotnet run --project NotepadApp.csproj -c Release --no-build
```

Visual Studio'da .NET 10 destekli bir sürüm ve **.NET masaüstü geliştirme** iş yüküyle `NotepadApp.csproj` dosyasını açıp F5'e basabilirsiniz. Hazır Windows paketini kullanıyorsanız ZIP'in tamamını bir klasöre çıkarın, **.NET Desktop Runtime 10 x64** kurulu olduğundan emin olun ve `NotepadApp.exe` dosyasını açın.

## Temel özellikler

- **Yeni not** ile boş bir sayfa açın. Başlık ve içerik girip **Kaydet** düğmesine basın. Başlık zorunludur. Kaydedilen not listenin üstünde görünür.
- Soldaki listeden bir not seçerek düzenleyin. Oluşturma zamanı korunur, düzenleme zamanı her kayıtta güncellenir. **Sil** işlemi onay ister.
- Arama alanına başlıktan veya içerikten bir sözcük yazın. Arama Türkçe büyük ve küçük harfleri dikkate alır. Alanı temizleyince tüm notlar listelenir.
- **TXT dışa aktar** ekrandaki başlık ve içeriği seçtiğiniz konuma UTF-8 olarak yazar. Kaydedilmemiş bir taslağı da bu yolla dışa aktarabilirsiniz.
- **Yeniden yükle** diskteki son notları okur. Not değiştirirken, yeni not açarken, yeniden yüklerken veya pencereyi kapatırken düzenlenmiş taslak için kaydetme, vazgeçme ve iptal seçenekleri sunulur.

| Kısayol | İşlem |
|---|---|
| Ctrl+N | Yeni not |
| Ctrl+S | Açık notu kaydet |
| Ctrl+F | Arama alanına geç |

## Dosya düzeni ve hata yönetimi

Notlar `%LOCALAPPDATA%\YMH219\NotepadApp\notlar.json` yolunda saklanır. İlk açılışta dosya yoksa boş defter açılır. İlk başarılı kayıt dosyayı oluşturur. Yükleme sırasında geçersiz JSON, yinelenen kimlik veya eksik alan algılanırsa hata gösterilir. Bozuk dosyanın bir kopyasını alıp dosyayı onardıktan sonra **Yeniden yükle** ile tekrar deneyebilirsiniz.

Kayıt sırasında aynı klasörde geçici bir dosya yazılır. Yazım tamamlanınca hedef dosya değiştirilir. Birden fazla pencere açıldığında kilit dosyası yazma işlemlerini sıralar. İçerik özeti önceki sürümle uyuşmazsa son değişikliği ezmek yerine uygulama uyarı verir. Açık taslağı TXT olarak saklayıp diskteki sürümü yeniden yükleyebilirsiniz.

## Sınıf tasarımı

| Sınıf | Sorumluluk |
|---|---|
| `Not` | Kimlik, başlık, içerik ve iki zaman damgasını taşır. |
| `NotDefteri` | `List<Not>` koleksiyonunu yönetir. Arama, JSON okuma/yazma, doğrulama ve TXT çıktısını gerçekleştirir. |
| `MainForm` | Seçim, taslak, kaydetme onayı, kullanıcı işlemleri ve durum mesajlarını yönetir. |
| `NotListesi`, `Gorunum` | Liste satırlarını çizer ve ortak görsel ayarları tanımlar. |

## Ekran görüntüleri

Üç örnek notla ana pencere ve seçili notun içeriği.

![Üç not içeren defter](docs/defter.png)

Başlık aramasından sonra seçilen notun düzenlenip kaydedilmiş hâli.

![Kanyon sözcüğüyle filtrelenmiş not listesi](docs/arama.png)

## Test ve sınırlamalar

```powershell
dotnet run --project tests/Notepad.Checks.csproj -c Release
```

Testler geçici klasörde çalışır. İlk açılış, ekleme, düzenleme, silme, yeniden yükleme, Türkçe arama, UTF-8 TXT çıktısı, geçersiz veri, dosya kilidi ve iki oturum arasında çakışma denetlenir. Pencere testleri ayrıca taslak ve silme onaylarını, arama sonucundan seçimi ve yeniden açıldığında içeriğin korunmasını sınar.

Notlar düz metindir. Tuş vuruşları otomatik kaydedilmez. Düzenlemeyi kalıcılaştırmak için **Kaydet** kullanılır. JSON ve dışa aktarılan TXT dosyaları şifrelenmez. Bulut eşitlemesi ve silinen notlar için geri dönüşüm kutusu bulunmaz.
