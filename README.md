# GreetingMail Studio

Kurumsal yılbaşı, bayram ve özel gün tebrik iletişimleri için geliştirilmiş, açık kaynaklı **C# / .NET 8 Windows Forms** masaüstü uygulaması.

## Öne Çıkan Özellikler

* **Çoklu Gönderen Hesap Yönetimi:** SMTP ve Office 365 hesaplarını ekleme, varsayılan hesap seçme ve hesap bazlı imza tanımlama.
* **Alıcı Listesi ve İçe Aktarma:** `.xlsx` ve `.csv` dosyalarından toplu alıcı yükleme, e-posta doğrulama, mükerrer kayıt engelleme ve manuel alıcı ekleme/silme.
* **Dinamik Şablon Değişkenleri:** Konu ve gövde metinlerinde `{Hitap}`, `{Ad}`, `{Soyad}`, `{AdSoyad}`, `{Ünvan}` ve `{Şirket}` etiketleri ile kişiselleştirme.
* **HTML ve Medya Desteği:** HTML modu, satır içi görsel ekleme (`<img>`), çoklu dosya eki ve imza ekleme seçeneği.
* **Kontrollü Gönderim Akışı:** Gönderimler arası gecikme süresi (`sn`), **Duraklat / Devam Et**, **Durdur**, canlı durum özeti ve konsol log çıktısı.
* **Yerel Raporlama ve Güvenlik:** Gönderim geçmişi kayıtları (`ReportsForm`) ve DPAPI tabanlı yerel kimlik bilgisi koruması.

## Proje Yapısı

* `Program.cs` — Uygulama giriş noktası.
* `Forms/MainForm.cs` — Ana arayüz, `SplitContainer` yerleşimi ve gönderim orkestrasyonu.
* `Forms/AccountManagerForm.cs` — Gönderen hesap ve imza yönetimi.
* `Forms/ReportsForm.cs` — Gönderim raporları ekranı.
* `Forms/HelpForm.cs` — Kullanım rehberi.
* `Forms/TermsForm.cs` — Kullanım koşulları onayı.
* `Forms/Theme.cs` — Renk paleti, buton ve grid stilleri.
* `Models/AppModels.cs` — Ayarlar, alıcı satırı ve geçmiş kayıt modelleri.
* `Services/ExcelService.cs` — Excel/CSV okuma ve e-posta doğrulama.
* `Services/MailService.cs` — Şablon işleme ve e-posta gönderimi.
* `Services/LocalStorageService.cs` — Ayar ve tarihçe kalıcılığı.
* `Services/DpapiHelper.cs` — Hassas verilerin şifrelenmesi.

## Kurulum ve Çalıştırma

1. **.NET 8 SDK** (Windows) kurulu olduğundan emin olun.
2. Depoyu veya arşivi açıp proje dizinine geçin:
   ```bash
   cd GreetingMailStudio
   dotnet restore
   dotnet build -c Release
   dotnet run --project GreetingMailStudio.csproj


## Kullanım Notları
MainForm, ilk açılışta tam ekran (Maximized) başlar ve sol alıcı paneli ile sağ editör panelini dengeli oranlarda hizalar.
Toplu gönderimlerde hesap sağlayıcınızın günlük/dakikalık limitlerine uygun gecikme değeri (Gecikme (sn)) belirleyin.
Bu araç yalnızca kutlama, tebrik ve izinli kurumsal ilişki iletişimleri amacıyla tasarlanmıştır.

