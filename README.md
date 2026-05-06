# OrderManagement API

A production-quality REST API built with .NET 8 for managing orders. Implements a clean 3-layer architecture with structured logging, FluentValidation, Entity Framework Core (database-first), and standardized error handling.

## Architecture

```
OrderManagement.API          → Controllers, Middleware, Validators
OrderManagement.Services     → Business Logic, DTOs, AutoMapper
OrderManagement.Repository   → EF Core DbContext, Entities, Data Access
```

Each layer is a separate project with its own dependency injection registration. Layers communicate through interfaces — no concrete dependencies cross project boundaries.

## Tech Stack

- **.NET 8** — ASP.NET Core Web API
- **Entity Framework Core 8** — SQL Server, database-first with scaffolding
- **Serilog** — Structured logging to Console and rolling file
- **FluentValidation** — Request validation with conditional rules
- **AutoMapper** — Entity-to-DTO mapping
- **JWT Bearer Authentication** — Pre-wired, disabled by default
- **Swagger / OpenAPI** — Interactive API documentation

## Prerequisites

- .NET 8 SDK
- SQL Server 2022 (or SQL Server Express / LocalDB)
- SQL Server Management Studio (SSMS)
- Visual Studio 2022

## Getting Started

### 1. Create the Database

Open SSMS, connect to your SQL Server instance, and run the script in `SQL/001_CreateOrdersTable.sql`. This creates the `OrderManagementDB` database, the `Orders` table with constraints, and optional seed data.

### 2. Update the Connection String

Edit `OrderManagement.API/appsettings.Development.json` and set your server name:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=OrderManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Run the Application

```bash
cd OrderManagement.API
dotnet run
```

Swagger UI opens at `https://localhost:7082/swagger`.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/orders` | List all orders (active by default) |
| GET | `/api/orders?onlyActive=false` | List all orders including soft-deleted |
| GET | `/api/orders/{id}` | Get a single order by ID |
| POST | `/api/orders` | Create a new order |
| PUT | `/api/orders/{id}` | Update an existing order |
| DELETE | `/api/orders/{id}` | Soft-delete an order |

### Request Examples

**Create Order**
```json
POST /api/orders
{
  "customerName": "Ahmad Al Mansoori",
  "totalAmount": 250.00,
  "shippingAddress": "Abu Dhabi, UAE",
  "notes": "Express delivery requested"
}
```

**Update Order**
```json
PUT /api/orders/{id}
{
  "customerName": "Ahmad Al Mansoori",
  "totalAmount": 275.00,
  "status": "Confirmed",
  "shippingAddress": "Dubai, UAE",
  "notes": "Updated delivery address"
}
```

Valid status values: `Pending`, `Confirmed`, `Shipped`, `Delivered`, `Cancelled`.

## Error Handling

All errors return a standardized envelope:

```json
{
  "errors": [
    {
      "type": "VALIDATION_ERROR",
      "code": "1900004",
      "message": "Customer name is required."
    }
  ]
}
```

| Type | Code | HTTP Status | Trigger |
|------|------|-------------|---------|
| VALIDATION_ERROR | 1900004 | 400 | Request body fails validation |
| NOT_FOUND_ERROR | 1900001 | 404 | Entity does not exist |
| CONFLICT_ERROR | 1900002 | 409 | Business rule violation |
| TIMEOUT_ERROR | 9999998 | 504 | Database request timed out |
| INTERNAL_ERROR | 9999999 | 500 | Unhandled exception |

## Logging

Every request is traced end-to-end with a unique `TransactionId` that flows through all three layers. Logs use a structured separator format for easy searching and correlation.

```
********************************************
OrdersController :: Create :: Request received
TransactionId: 20260424184309-649f75a60a7549e2a
********************************************
```

Log output is written to both the console and daily rolling files in the `logs/` directory (retained for 30 days).

| Level | Usage |
|-------|-------|
| Information | Happy path operations |
| Warning | Validation failures |
| Error | Exceptions and not-found conditions |

## Project Structure

```
OrderManagement/
├── OrderManagement.API/
│   ├── Controllers/          # API endpoints
│   ├── Middleware/            # Exception handling, request logging
│   ├── Models/Responses/     # Standardized error envelope
│   ├── Validators/           # FluentValidation rules
│   ├── Program.cs            # DI registration, middleware pipeline
│   └── appsettings*.json     # Configuration
├── OrderManagement.Services/
│   ├── BusinessLogic/        # Service interfaces and implementations
│   ├── DTOs/                 # Data transfer objects
│   ├── Mappings/             # AutoMapper profiles
│   └── DependencyInjection.cs
├── OrderManagement.Repository/
│   ├── Data/                 # EF Core DbContext
│   ├── Models/Domain/        # Entity classes
│   ├── Services/             # Repository interfaces and implementations
│   └── DependencyInjection.cs
└── SQL/
    └── 001_CreateOrdersTable.sql
```

## Authentication

JWT Bearer authentication is pre-configured in the middleware pipeline but disabled by default via `[AllowAnonymous]`. To enforce authentication, remove the `[AllowAnonymous]` attribute from the controller and configure valid JWT settings in `appsettings.Development.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-minimum-32-characters",
    "Issuer": "OrderManagement",
    "Audience": "OrderManagement",
    "ExpirationMinutes": 60
  }
}
```

## Configuration

All configuration is environment-driven:

- `appsettings.json` — Production defaults with placeholder values (safe for source control)
- `appsettings.Development.json` — Local development values (excluded from source control via `.gitignore`)

## License

MIT
