# GreetingMail Studio (.NET 8 WinForms)

GitHub'da ücretsiz/açık kaynak yayınlanmaya uygun kurumsal tebrik ve kutlama e-posta aracı.

## Özellikler

- **Dock & Responsive Düzen:** Tam ekranda bozulmayan `TableLayoutPanel` ve doğru `Dock` ekleme sırası.
- **Tablo Başlıkları:** `ConfigureGridColumns()` ile açık sütun tanımları ve `ColumnHeadersVisible = true`.

## 🌐 Çok Dili Destek

GreetingMail Studio şu 11 dili desteklemektedir:

| Dil | Kod | 
|-----|-----|
| English | en |
| Türkçe | tr |
| 中文 (Mandarin) | zh |
| हिन्दी (Hindi) | hi |
| Español | es |
| Français | fr |
| العربية (Arabic) | ar |
| বাংলা (Bengali) | bn |
| Português | pt |
| Русский (Russian) | ru |
| Deutsch (German) | de |

### Dil Değiştirme

1. Uygulamayı açın
2. Durum çubuğundaki 🌐 Dil menüsüne tıklayın
3. İstediğiniz dili seçin
4. Uygulama otomatik olarak yeniden başlayarak seçili dili uygular

### Dil Tercihinin Kaydedilmesi

Seçilen dil otomatik olarak `settings.json` dosyasında kaydedilir ve uygulama her açılışında son seçilen dili yükler.

## Teknik Özellikler

- **.NET 8 WinForms:** Modern .NET ekosistemi ile geliştirilmiş
- **LocalizationService:** UTF-8 kodlaması ile çok dil desteği
- **JSON Tabanlı Çeviriler:** `Localization/` klasöründeki `.json` dosyaları ile kolay çeviri yönetimi
- **Kullanıcı Ayarları:** `AppSettings` modeli ile tercih kalıcılığı

## Proje Yapısı

```
GreetingMailStudio/
├── Forms/
│   └── MainForm.cs          # Ana arayüz
├── Services/
│   └── LocalizationService.cs  # Dil yönetimi hizmeti
├── Models/
│   └── AppModels.cs         # AppSettings, dil tercihi depolaması
├── Localization/
│   ├── en.json              # İngilizce çeviriler
│   ├── tr.json              # Türkçe çeviriler
│   └── ...                  # Diğer diller
└── Program.cs               # Uygulama giriş noktası
```

## Derleme ve Çalıştırma

```bash
# Projeyi derle
dotnet build

# Uygulamayı çalıştır
dotnet run
```

## Lisans

Bu proje açık kaynak olarak sunulmaktadır.
