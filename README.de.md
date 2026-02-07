# Furkan Tural - Crypt | Text-Verschlüsselungstool

Eine moderne, mehrsprachige Text-Verschlüsselungs-/Entschlüsselungs-Webanwendung, entwickelt mit **ASP.NET Core 8 MVC**, unter Verwendung des AES-256-Verschlüsselungsalgorithmus.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Lizenz](https://img.shields.io/badge/Lizenz-MIT-green)
![Version](https://img.shields.io/badge/Version-1.0.0,2-blue)

🌐 **Sprachen**: [Türkçe](README.md) | [English](README.en.md) | [Français](README.fr.md) | [Русский](README.ru.md)

---

## ✨ Funktionen

### 🔐 Sichere Verschlüsselung
- **AES-256** Verschlüsselungsalgorithmus
- Salt-basierte Sicherheitsschicht
- Datenintegritätsprüfung
- Konfigurierbarer Verschlüsselungsschlüssel und IV

### 🌐 Mehrsprachige Unterstützung
- **5 Sprachen**: Türkisch (Standard), Englisch, Deutsch, Französisch, Russisch
- Cookie-basierte Sprachpersistenz
- Lokalisierte Ressourcendateien (`.resx`) für alle Ansichten

### 🎨 Modernes UI/UX
- Responsives Design
- Glassmorphism Glaskarten-Design
- Flüssige Animationen und Übergänge
- Ein-Klick-Kopierfunktion

### 🔗 REST API
- `/api/Crypt/Encrypt` - POST zur Textverschlüsselung
- `/api/Crypt/Decrypt` - POST zur Entschlüsselung
- JSON-basiertes Anfrage-/Antwortformat

### 📊 Protokollierung
- Datenbankgestützte Protokollierung über **Entity Framework Core**
- Log-Level: Info, Erfolg, Warnung, Fehler
- IP-Adressverfolgung

---

## 🛠️ Technologie-Stack

| Kategorie | Technologie |
|-----------|-------------|
| **Framework** | ASP.NET Core 8 MVC |
| **Datenbank** | SQL Server + Entity Framework Core 8 |
| **Verschlüsselung** | System.Security.Cryptography (AES) |
| **Styling** | Vanilla CSS mit CSS-Variablen |
| **Lokalisierung** | ASP.NET Core Localization mit .resx-Dateien |

---

## 📁 Projektstruktur

```
furkantural-crypt/
├── Controllers/
│   ├── BaseController.cs          # Haupt-Controller (Index, Encrypt, Decrypt, SetLanguage)
│   └── CryptController.cs         # API-Controller (REST-Endpunkte)
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Models/
│   ├── CryptRequest.cs            # API-Anforderungsmodell
│   ├── CryptResponse.cs           # API-Antwortmodell
│   ├── ErrorViewModel.cs          # Fehlerseitenmodell
│   ├── Log.cs                     # Log-Entität
│   └── VersionViewModel.cs        # Versionsinformationsmodell
├── Resources/                     # Lokalisierungsdateien (.resx)
├── Services/
│   ├── IEncryptionService.cs      # Verschlüsselungsdienst-Schnittstelle
│   ├── EncryptionService.cs       # AES-Verschlüsselungsimplementierung
│   ├── ILogService.cs             # Protokollierungsdienst-Schnittstelle
│   └── LogService.cs              # Protokollierungsdienst-Implementierung
├── Views/
│   ├── Base/
│   │   ├── Index.cshtml           # Hauptverschlüsselungsseite
│   │   └── Error.cshtml           # Fehlerbehandlungsseite
│   └── Shared/
│       └── _Layout.cshtml         # Master-Layout
├── Wrappers/
│   └── Result.cs                  # Generischer Ergebnis-Wrapper
├── wwwroot/                       # Statische Dateien
├── Program.cs                     # Anwendungseinstiegspunkt
└── appsettings.json               # Konfiguration
```

---

## 🚀 Erste Schritte

### Voraussetzungen
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server)

### Installation

1. **Repository klonen**
   ```bash
   git clone https://github.com/headclef/furkantural-crypt.git
   cd furkantural-crypt
   ```

2. **Konfigurieren** Sie `appsettings.json` mit Ihren Datenbank- und Verschlüsselungseinstellungen

3. **Migrationen anwenden**
   ```bash
   dotnet ef database update
   ```

4. **Ausführen**
   ```bash
   dotnet run
   ```

---

## 📡 API-Verwendung

### Text verschlüsseln
```bash
POST /api/Crypt/Encrypt
Content-Type: application/json

{ "text": "Zu verschlüsselnder Text" }
```

### Text entschlüsseln
```bash
POST /api/Crypt/Decrypt
Content-Type: application/json

{ "text": "1234:verschlüsselterText:5678" }
```

---

## 🔒 Sicherheitshinweise

⚠️ **Wichtig**: Diese Anwendung ist für Bildungszwecke und leichte Nutzung gedacht. Für sensible Daten:
- Speichern Sie Verschlüsselungsschlüssel sicher
- Laden Sie Schlüssel aus Umgebungsvariablen in der Produktion
- Erzwingen Sie HTTPS-Nutzung

---

## 📝 Lizenz

MIT-Lizenz

---

## 👤 Autor

**Furkan Tural** - [furkantural.com](https://furkantural.com) | [GitHub](https://github.com/headclef) | [LinkedIn](https://linkedin.com/in/furkantural)
