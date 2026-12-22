# Rebuild manifest

The original repository has been replaced with a new solution layout. The ZIP includes no `.git` directory; keep the existing remote and copy these contents into the root of your existing clone.

## Added / rebuilt files

| File | Change |
|---|---|
| `.gitattributes` | Added consistent text line endings and binary asset handling. |
| `.github/workflows/ci.yml` | Added GitHub Actions restore, test, and build workflow. |
| `.editorconfig` | Added consistent formatting defaults. |
| `Directory.Build.props` | Centralized .NET 10, nullable, implicit-using, and language settings. |
| `SalesOrderManagement.sln` | Replaced the old solution with API, client, contracts, and tests projects. |
| `src/SalesOrder.Contracts/SalesOrder.Contracts.csproj` | Added shared contract library. |
| `src/SalesOrder.Contracts/Models/CustomerDto.cs` | Added customer lookup DTO. |
| `src/SalesOrder.Contracts/Models/SalesOrderDto.cs` | Added typed sales-order response DTO with `DateOnly`. |
| `src/SalesOrder.Contracts/Models/UpsertSalesOrderRequest.cs` | Added validated create/update request model. |
| `src/SalesOrder.Api/SalesOrder.Api.csproj` | Rebuilt API project for .NET 10 with supported OpenAPI and SqlClient packages. |
| `src/SalesOrder.Api/Program.cs` | Added fail-fast configuration, CORS, exception handling, OpenAPI, and health endpoint. |
| `src/SalesOrder.Api/appsettings.json` | Removed machine-specific SQL connection string; added local CORS origins. |
| `src/SalesOrder.Api/Properties/launchSettings.json` | Added explicit local API URLs. |
| `src/SalesOrder.Api/Controllers/SalesOrdersController.cs` | Replaced ad-hoc POST actions with conventional REST CRUD endpoints. |
| `src/SalesOrder.Api/Controllers/CustomersController.cs` | Added customer lookup endpoint. |
| `src/SalesOrder.Api/Data/ISalesOrderRepository.cs` | Added repository abstraction. |
| `src/SalesOrder.Api/Data/SqlSalesOrderRepository.cs` | Rebuilt ADO.NET data access with typed parameters, async calls, and SQL business-error mapping. |
| `src/SalesOrder.Api/Errors/SalesOrderExceptions.cs` | Added explicit business exception types. |
| `src/SalesOrder.Api/Errors/ApiExceptionHandler.cs` | Added consistent Problem Details responses and safe 500 responses. |
| `src/SalesOrder.Client/SalesOrder.Client.csproj` | Rebuilt Blazor WebAssembly project for .NET 10. |
| `src/SalesOrder.Client/Program.cs` | Added configured API client and root components. |
| `src/SalesOrder.Client/App.razor` | Replaced default router view. |
| `src/SalesOrder.Client/_Imports.razor` | Centralized client namespaces. |
| `src/SalesOrder.Client/Layout/MainLayout.razor` | Rebuilt application shell and navigation branding. |
| `src/SalesOrder.Client/Pages/SalesOrders.razor` | Rebuilt the sales-order page with filters, CRUD, customer selection, validation, loading, and error states. |
| `src/SalesOrder.Client/Services/SalesOrderApiClient.cs` | Added typed HTTP client for all API endpoints. |
| `src/SalesOrder.Client/wwwroot/appsettings.json` | Added configurable API base URL. |
| `src/SalesOrder.Client/wwwroot/index.html` | Replaced default Blazor host page and metadata. |
| `src/SalesOrder.Client/wwwroot/css/app.css` | Replaced default styling with responsive application UI. |
| `src/SalesOrder.Client/Properties/launchSettings.json` | Added explicit local client URLs. |
| `database/01_schema.example.sql` | Added optional, idempotent demo schema and sample customers. |
| `database/02_sales_order_procedure.sql` | Replaced legacy procedure with typed LIST/GET/INSERT/UPDATE/DELETE flow and transaction handling. |
| `tests/SalesOrder.Api.Tests/SalesOrder.Api.Tests.csproj` | Added test project. |
| `tests/SalesOrder.Api.Tests/GlobalUsings.cs` | Added the xUnit global using. |
| `tests/SalesOrder.Api.Tests/UpsertSalesOrderRequestTests.cs` | Added valid/invalid request validation tests. |
| `README.md` | Replaced the one-line description with setup, architecture, API, database, run, and migration instructions. |
| `.gitignore` | Replaced with focused .NET/IDE/secrets/database ignore rules. |

## Removed legacy files

The following old structure is intentionally removed from the rebuilt root:

- `SalesCustomerApp.sln`
- `SalesCustomerApi/` (old API, models, controller, repository, project file, local SQL settings)
- `SalesOrderFront/` (old Blazor UI, service, view model, components, vendored Bootstrap assets, sample weather data)
- `SalesCustomerResources/` (runtime-loaded resource assembly and generated designer)
- `SP_SO_ORDER_CRUD.sql` (replaced by `database/02_sales_order_procedure.sql`)

## Important behavior changes

- The browser now submits `CustomerId`; the previous form only sent customer name and could not satisfy the SQL foreign key contract.
- API routes and response payloads are consistent REST resources rather than `GetList`/`GetRecord`/`Maintain` POST wrappers.
- `OrderDate` is sent as an ISO `yyyy-MM-dd` date instead of loosely formatted strings.
- Search and date filtering are now implemented in SQL.
- The API no longer exposes SQL exception text or depends on a machine-specific developer connection string.
- The old resource-code localization assembly was removed; the API returns safe Problem Details messages for known business errors.
