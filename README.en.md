# Furkan Tural - Crypt | Text Encryption Tool

A modern, multi-language text encryption/decryption web application built with **ASP.NET Core 8 MVC**, using AES-256 encryption algorithm.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green)
![Version](https://img.shields.io/badge/Version-1.0.0,2-blue)

🌐 **Languages**: [Türkçe](README.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Русский](README.ru.md)

---

## ✨ Features

### 🔐 Secure Encryption
- **AES-256** encryption algorithm
- Salt-based security layer
- Data integrity verification
- Configurable encryption key and IV

### 🌐 Multi-Language Support
- **5 languages**: Turkish (default), English, German, French, Russian
- Cookie-based language persistence
- Localized resource files (`.resx`) for all views

### 🎨 Modern UI/UX
- Responsive design
- Glassmorphism glass card design
- Smooth animations and transitions
- One-click copy functionality

### 🔗 REST API
- `/api/Crypt/Encrypt` - POST for text encryption
- `/api/Crypt/Decrypt` - POST for decryption
- JSON-based request/response format

### 📊 Logging
- Database-backed logging via **Entity Framework Core**
- Log levels: Info, Success, Warning, Error
- IP address tracking

---

## 🛠️ Tech Stack

| Category | Technology |
|----------|------------|
| **Framework** | ASP.NET Core 8 MVC |
| **Database** | SQL Server + Entity Framework Core 8 |
| **Encryption** | System.Security.Cryptography (AES) |
| **Styling** | Vanilla CSS with CSS Variables |
| **Localization** | ASP.NET Core Localization with .resx files |

---

## 📁 Project Structure

```
furkantural-crypt/
├── Controllers/
│   ├── BaseController.cs          # Main controller (Index, Encrypt, Decrypt, SetLanguage)
│   └── CryptController.cs         # API controller (REST endpoints)
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Models/
│   ├── CryptRequest.cs            # API request model
│   ├── CryptResponse.cs           # API response model
│   ├── ErrorViewModel.cs          # Error page model
│   ├── Log.cs                     # Log entity
│   └── VersionViewModel.cs        # Version info model
├── Resources/                     # Localization files (.resx)
├── Services/
│   ├── IEncryptionService.cs      # Encryption service interface
│   ├── EncryptionService.cs       # AES encryption implementation
│   ├── ILogService.cs             # Log service interface
│   └── LogService.cs              # Log service implementation
├── Views/
│   ├── Base/
│   │   ├── Index.cshtml           # Main encryption page
│   │   └── Error.cshtml           # Error handling page
│   └── Shared/
│       └── _Layout.cshtml         # Master layout
├── Wrappers/
│   └── Result.cs                  # Generic result wrapper
├── wwwroot/                       # Static files
├── Program.cs                     # Application entry point
└── appsettings.json               # Configuration
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/headclef/furkantural-crypt.git
   cd furkantural-crypt
   ```

2. **Configure** `appsettings.json` with your database and encryption settings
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

3. **Apply migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run**
   ```bash
   dotnet run
   ```

---

## 📡 API Usage

### Encrypt Text
```bash
POST /api/Crypt/Encrypt
Content-Type: application/json

{ "text": "Text to encrypt" }
```

### Decrypt Text
```bash
POST /api/Crypt/Decrypt
Content-Type: application/json

{ "text": "1234:encryptedText:5678" }
```

### Response Format
```json
{
  "success": true,
  "data": "result",
  "message": "Operation successful."
}
```

---

## 🔒 Security Notes

⚠️ **Important**: This application is intended for educational and light use. For sensitive data:
- Store encryption keys securely
- Load keys from environment variables in production
- Enforce HTTPS usage

---

## 📝 License

MIT License

---

## 👤 Author

**Furkan Tural** - [furkantural.com](https://furkantural.com) | [GitHub](https://github.com/headclef) | [LinkedIn](https://linkedin.com/in/furkantural)
