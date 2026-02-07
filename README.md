# Furkan Tural - Crypt | Metin Şifreleme Aracı

**ASP.NET Core 8 MVC** ile geliştirilmiş, AES-256 şifreleme algoritması kullanan, modern ve çok dilli metin şifreleme/şifre çözme web uygulaması.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Lisans](https://img.shields.io/badge/Lisans-MIT-green)
![Sürüm](https://img.shields.io/badge/S%C3%BCr%C3%BCm-1.0.0,2-blue)

🌐 **Dil Seçenekleri**: [English](README.en.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Русский](README.ru.md)

---

## ✨ Özellikler

### 🔐 Güvenli Şifreleme
- **AES-256** şifreleme algoritması
- Salt (tuz) tabanlı güvenlik katmanı
- Veri bütünlüğü doğrulaması
- Yapılandırılabilir şifreleme anahtarı ve IV

### 🌐 Çoklu Dil Desteği
- **5 dil**: Türkçe (varsayılan), İngilizce, Almanca, Fransızca, Rusça
- Çerez tabanlı dil tercihi saklama
- Tüm görünümler için yerelleştirilmiş kaynak dosyaları (`.resx`)

### 🎨 Modern Arayüz
- Duyarlı (responsive) tasarım
- Glassmorphism efektli cam kart tasarımı
- Akıcı animasyonlar ve geçişler
- Tek tıkla kopyalama özelliği

### 🔗 REST API
- `/api/Crypt/Encrypt` - POST ile metin şifreleme
- `/api/Crypt/Decrypt` - POST ile şifre çözme
- JSON tabanlı istek/yanıt formatı

### 📊 Loglama
- **Entity Framework Core** ile veritabanı destekli loglama
- Log seviyeleri: Bilgi, Başarı, Uyarı, Hata
- IP adresi takibi

---

## 🛠️ Teknoloji Yığını

| Kategori | Teknoloji |
|----------|-----------|
| **Framework** | ASP.NET Core 8 MVC |
| **Veritabanı** | SQL Server + Entity Framework Core 8 |
| **Şifreleme** | System.Security.Cryptography (AES) |
| **Stil** | Vanilla CSS ve CSS Değişkenleri |
| **Yerelleştirme** | ASP.NET Core Localization ve .resx dosyaları |

---

## 📁 Proje Yapısı

```
furkantural-crypt/
├── Controllers/
│   ├── BaseController.cs          # Ana controller (Index, Encrypt, Decrypt, SetLanguage)
│   └── CryptController.cs         # API controller (REST endpoints)
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Models/
│   ├── CryptRequest.cs            # API istek modeli
│   ├── CryptResponse.cs           # API yanıt modeli
│   ├── ErrorViewModel.cs          # Hata sayfası modeli
│   ├── Log.cs                     # Log entity'si
│   └── VersionViewModel.cs        # Sürüm bilgi modeli
├── Resources/                     # Yerelleştirme dosyaları (.resx)
│   ├── SharedResource.*.resx      # Paylaşılan çeviriler
│   ├── Views.Base.Index.*.resx    # Index sayfası çevirileri
│   └── Views.Base.Error.*.resx    # Hata sayfası çevirileri
├── Services/
│   ├── IEncryptionService.cs      # Şifreleme servis arayüzü
│   ├── EncryptionService.cs       # AES şifreleme uygulaması
│   ├── ILogService.cs             # Log servis arayüzü
│   └── LogService.cs              # Log servis uygulaması
├── Views/
│   ├── Base/
│   │   ├── Index.cshtml           # Ana şifreleme sayfası
│   │   └── Error.cshtml           # Hata yönetim sayfası
│   └── Shared/
│       └── _Layout.cshtml         # Ana layout
├── Wrappers/
│   └── Result.cs                  # Genel sonuç wrapper'ı
├── wwwroot/
│   ├── css/                       # Stil dosyaları
│   ├── js/                        # JavaScript dosyaları
│   ├── robots.txt
│   └── sitemap.xml
├── Program.cs                     # Uygulama giriş noktası
└── appsettings.json               # Yapılandırma
```

---

## 🚀 Başlarken

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB veya tam sürüm)

### Kurulum

1. **Depoyu klonlayın**
   ```bash
   git clone https://github.com/headclef/furkantural-crypt.git
   cd furkantural-crypt
   ```

2. **Uygulamayı yapılandırın**
   
   `appsettings.json` dosyasını kendi ayarlarınızla güncelleyin:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=furkantural_dev;..."
     },
     "EncryptionConfiguration": {
       "Key": "your-32-character-encryption-key",
       "IV": "your-16-char-iv"
     }
   }
   ```

3. **Veritabanı migration'larını uygulayın**
   ```bash
   dotnet ef database update
   ```

4. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

5. **Tarayıcıda açın**
   ```
   https://localhost:5001
   ```

---

## ⚙️ Yapılandırma

### Şifreleme Ayarları
`appsettings.json` dosyasında şifreleme parametrelerini yapılandırın:

| Anahtar | Açıklama |
|---------|----------|
| `Key` | 32 karakterlik AES şifreleme anahtarı |
| `IV` | 16 karakterlik başlatma vektörü (IV) |

### Yerelleştirme
Desteklenen kültürler: `tr`, `en`, `de`, `fr`, `ru`

Yeni çeviri eklemek için:
1. `Resources/Views.Base.Index.{kultur}.resx` dosyası oluşturun
2. Kültür kodunu `Program.cs`'deki `supportedCultures` dizisine ekleyin

---

## 📡 API Kullanımı

### Metin Şifreleme
```bash
POST /api/Crypt/Encrypt
Content-Type: application/json

{
  "text": "Şifrelenecek metin"
}
```

### Şifre Çözme
```bash
POST /api/Crypt/Decrypt
Content-Type: application/json

{
  "text": "1234:şifreliMetin:5678"
}
```

### Yanıt Formatı
```json
{
  "success": true,
  "data": "sonuç",
  "message": "İşlem başarılı."
}
```

---

## 🔒 Güvenlik Notları

⚠️ **Önemli**: Bu uygulama eğitim ve hafif kullanım amaçlıdır. Hassas veriler için kullanmadan önce:
- Şifreleme anahtarlarını güvenli bir şekilde saklayın
- Production ortamında anahtarları ortam değişkenlerinden yükleyin
- HTTPS kullanımını zorunlu tutun

---

## 📝 Lisans

Bu proje MIT Lisansı altında lisanslanmıştır.

---

## 👤 Geliştirici

**Furkan Tural**

- Web Sitesi: [furkantural.com](https://furkantural.com)
- LinkedIn: [furkantural](https://linkedin.com/in/furkantural)
- GitHub: [headclef](https://github.com/headclef)
- Instagram: [headclef](https://instagram.com/headclef)
