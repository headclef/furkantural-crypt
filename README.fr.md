# Furkan Tural - Crypt | Outil de Chiffrement de Texte

Une application web moderne et multilingue de chiffrement/déchiffrement de texte construite avec **ASP.NET Core 8 MVC**, utilisant l'algorithme de chiffrement AES-256.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Licence](https://img.shields.io/badge/Licence-MIT-green)
![Version](https://img.shields.io/badge/Version-1.0.0,2-blue)

🌐 **Langues**: [Türkçe](README.md) | [English](README.en.md) | [Deutsch](README.de.md) | [Русский](README.ru.md)

---

## ✨ Fonctionnalités

### 🔐 Chiffrement Sécurisé
- Algorithme de chiffrement **AES-256**
- Couche de sécurité basée sur le sel (salt)
- Vérification de l'intégrité des données
- Clé de chiffrement et IV configurables

### 🌐 Support Multilingue
- **5 langues**: Turc (par défaut), Anglais, Allemand, Français, Russe
- Persistance de la langue basée sur les cookies
- Fichiers de ressources localisés (`.resx`) pour toutes les vues

### 🎨 UI/UX Moderne
- Design responsive
- Design de carte en verre glassmorphism
- Animations et transitions fluides
- Fonctionnalité de copie en un clic

### 🔗 API REST
- `/api/Crypt/Encrypt` - POST pour le chiffrement de texte
- `/api/Crypt/Decrypt` - POST pour le déchiffrement
- Format de requête/réponse basé sur JSON

### 📊 Journalisation
- Journalisation en base de données via **Entity Framework Core**
- Niveaux de log: Info, Succès, Avertissement, Erreur
- Suivi d'adresse IP

---

## 🛠️ Stack Technologique

| Catégorie | Technologie |
|-----------|-------------|
| **Framework** | ASP.NET Core 8 MVC |
| **Base de données** | SQL Server + Entity Framework Core 8 |
| **Chiffrement** | System.Security.Cryptography (AES) |
| **Style** | CSS Vanilla avec Variables CSS |
| **Localisation** | ASP.NET Core Localization avec fichiers .resx |

---

## 📁 Structure du Projet

```
furkantural-crypt/
├── Controllers/
│   ├── BaseController.cs          # Contrôleur principal (Index, Encrypt, Decrypt, SetLanguage)
│   └── CryptController.cs         # Contrôleur API (endpoints REST)
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Models/
│   ├── CryptRequest.cs            # Modèle de requête API
│   ├── CryptResponse.cs           # Modèle de réponse API
│   ├── ErrorViewModel.cs          # Modèle de page d'erreur
│   ├── Log.cs                     # Entité de log
│   └── VersionViewModel.cs        # Modèle d'info de version
├── Resources/                     # Fichiers de localisation (.resx)
├── Services/
│   ├── IEncryptionService.cs      # Interface du service de chiffrement
│   ├── EncryptionService.cs       # Implémentation du chiffrement AES
│   ├── ILogService.cs             # Interface du service de log
│   └── LogService.cs              # Implémentation du service de log
├── Views/
│   ├── Base/
│   │   ├── Index.cshtml           # Page principale de chiffrement
│   │   └── Error.cshtml           # Page de gestion des erreurs
│   └── Shared/
│       └── _Layout.cshtml         # Layout principal
├── Wrappers/
│   └── Result.cs                  # Wrapper de résultat générique
├── wwwroot/                       # Fichiers statiques
├── Program.cs                     # Point d'entrée de l'application
└── appsettings.json               # Configuration
```

---

## 🚀 Démarrage

### Prérequis
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server)

### Installation

1. **Cloner le dépôt**
   ```bash
   git clone https://github.com/headclef/furkantural-crypt.git
   cd furkantural-crypt
   ```

2. **Configurer** `appsettings.json` avec vos paramètres de base de données et de chiffrement

3. **Appliquer les migrations**
   ```bash
   dotnet ef database update
   ```

4. **Exécuter**
   ```bash
   dotnet run
   ```

---

## 📡 Utilisation de l'API

### Chiffrer du texte
```bash
POST /api/Crypt/Encrypt
Content-Type: application/json

{ "text": "Texte à chiffrer" }
```

### Déchiffrer du texte
```bash
POST /api/Crypt/Decrypt
Content-Type: application/json

{ "text": "1234:texteChiffré:5678" }
```

---

## 🔒 Notes de Sécurité

⚠️ **Important**: Cette application est destinée à un usage éducatif et léger. Pour les données sensibles:
- Stockez les clés de chiffrement de manière sécurisée
- Chargez les clés depuis les variables d'environnement en production
- Imposez l'utilisation de HTTPS

---

## 📝 Licence

Licence MIT

---

## 👤 Auteur

**Furkan Tural** - [furkantural.com](https://furkantural.com) | [GitHub](https://github.com/headclef) | [LinkedIn](https://linkedin.com/in/furkantural)
