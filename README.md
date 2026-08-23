# CENG 382 — Lab 04

This lab expands the Razor Pages application with ASP.NET Core Identity,
SQL Server persistence, user profiles, and a database-backed image gallery.

## What I practiced

- Configuring ASP.NET Core Identity with Entity Framework Core
- Building registration, login, logout, and protected page flows
- Applying SQL Server migrations
- Uploading and displaying profile and gallery images
- Improving forms with validation and password-strength feedback

## Run

The default connection string targets SQL Server LocalDB.

```bash
dotnet restore lab3/lab3.csproj
dotnet ef database update --project lab3/lab3.csproj
dotnet run --project lab3/lab3.csproj
```

## Repository navigation

- [Previous lab: Week 03](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-03)
- [Final term project (`main`)](https://github.com/Bngsuyy/Food.sue-Catering-)
- [Next lab: Week 05](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-05)
