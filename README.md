# Doit — Interactive Learning & Vocabulary Builder (Web API)

**DoitAPI** is a scalable, high-performance **RESTful API** serving as the server-side of the **Doit** distributed full-stack platform. Built with **.NET 8** and designed around **Clean Architecture**, it handles business logic, user authentication, PostgreSQL persistence, FSRS spaced repetition, AI-powered lesson generation, media storage, and gamification.

---

## English

### Key Features

- **Clean Architecture:** Strict separation of concerns across `Domain`, `Application`, `Infrastructure`, and `WebApi` layers.
- **Authentication & Authorization:** JWT Bearer authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`), **Google OAuth** (`Google.Apis.Auth`), and user management (`UsersAuthController`, `UserController`).
- **Lessons, Cards, Collections & Organization:** Full CRUD for lessons, flashcards, collections, tags, topics, and cross-entity search (`LessonsController`, `CollectionController`, `TagsController`, `TopicsController`, `SearchController`).
- **Spaced Repetition (FSRS):** Server-side Free Spaced Repetition Scheduler powered by `FSRS.Core` for tracking card progress and scheduling reviews.
- **AI Lesson Generation & Document Parsing:** Generate lessons from prompts or uploaded files using **OpenAI / Azure AI OpenAI**, with **PDF** (`UglyToad.PdfPig`) and **DOCX** (`DocumentFormat.OpenXml`) text extraction (`AiLessonGeneratorController`).
- **Import, Translation & Speech:**
  - **Quizlet Import** (`QuizletController`, powered by `Microsoft.Playwright`)
  - **Translation** (`TranslatorController`)
  - **Text-to-Speech / Audio** (`SpeechController`)
- **Media & Cloud Storage:** Image and audio upload handling integrated with **Cloudinary** (`CloudinaryDotNet`, `ImageController`).
- **Gamification, Notifications & Analytics:**
  - Domain event-driven **achievements system** with rules (accuracy streak, night owl, polyglot, flame streak, review counts, etc.) and response header filter (`AchievementHeaderFilter`)
  - **Notifications** (`NotificationController`)
  - **User Statistics** (`StatisticsController`)
- **Cross-Cutting Concerns:** Exception handling middleware (`ExceptionHandlingMiddleware`), user timezone middleware (`UserTimezoneMiddleware`), background jobs (`BackgroundJobs`), and **Swagger / OpenAPI** documentation (`Swashbuckle.AspNetCore`).

### Tech Stack

| Category | Technologies |
| --- | --- |
| **Core** | .NET 8, ASP.NET Core Web API, C# |
| **Architecture** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `WebApi`) |
| **Database & ORM** | PostgreSQL, Entity Framework Core 8 (`Npgsql.EntityFrameworkCore.PostgreSQL`) |
| **Auth & Security** | JWT Bearer, Google OAuth (`Google.Apis.Auth`) |
| **AI & Document Parsing** | `OpenAI`, `Azure.AI.OpenAI`, `UglyToad.PdfPig` (PDF), `DocumentFormat.OpenXml` (DOCX) |
| **Spaced Repetition** | `FSRS.Core` |
| **Scraping & Media** | `Microsoft.Playwright`, `CloudinaryDotNet` |
| **API Docs** | Swagger / OpenAPI (`Swashbuckle.AspNetCore`) |

### Project Structure

```text
DoitAPI/
├── Domain/             # Core entities, enums, value objects, domain events, exceptions, constants, achievements
├── Application/        # Business logic, services, DTOs, interfaces, achievement rules, notifications, utils
├── Infrastructure/     # EF Core persistence (PostgreSQL), migrations, security, external integrations (OpenAI, Cloudinary, Playwright, Google)
└── WebApi/             # ASP.NET Core entry point, controllers, middlewares, filters, background jobs, auth extensions
    ├── BackgroundJobs/ # Hosted background processing jobs
    ├── Controllers/    # REST endpoints (Auth, Users, Lessons, Collections, Search, AI, Quizlet, Speech, Translator, Image, Achievements, Notifications, Statistics, Tags, Topics)
    ├── DTOs/           # API-level request DTOs (file/media uploads)
    ├── Extensions/     # Authentication and DI extensions
    ├── Filters/        # AchievementHeaderFilter & Swagger operation filters
    └── Middlewares/    # ExceptionHandlingMiddleware & UserTimezoneMiddleware
