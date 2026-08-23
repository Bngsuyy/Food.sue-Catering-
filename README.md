# Food.sue

Food.sue is a full-stack catering marketplace built with ASP.NET Core MVC. It
connects customers with nearby caterers and supports the complete classroom-demo
flow: discovery, menu customization, cart, simulated checkout, order management,
ratings, notifications, and live communication.

> Developed as the term project for CENG 382 during the 2025–2026 academic year.
> The weekly lab exercises are preserved in dedicated branches.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/Entity_Framework_Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927?logo=microsoftsqlserver)

## Highlights

- Role-based customer, caterer, and administrator experiences
- Registration, cookie authentication, email OTP verification, and account lockout
- Searchable menus with dietary tags, nutrition data, favorites, and distance filters
- Dynamic menu customization, guest counts, cart management, and coupons
- Transactional order creation and a clearly labeled simulated card-payment flow
- Caterer order management, customer ratings, notifications, and PDF documents
- Local coordinate-based distance calculation for nearby-caterer discovery
- SignalR/WebRTC call rooms plus an in-app rule-based food and order assistant
- Administrative dashboards for users, menus, orders, and system logs

## Architecture

```text
.
|-- FoodSue.sln
|-- src/
|   `-- Catering.Web/
|       |-- Controllers/    # MVC and API endpoints
|       |-- Data/           # EF Core context and optional seed data
|       |-- Hubs/           # SignalR signaling
|       |-- Models/         # Domain and persistence models
|       |-- Services/       # Email, maps, documents, chat, and logging
|       |-- ViewModels/
|       |-- Views/
|       `-- wwwroot/
`-- docs/                   # Brand and data-model notes
```

## Tech stack

| Area | Technologies |
| --- | --- |
| Backend | C# 14, .NET 10, ASP.NET Core MVC |
| Data | Entity Framework Core 10, SQL Server / LocalDB |
| Frontend | Razor Views, Bootstrap 5, JavaScript, CSS |
| Realtime | SignalR and WebRTC |
| Documents | QuestPDF |
| Integrations | Optional SMTP email |

## Run locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server or SQL Server LocalDB
- Optional: SMTP credentials for email flows

### Setup

```bash
git clone https://github.com/Bngsuyy/Food.sue-Catering-.git
cd Food.sue-Catering-
dotnet restore FoodSue.sln
dotnet tool install --global dotnet-ef --version 10.0.6
dotnet ef database update --project src/Catering.Web
dotnet run --project src/Catering.Web
```

The default connection string targets `(localdb)\\MSSQLLocalDB`. Override
`ConnectionStrings:DefaultConnection` with user secrets or environment variables
when using another SQL Server instance.

### Optional local secrets

Never commit credentials. Configure only the features you want to test:

```bash
dotnet user-secrets set "EmailSettings:SenderEmail" "you@example.com" --project src/Catering.Web
dotnet user-secrets set "EmailSettings:SenderPassword" "your-app-password" --project src/Catering.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com" --project src/Catering.Web
dotnet user-secrets set "SeedAdmin:Password" "choose-a-strong-password" --project src/Catering.Web
```

Email settings are needed for OTP and order-email flows. Admin seeding is disabled
until both `SeedAdmin` values are supplied. Location distances use a local Haversine
calculation and never call a maps provider.

## Course labs

Each branch keeps the code at the end of that lab while `main` presents the final
term project.

| Lab | Focus | Branch |
| --- | --- | --- |
| 01 | Semantic HTML, CSS layout, and dashboard styling | [`lab/week-01`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-01) |
| 02 | JavaScript interactions, animations, and image rotation | [`lab/week-02`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-02) |
| 03 | ASP.NET Core MVC, Razor views, Bootstrap, and server-side calculations | [`lab/week-03`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-03) |
| 04 | MVC forms, authentication UI, persistence, and a dynamic gallery | [`lab/week-04`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-04) |
| 05 | SQL Server and Entity Framework Core table operations | [`lab/week-05`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-05) |
| 06 | CRUD workflows, status management, and UI refinements | [`lab/week-06`](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-06) |

## Notes

- Checkout is a payment simulation for academic demonstration; it does not contact
  a payment provider and must not be used with real card details.
- The assistant is deterministic and database-backed; it does not call a hosted AI model.
- Location features make no Google Maps or other paid map API requests.
- Runtime-generated documents and uploaded images are intentionally excluded from Git.

## Author

Built by [Bengisu Yılmaz](https://github.com/Bngsuyy) as an academic portfolio project.
