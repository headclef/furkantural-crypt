# Furkan Tural - Crypt | Инструмент Шифрования Текста

Современное многоязычное веб-приложение для шифрования/дешифрования текста, созданное на **ASP.NET Core 8 MVC**, с использованием алгоритма шифрования AES-256.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Лицензия](https://img.shields.io/badge/%D0%9B%D0%B8%D1%86%D0%B5%D0%BD%D0%B7%D0%B8%D1%8F-MIT-green)
![Версия](https://img.shields.io/badge/%D0%92%D0%B5%D1%80%D1%81%D0%B8%D1%8F-1.0.0,2-blue)

🌐 **Языки**: [Türkçe](README.md) | [English](README.en.md) | [Deutsch](README.de.md) | [Français](README.fr.md)

---

## ✨ Возможности

### 🔐 Безопасное Шифрование
- Алгоритм шифрования **AES-256**
- Уровень безопасности на основе соли (salt)
- Проверка целостности данных
- Настраиваемый ключ шифрования и IV

### 🌐 Многоязычная Поддержка
- **5 языков**: Турецкий (по умолчанию), Английский, Немецкий, Французский, Русский
- Сохранение языка на основе cookies
- Локализованные файлы ресурсов (`.resx`) для всех представлений

### 🎨 Современный UI/UX
- Адаптивный дизайн
- Дизайн стеклянной карточки glassmorphism
- Плавные анимации и переходы
- Копирование одним кликом

### 🔗 REST API
- `/api/Crypt/Encrypt` - POST для шифрования текста
- `/api/Crypt/Decrypt` - POST для дешифрования
- Формат запроса/ответа на основе JSON

### 📊 Логирование
- Логирование в базу данных через **Entity Framework Core**
- Уровни логов: Инфо, Успех, Предупреждение, Ошибка
- Отслеживание IP-адресов

---

## 🛠️ Технологический Стек

| Категория | Технология |
|-----------|------------|
| **Фреймворк** | ASP.NET Core 8 MVC |
| **База данных** | SQL Server + Entity Framework Core 8 |
| **Шифрование** | System.Security.Cryptography (AES) |
| **Стилизация** | Vanilla CSS с CSS-переменными |
| **Локализация** | ASP.NET Core Localization с .resx файлами |

---

## 📁 Структура Проекта

```
furkantural-crypt/
├── Controllers/
│   ├── BaseController.cs          # Основной контроллер (Index, Encrypt, Decrypt, SetLanguage)
│   └── CryptController.cs         # API контроллер (REST эндпоинты)
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Models/
│   ├── CryptRequest.cs            # Модель запроса API
│   ├── CryptResponse.cs           # Модель ответа API
│   ├── ErrorViewModel.cs          # Модель страницы ошибки
│   ├── Log.cs                     # Сущность лога
│   └── VersionViewModel.cs        # Модель информации о версии
├── Resources/                     # Файлы локализации (.resx)
├── Services/
│   ├── IEncryptionService.cs      # Интерфейс сервиса шифрования
│   ├── EncryptionService.cs       # Реализация AES шифрования
│   ├── ILogService.cs             # Интерфейс сервиса логирования
│   └── LogService.cs              # Реализация сервиса логирования
├── Views/
│   ├── Base/
│   │   ├── Index.cshtml           # Главная страница шифрования
│   │   └── Error.cshtml           # Страница обработки ошибок
│   └── Shared/
│       └── _Layout.cshtml         # Основной layout
├── Wrappers/
│   └── Result.cs                  # Обобщённый wrapper результата
├── wwwroot/                       # Статические файлы
├── Program.cs                     # Точка входа приложения
└── appsettings.json               # Конфигурация
```

---

## 🚀 Начало Работы

### Требования
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server)

### Установка

1. **Клонировать репозиторий**
   ```bash
   git clone https://github.com/headclef/furkantural-crypt.git
   cd furkantural-crypt
   ```

2. **Настроить** `appsettings.json` с вашими настройками базы данных и шифрования

3. **Применить миграции**
   ```bash
   dotnet ef database update
   ```

4. **Запустить**
   ```bash
   dotnet run
   ```

---

## 📡 Использование API

### Зашифровать текст
```bash
POST /api/Crypt/Encrypt
Content-Type: application/json

{ "text": "Текст для шифрования" }
```

### Расшифровать текст
```bash
POST /api/Crypt/Decrypt
Content-Type: application/json

{ "text": "1234:зашифрованныйТекст:5678" }
```

---

## 🔒 Примечания по Безопасности

⚠️ **Важно**: Это приложение предназначено для образовательных целей и лёгкого использования. Для конфиденциальных данных:
- Храните ключи шифрования безопасно
- Загружайте ключи из переменных окружения в production
- Обеспечьте использование HTTPS

---

## 📝 Лицензия

MIT Лицензия

---

## 👤 Автор

**Furkan Tural** - [furkantural.com](https://furkantural.com) | [GitHub](https://github.com/headclef) | [LinkedIn](https://linkedin.com/in/furkantural)