```

---

## Українська

**DoitAPI** — це масштабований та високопродуктивний **RESTful API**, який є серверною частиною розподіленої Full-stack системи **Doit**. Проєкт реалізовано на **.NET 8** із дотриманням принципів **Clean Architecture** та забезпечує бізнес-логіку, автентифікацію користувачів, роботу з PostgreSQL, інтервальне повторення FSRS, генерацію уроків за допомогою ШІ, роботу з медіафайлами й систему гейміфікації.

### Ключовий функціонал

- **Чиста архітектура (Clean Architecture):** Чітке розділення відповідальності між шарами `Domain`, `Application`, `Infrastructure` та `WebApi`.
- **Автентифікація та авторизація:** JWT Bearer автентифікація (`Microsoft.AspNetCore.Authentication.JwtBearer`), **Google OAuth** (`Google.Apis.Auth`) та керування профілем користувача (`UsersAuthController`, `UserController`).
- **Уроки, картки, колекції та організація:** Повний CRUD для уроків, карток, колекцій, тегів, тем та швидкий пошук (`LessonsController`, `CollectionController`, `TagsController`, `TopicsController`, `SearchController`).
- **Інтервальне повторення (FSRS):** Серверна реалізація алгоритму Free Spaced Repetition Scheduler на базі `FSRS.Core` для відстеження прогресу та планування повторень.
- **ШІ-генерація уроків і парсинг документів:** Генерація уроків із тексту або завантажених файлів через **OpenAI / Azure AI OpenAI** з витягненням тексту з **PDF** (`UglyToad.PdfPig`) та **DOCX** (`DocumentFormat.OpenXml`) (`AiLessonGeneratorController`).
- **Імпорт, переклад і озвучення:**
  - **Імпорт із Quizlet** (`QuizletController`, на базі `Microsoft.Playwright`)
  - **Перекладач** (`TranslatorController`)
  - **Озвучення тексту / аудіо** (`SpeechController`)
- **Медіа та хмарне сховище:** Завантаження зображень та аудіо з інтеграцією **Cloudinary** (`CloudinaryDotNet`, `ImageController`).
- **Гейміфікація, сповіщення та аналітика:**
  - Подієва **система досягнень** із набором правил (серія точності, нічна сова, поліглот, серія днів, кількість повторень тощо) та фільтром заголовків відповідей (`AchievementHeaderFilter`)
  - **Сповіщення** (`NotificationController`)
  - **Статистика користувача** (`StatisticsController`)
- **Інфраструктурні можливості:** Глобальна обробка помилок (`ExceptionHandlingMiddleware`), визначення часового поясу користувача (`UserTimezoneMiddleware`), фонові задачі (`BackgroundJobs`) та документація **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`).

### Технологічний стек

| Категорія | Технології |
| --- | --- |
| **База** | .NET 8, ASP.NET Core Web API, C# |
| **Архітектура** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `WebApi`) |
| **База даних і ORM** | PostgreSQL, Entity Framework Core 8 (`Npgsql.EntityFrameworkCore.PostgreSQL`) |
| **Автентифікація** | JWT Bearer, Google OAuth (`Google.Apis.Auth`) |
| **ШІ та парсинг файлів** | `OpenAI`, `Azure.AI.OpenAI`, `UglyToad.PdfPig` (PDF), `DocumentFormat.OpenXml` (DOCX) |
| **Інтервальне повторення** | `FSRS.Core` |
| **Скрапінг та медіа** | `Microsoft.Playwright`, `CloudinaryDotNet` |
| **Документація API** | Swagger / OpenAPI (`Swashbuckle.AspNetCore`) |

### Структура проєкту

```text
DoitAPI/
├── Domain/             # Сутності, enum, value objects, доменні події, винятки, константи, досягнення
├── Application/        # Бізнес-логіка, сервіси, DTO, інтерфейси, правила досягнень, сповіщення, утиліти
├── Infrastructure/     # EF Core (PostgreSQL), міграції, безпека, зовнішні інтеграції (OpenAI, Cloudinary, Playwright, Google)
└── WebApi/             # Точка входу ASP.NET Core, контролери, middleware, фільтри, фонові задачі, розширення автентифікації
    ├── BackgroundJobs/ # Фонові задачі обробки
    ├── Controllers/    # REST-ендпоінти (Auth, Users, Lessons, Collections, Search, AI, Quizlet, Speech, Translator, Image, Achievements, Notifications, Statistics, Tags, Topics)
    ├── DTOs/           # DTO рівня API (завантаження файлів/медіа)
    ├── Extensions/     # Розширення автентифікації та DI
    ├── Filters/        # AchievementHeaderFilter та Swagger-фільтри
    └── Middlewares/    # ExceptionHandlingMiddleware та UserTimezoneMiddleware
```
