# FitHub

A full-stack fitness platform built with **.NET 8** (Clean Architecture, CQRS/MediatR, EF Core, SignalR, ML.NET) and **Angular 21** (Angular Material, RxJS, i18n).

FitHub brings together workout and fitness plan management, an e-commerce store with Stripe payments, real-time messaging, an AI fitness assistant, ML-powered plan recommendations, a community blog, and an administrative dashboard in a single cohesive application.

---

## Features

### Training & Fitness
- **Fitness Plans & Enrollments** — Browse fitness plans with variants, types, sessions, ratings, reviews, and user enrollments.
- **Workouts & Exercises** — Manage workouts, exercise libraries, progress photos (with image processing via ImageSharp), and user badges.
- **Fitness Centers** — Directory and management of partner gyms and fitness centers.
- **ML.NET Recommendations** — Built-in recommendation engine (`FitnessRecommender.zip`) for personalized fitness plan recommendations, with admin-triggered model training (`POST /api/MLTraining/train`).
- **AI Fitness Chat** — Conversational assistant powered by Groq (`llama-3.1-8b-instant`).

### Store & E-Commerce
- **Product Catalog & Categories** — Filterable supplement/gear catalog with categories and favorites/wishlists.
- **Shopping Cart & Orders** — Full cart, checkout, and order lifecycle management.
- **Stripe Payments** — Integrated Stripe checkout (`ngx-stripe` / `Stripe.NET`) and webhook handling.

### Community & Real-Time Communication
- **Real-Time Chat & Notifications** — Instant messaging via **SignalR** (`/hubs/chat`) plus configurable user notification preferences.
- **Blog Platform** — Articles with categories, comments, and reactions.

### Identity, Security & Localization
- **Authentication & Authorization** — JWT access tokens with refresh token rotation, role-based access control, account invites, and password reset flows.
- **Social Login & Anti-Bot** — Google & Facebook OAuth2 login and Google reCAPTCHA v2 support.
- **Bilingual UI (i18n)** — English (`en`) and Bosnian (`bs`) translations via `@ngx-translate`.

### Admin & Operations
- **Admin Dashboard & Reporting** — Analytics charts (`Chart.js`), PDF/CSV exports (`jsPDF`), and audit logging.
- **Dynamic Forms & Workflows** — Runtime-configurable dynamic forms (`dynamic-forms.json`) and admin workflow management.
- **Background Processes** — Hosted `SystemProcessScheduler` for scheduled reports, outbound emails (SMTP), and database backups.

---

## Tech Stack

| Layer | Technologies |
| --- | --- |
| **Backend** | .NET 8, ASP.NET Core Web API, Clean Architecture, MediatR (CQRS), FluentValidation, Entity Framework Core 8, SQL Server, SignalR, ML.NET, Serilog, Swagger/OpenAPI, Stripe.NET, SixLabors.ImageSharp |
| **Frontend** | Angular 21, TypeScript 5.9, Angular Material, RxJS, `@microsoft/signalr`, `@ngx-translate`, `ngx-stripe`, `Chart.js` / `ng2-charts`, `jsPDF`, `qrcode`, `ng-recaptcha-2` |
| **Testing** | xUnit (`FitHub.Tests`), Angular / Karma unit tests |

---

## Project Structure

```text
FitHub/
├── FitHub.Backend/
│   ├── FitHub.Backend.sln
│   ├── FitHub.API/             # ASP.NET Core Web API, Controllers, SignalR Hubs, Swagger, Middleware
│   ├── FitHub.Application/     # CQRS/MediatR commands & queries, DTOs, FluentValidation, ML & AI modules
│   ├── FitHub.Domain/          # Domain entities (Identity, Training, Catalog, Store, Blog, Communication, Admin, Audit)
│   ├── FitHub.Infrastructure/  # EF Core DbContext, SQL Server migrations, seeding, external services
│   ├── FitHub.Shared/          # Shared constants, helpers, and cross-cutting types
│   └── FitHub.Tests/           # xUnit backend test suite
├── FitHub.Frontend/
│   └── rs1-frontend-2025-26/   # Angular 21 SPA (public, auth, client, admin, shared modules + i18n)
├── db-backups/                 # Database backup files and utilities
└── dokumenti/                  # Project documentation, ERD (`FitHubBaza.jpg`), and Use Case diagram (`UseCase.jpg`)
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (LTS) & npm
- SQL Server / SQL Server Express / LocalDB
- Git

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/tarikkreso/FitHub.git
cd FitHub
```

### 2. Configure Backend Secrets & Database

Backend configuration lives in:
- `FitHub.Backend/FitHub.API/appsettings.json`
- `FitHub.Backend/FitHub.API/appsettings.Development.json`

Check `ConnectionStrings:Main` for your local SQL Server / LocalDB instance. Store sensitive values (JWT key, Stripe keys, Groq API key, SMTP credentials, OAuth client IDs, reCAPTCHA secret) via **.NET User Secrets** or environment variables rather than committing them:

```bash
cd FitHub.Backend/FitHub.API
dotnet user-secrets set "Jwt:Key" "<your-32+-char-secret>"
dotnet user-secrets set "Stripe:SecretKey" "<your-stripe-test-secret-key>"
dotnet user-secrets set "Stripe:PublishableKey" "<your-stripe-publishable-key>"
dotnet user-secrets set "Stripe:WebhookSecret" "<your-stripe-webhook-secret>"
dotnet user-secrets set "GroqConfig:ApiKey" "<your-groq-api-key>"
```

Database migrations and initial seed data run automatically on API startup (`InitializeDatabaseAsync`).

### 3. Run the Backend API

```bash
cd FitHub.Backend
dotnet restore FitHub.Backend.sln
dotnet build FitHub.Backend.sln
dotnet run --project FitHub.API/FitHub.API.csproj
```

- **API:** `http://localhost:5177` (HTTP) / `https://localhost:7260` (HTTPS)
- **Swagger UI:** `http://localhost:5177/swagger` or `https://localhost:7260/swagger`
- **SignalR Chat Hub:** `/hubs/chat`

### 4. Run the Frontend App

In a separate terminal:

```bash
cd FitHub.Frontend/rs1-frontend-2025-26
npm install
npm start
```

- **Frontend:** `http://localhost:4200`
- Environment files are located under `FitHub.Frontend/rs1-frontend-2025-26/src/environments/`.

---

## Testing & Building

### Backend

```bash
cd FitHub.Backend
dotnet build FitHub.Backend.sln
dotnet test FitHub.Tests/FitHub.Tests.csproj
```

### Frontend

```bash
cd FitHub.Frontend/rs1-frontend-2025-26
npm run build
npm test
```

---

## Architecture & Development Notes

- **Clean Architecture + CQRS**: API controllers stay thin and delegate business logic to `FitHub.Application` via MediatR handlers and DTOs (never exposing domain entities directly).
- **Modular Angular Frontend**: Feature modules (`public`, `auth`, `client`, `admin`, `shared`) use lazy-loaded routing and bilingual translations in `public/i18n/en.json` and `public/i18n/bs.json`.
- **Diagrams**: Database schema (`dokumenti/FitHubBaza.jpg`) and use-case diagram (`dokumenti/UseCase.jpg`) are included in the repository.
