# CENG 382 — Lab 05

This lab introduces an ASP.NET Core MVC application backed by SQL Server and
Entity Framework Core, using the Northwind sample database for table operations.

## What I practiced

- Configuring multiple EF Core database contexts
- Mapping Northwind entities such as customers, orders, and shippers
- Reading SQL Server data in MVC controllers
- Rendering database records in strongly typed Razor views
- Keeping Identity data separate from the sample business database

## Run

The default connection strings target SQL Server LocalDB and expect a `Northwind`
database.

```bash
dotnet restore Ceng382_25-26_202311086.sln
dotnet run --project Northwind.Mvc/Northwind.Mvc.csproj
```

## Repository navigation

- [Previous lab: Week 04](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-04)
- [Final term project (`main`)](https://github.com/Bngsuyy/Food.sue-Catering-)
- [Next lab: Week 06](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-06)
