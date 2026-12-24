
# GreetingMail Studio

**GreetingMail Studio**, kurumsal yılbaşı, bayram ve özel gün tebrik iletişimlerini kişiselleştirilmiş ve kontrollü şekilde yönetmek için geliştirilmiş, açık kaynaklı **C# / .NET 8 Windows Forms** masaüstü uygulamasıdır.

## ✨ Öne Çıkan Özellikler

- **Çoklu Gönderen Hesap Yönetimi:** SMTP ve Office 365 hesaplarını ekleme, varsayılan hesap belirleme ve hesap bazlı imza tanımlama.
- **Alıcı Listesi ve İçe Aktarma:** `.xlsx` ve `.csv` dosyalarından toplu alıcı yükleme, e-posta adresi doğrulama, mükerrer kayıtları engelleme ve manuel alıcı ekleme/silme.
- **Dinamik Şablon Değişkenleri:** Konu ve e-posta gövdesinde `{Hitap}`, `{Ad}`, `{Soyad}`, `{AdSoyad}`, `{Ünvan}` ve `{Şirket}` değişkenleriyle kişiselleştirme.
- **HTML ve Medya Desteği:** HTML e-posta içeriği, satır içi görseller (`<img>`), birden fazla dosya eki ve imza ekleme.
- **Kontrollü Gönderim Akışı:** Gönderimler arasında yapılandırılabilir gecikme, Duraklat / Devam Et / Durdur kontrolleri, canlı durum özeti ve konsol log çıktısı.
- **Çoklu Dil Desteği:** Durum çubuğundaki dil menüsü üzerinden 11 farklı dilde arayüz ve `settings.json` üzerinden tercih kalıcılığı.
- **Modern ve Responsive Arayüz:** `TableLayoutPanel` tabanlı esnek yerleşim, `SplitContainer` ile dengeli panel oranları ve `ConfigureGridColumns()` üzerinden açık sütun tanımları.
- **Yerel Raporlama ve Güvenlik:** `ReportsForm` üzerinden gönderim geçmişi takibi ve DPAPI tabanlı yerel kimlik bilgisi koruması.

## 🌍 Çoklu Dil Desteği

Uygulama aşağıdaki 11 dili desteklemektedir:

| Dil | Kod |
|---|---|
| English | `en` |
| Türkçe | `tr` |
| 中文 (Mandarin) | `zh` |
| हिन्दी (Hindi) | `hi` |
| Español | `es` |
| Français | `fr` |
| العربية (Arabic) | `ar` |
| বাংলা (Bengali) | `bn` |
| Português | `pt` |
| Русский (Russian) | `ru` |
| Deutsch (German) | `de` |

### Dil Değiştirme

1. Uygulamayı başlatın.
2. Alt durum çubuğundaki 🌐 **Dil** menüsünü açın.
3. Kullanmak istediğiniz dili seçin.
4. Uygulama yeniden başlatılarak seçilen dil etkinleştirilir.
5. Dil tercihi `settings.json` dosyasında saklanır.

## 📁 Proje Yapısı

```text
GreetingMailStudio/
│
├── Forms/
│   ├── MainForm.cs              # Ana arayüz ve gönderim orkestrasyonu
│   ├── AccountManagerForm.cs    # Gönderen hesap ve imza yönetimi
│   ├── ReportsForm.cs           # Gönderim raporları
│   ├── HelpForm.cs              # Kullanım rehberi
│   ├── TermsForm.cs             # Kullanım koşulları
│   └── Theme.cs                 # Tema, renk paleti ve arayüz stilleri
│
├── Models/
│   └── AppModels.cs             # Uygulama veri modelleri
│
├── Services/
│   ├── LocalizationService.cs   # Çoklu dil yönetimi
│   ├── ExcelService.cs           # Excel/CSV okuma ve e-posta doğrulama
│   ├── MailService.cs            # Şablon işleme ve e-posta gönderimi
│   ├── LocalStorageService.cs    # Ayar ve geçmiş kayıtları
│   └── DpapiHelper.cs            # Hassas verilerin korunması
│
├── Localization/
│   ├── en.json                  # İngilizce çeviriler
│   ├── tr.json                  # Türkçe çeviriler
│   └── ...                      # Diğer dil dosyaları
│
└── Program.cs                   # Uygulama giriş noktası
```

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git (kaynak kodunu klonlamak için)

### 1. Depoyu Klonlayın

```bash
git clone <repo-url>
cd GreetingMailStudio
```

### 2. Bağımlılıkları Yükleyin

```bash
dotnet restore
```

### 3. Release Modunda Derleyin

```bash
dotnet build -c Release
```

### 4. Uygulamayı Başlatın

```bash
dotnet run --project GreetingMailStudio.csproj
```

## 📖 Kullanım Notları

- Uygulama ilk açılışta tam ekran (`Maximized`) olarak başlar.
- Ana ekran, sol tarafta alıcı listesi ve sağ tarafta e-posta düzenleme alanı olacak şekilde yapılandırılmıştır.
- Toplu gönderimlerde SMTP veya Office 365 sağlayıcınızın günlük ve dakikalık gönderim limitlerini dikkate alın.
- Gönderimler arasındaki bekleme süresini **Gecikme (sn)** alanından yapılandırın.
- Gönderim işlemini ihtiyaç halinde duraklatabilir, devam ettirebilir veya durdurabilirsiniz.
- E-posta gönderimlerini yalnızca izinli ve meşru kurumsal iletişim kapsamında gerçekleştirin.

## 🔐 Güvenlik ve Gizlilik

- Hassas hesap bilgileri Windows DPAPI kullanılarak yerel ortamda korunur.
- E-posta hesaplarının erişim bilgilerini üçüncü kişilerle paylaşmayın.
- Toplu gönderimlerde alıcıların iletişim izinlerine ve ilgili veri koruma mevzuatına uyun.
- Uygulamayı kullanırken SMTP ve Microsoft 365 güvenlik politikalarını dikkate alın.

## 📄 Lisans

Bu proje **MIT Lisansı** altında açık kaynak olarak sunulmaktadır.

Daha fazla bilgi için `LICENSE` dosyasını inceleyebilirsiniz.

## Preview 

<img width="1916" height="1034" alt="ss1" src="https://github.com/user-attachments/assets/43793364-e8a1-4c15-9f01-3da64b4fe0ce" />
<img width="1915" height="1029" alt="Ss2" src="https://github.com/user-attachments/assets/c7944edf-527a-4538-b62e-adf501e54052" />
