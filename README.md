# Smart Inventory Standard API

Controller-based C# ASP.NET Core API for a Smart Inventory Management System.

## Architecture

The project uses a Clean Architecture layout:

- `SmartInventory.Domain` - Models/entities and enums
- `SmartInventory.Application` - Interfaces/contracts
- `SmartInventory.Infrastructure` - Repository and security implementations
- `SmartInventory.Api` - Controllers, Views/DTOs, middleware, Swagger, JWT setup
- `SmartInventory.Tests` - xUnit tests

The API follows an MVC-style structure:

- Models are in `src/SmartInventory.Domain/Models`
- Views are DTOs in `src/SmartInventory.Api/Views`
- Controllers are in `src/SmartInventory.Api/Controllers`

## Run

```powershell
dotnet build SmartInventory.slnx
dotnet run --project .\src\SmartInventory.Api\SmartInventory.Api.csproj --urls http://localhost:5090
```

Open Swagger:

```text
http://localhost:5090/swagger
```

## Test

```powershell
dotnet test SmartInventory.slnx
```

## Current Implementation

Implemented:

- JWT authentication foundation
- Refresh token model and issuing
- Email verification token workflow
- Forgot password and reset password workflow
- Role enum: Admin, Manager, Staff
- User CRUD/profile/change password
- Product CRUD
- Category CRUD
- Customer CRUD
- Supplier CRUD
- Warehouse CRUD
- Inventory stock in/out/adjustment
- Low stock endpoint
- Order CRUD/status/cancel/invoice hook
- Payment record CRUD with Paystack, Flutterwave, Stripe-ready enum
- Reporting endpoints
- Swagger/OpenAPI
- Global exception middleware
- Rate limiting
- Password hashing
- Docker and Docker Compose
- xUnit starter test

Database-ready:

- SQL Server connection string is configured.
- EF Core SQL Server package is installed.
- Current repository is in-memory for fast Swagger testing.
- Replace `InMemoryRepository<T>` with EF Core repositories and add migrations when moving to persistent storage.

See `FILE_EXPLANATION.txt` for a file-by-file explanation.
