# CENG 382 — Lab 06

This lab extends the Northwind MVC exercise with multi-table views and simple
data-management actions for shippers and customers.

## What I practiced

- Combining related datasets in an MVC view model
- Displaying customers and shippers in separate Razor tables
- Posting delete and status-toggle actions from table rows
- Mapping existing Northwind tables with EF Core Fluent API
- Improving action controls and active/passive status feedback

## Run

The default connection strings target SQL Server LocalDB and expect a `Northwind`
database.

```bash
dotnet restore Ceng382_25-26_202311086.sln
dotnet run --project Northwind.Mvc/Northwind.Mvc.csproj
```

## Repository navigation

- [Previous lab: Week 05](https://github.com/Bngsuyy/Food.sue-Catering-/tree/lab/week-05)
- [Final term project (`main`)](https://github.com/Bngsuyy/Food.sue-Catering-)
