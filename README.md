# Northstar Sales Order Management

A full-stack .NET starter for managing sales orders with **ASP.NET Core Web API**, **Blazor WebAssembly**, **SQL Server**, and a stored-procedure-based data layer.

This repository keeps the original learning objective—CRUD through SQL Server stored procedures and a separate browser client—but turns the sample into a coherent, reusable project. The implementation targets **.NET 10 LTS** rather than the original mixed .NET 8/.NET 9 projects. .NET 10 is the supported LTS baseline through November 2028.

## What it includes

- Sales-order list with text search and exact-date filtering.
- Create, read, update, and delete flows.
- Customer lookup from `dbo.COM_CUSTOMER` and a customer selector in the form.
- ASP.NET Core REST endpoints with request validation and consistent Problem Details errors.
- ADO.NET repository using typed SQL parameters and async I/O.
- A single SQL Server stored procedure for list, get, and mutation actions.
- Transaction handling and SQL error-number mapping for duplicate orders, missing customers, and missing orders.
- Shared request/response contracts between the API and browser client.
- Responsive Blazor UI, reusable styling, and a small automated validation test suite.
- Development CORS configuration, health endpoint, OpenAPI document, and safe local configuration defaults.

## Solution layout

```text
SalesOrderManagementStarter/
├── database/
│   ├── 01_schema.example.sql
│   └── 02_sales_order_procedure.sql
├── src/
│   ├── SalesOrder.Api/          # ASP.NET Core API + SQL Server repository
│   ├── SalesOrder.Client/       # Blazor WebAssembly application
│   └── SalesOrder.Contracts/    # Shared DTOs and request validation
├── tests/
│   └── SalesOrder.Api.Tests/    # Contract validation tests
├── Directory.Build.props
├── SalesOrderManagement.sln
└── README.md
```

## Requirements

- .NET 10 SDK.
- SQL Server 2019 or later (or Azure SQL Database).
- A database containing the sales-order and customer tables described below.
- A modern browser.

## Database setup

1. Create a development database, for example `SalesOrderDb`.
2. Connect to that database in SQL Server Management Studio or Azure Data Studio.
3. For a **new/empty development database only**, run `database/01_schema.example.sql`. It creates the two tables, a unique order-number index, and a few sample customers.
4. Run `database/02_sales_order_procedure.sql` to create or update `dbo.usp_SalesOrder`.

Do not run the example schema script over an existing production database. The API expects this existing-table contract:

| Object | Column | Expected type |
|---|---|---|
| `dbo.SO_ORDER` | `SO_ORDER_ID` | `BIGINT` |
| `dbo.SO_ORDER` | `ORDER_NO` | `VARCHAR(20)` |
| `dbo.SO_ORDER` | `ORDER_DATE` | `DATE` |
| `dbo.SO_ORDER` | `COM_CUSTOMER_ID` | `INT` |
| `dbo.COM_CUSTOMER` | `COM_CUSTOMER_ID` | `INT` |
| `dbo.COM_CUSTOMER` | `CUSTOMER_NAME` | Character column |

The customer table must have a primary/unique key on `COM_CUSTOMER_ID`; `SO_ORDER.COM_CUSTOMER_ID` should reference it. `ORDER_NO` should be unique. Adjust the scripts and reader mappings together when your real database uses different types or names.

The stored procedure accepts `LIST`, `GET`, `INSERT`, `UPDATE`, and `DELETE`. Search matches order number or customer name. The optional order-date filter matches a calendar date exactly. SQL errors 51001–51003 represent expected business-rule failures and are translated to HTTP 409, 400, and 404 respectively.

## Local configuration

The connection string is intentionally not committed. Configure it with .NET user-secrets from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SalesOrderDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True" --project src/SalesOrder.Api/SalesOrder.Api.csproj
```

For SQL authentication, use a local secret instead of committing the username or password:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SalesOrderDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True" --project src/SalesOrder.Api/SalesOrder.Api.csproj
```

The checked-in API configuration allows the default local client origins (`https://localhost:7043` and `http://localhost:5043`). Override `WebClientOrigins` for your own development or deployment hosts. The browser API base URL is in `src/SalesOrder.Client/wwwroot/appsettings.json`; change it for your API host.

For local HTTPS development, trust the ASP.NET Core development certificate once:

```bash
dotnet dev-certs https --trust
```

## Run the application

Restore and test:

```bash
dotnet restore SalesOrderManagement.sln
dotnet test SalesOrderManagement.sln
```

Start the API in terminal 1:

```bash
dotnet run --project src/SalesOrder.Api/SalesOrder.Api.csproj
```

Start the Blazor client in terminal 2:

```bash
dotnet run --project src/SalesOrder.Client/SalesOrder.Client.csproj
```

Open `https://localhost:7043`. The API listens on `https://localhost:7041` and `http://localhost:5041` in the provided launch profile.

Useful API endpoints:

| Method | Endpoint | Purpose |
|---|---|---|
| `GET` | `/health` | Process health |
| `GET` | `/openapi/v1.json` | OpenAPI document (Development only) |
| `GET` | `/api/customers` | Customer lookup |
| `GET` | `/api/sales-orders` | List, optionally `?search=...&orderDate=yyyy-MM-dd` |
| `GET` | `/api/sales-orders/{id}` | Get one order |
| `POST` | `/api/sales-orders` | Create an order |
| `PUT` | `/api/sales-orders/{id}` | Update an order |
| `DELETE` | `/api/sales-orders/{id}` | Delete an order |

Example create payload:

```json
{
  "orderNo": "SO-2026-001",
  "orderDate": "2026-12-22",
  "customerId": 1
}
```

## Replacing the old repository contents

This ZIP contains a clean repository root named `SalesOrderManagementStarter` and does not include a `.git` directory. To update an existing clone, copy the **contents** of this folder into the root of your existing Git working tree, allow the new files to overwrite matching paths, and remove obsolete files that are no longer present in this layout. Then review and push the replacement:

```bash
git status --short
git add -A
git commit -m "Rebuild sales order management starter"
git push
```

Keep your existing `.git` folder and remote configuration. Review `CHANGED_FILES.md` before committing.

## Scope and production notes

This is an educational starter, not a turnkey production deployment. Authentication/authorization, audit history, pagination, automated database migrations, deployment manifests, and production secret management are intentionally left as extension points because the original repository did not define those requirements. Add identity and authorization before exposing customer or order data to untrusted users.

## License

No license was present in the source repository. Add a license before redistributing this project publicly.
