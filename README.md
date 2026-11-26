# csharp-mssql-orders

.NET 8 order API bound to Microsoft SQL Server. Use this repository for M-Upgrade, M-Basic, and M-Container-Mono. The pathway decides which files Studio is allowed to change.

## Layout

```
Orders.sln
src/Orders.Api/
  Program.cs
  Controllers/     HTTP adapters
  Services/        application logic
  Repositories/    ADO.NET and EF Core access
  Data/            OrdersDbContext
  Entities/        persistence model
  Models/          request and response types
  Properties/      launch settings
  appsettings.json
  web.config
tests/Orders.Api.Tests/
db/mssql/          SQL Server schema for the paired database
k8s/               Kubernetes manifests
```

## Stack

- .NET 8
- `Microsoft.Data.SqlClient` 5.2.2 and `SqlConnection` / `SqlCommand`
- EF Core `UseSqlServer()`, `nvarchar` / `bit` / `datetime` column types, `GETDATE()` defaults
- Connection string in `appsettings.json`, `appsettings.Development.json`, and `web.config` (`System.Data.SqlClient`)
- T-SQL: `TOP`, `NOLOCK`, `ISNULL`, `GETDATE`, `DATEADD`, `LEN`, `OUTPUT INSERTED`, `EXEC`, `@@VERSION`

## Database

Apply `db/mssql/schema.sql` as the MSSQL database paired with this application. It creates `ordersdb` (`dbo.customers`, `dbo.orders`, `dbo.usp_touch_order`).

Sample login used in config and compose: `sa` / `ChangeMe_123`.

## Build

```
dotnet test Orders.sln -c Release
```

The API listens on port 8080. `GET /api/orders`, `POST /api/orders`, and `GET /api/health/db` need a running SQL Server with the schema applied.
