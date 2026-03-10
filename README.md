# Mini Order Management Application

A backend application demonstrating **Clean Architecture**, **SOLID principles**, **DDD**, **CQRS**, **FluentValidation**, **Repository + Unit of Work**, and **Swagger** in C# / .NET 8.

---

## Table of Contents

1. [Project Structure](#project-structure)
2. [Architecture & Design Approach (DDD)](#architecture--design-approach-ddd)
3. [CQRS Implementation](#cqrs-implementation)
4. [Repository & Unit of Work](#repository--unit-of-work)
5. [FluentValidation](#fluentvalidation)
6. [EF Core & Migrations](#ef-core--migrations)
7. [How to Run](#how-to-run)
8. [How to Run Tests](#how-to-run-tests)
9. [Swagger / API Access](#swagger--api-access)
10. [SOLID Principles Applied](#solid-principles-applied)

---

## Project Structure

```
OrderManagement/
├── src/
│   ├── OrderManagement.Domain/          # Enterprise business rules
│   │   ├── Entities/
│   │   │   ├── BaseEntity.cs
│   │   │   ├── Customer.cs              # Aggregate Root
│   │   │   ├── Order.cs
│   │   │   └── CustomerProfile.cs
│   │   └── Exceptions/
│   │       └── DomainException.cs
│   │
│   ├── OrderManagement.Application/     # Application business rules (use cases)
│   │   ├── Common/
│   │   │   ├── Interfaces/
│   │   │   │   ├── ICustomerRepository.cs
│   │   │   │   ├── IOrderRepository.cs
│   │   │   │   └── IUnitOfWork.cs
│   │   │   └── Behaviors/
│   │   │       ├── ValidationBehavior.cs
│   │   │       └── LoggingBehavior.cs
│   │   ├── Customers/
│   │   │   ├── Commands/CreateCustomer/
│   │   │   │   ├── CreateCustomerCommand.cs
│   │   │   │   ├── CreateCustomerCommandHandler.cs
│   │   │   │   └── CreateCustomerCommandValidator.cs
│   │   │   └── Queries/GetCustomerById/
│   │   │       ├── GetCustomerByIdQuery.cs
│   │   │       └── GetCustomerByIdQueryHandler.cs
│   │   ├── Orders/
│   │   │   ├── Commands/CreateOrder/
│   │   │   │   ├── CreateOrderCommand.cs
│   │   │   │   ├── CreateOrderCommandHandler.cs
│   │   │   │   └── CreateOrderCommandValidator.cs
│   │   │   └── Queries/GetOrdersByCustomerId/
│   │   │       └── GetOrdersByCustomerIdQuery.cs    # Query + Handler combined
│   │   ├── DTOs/
│   │   │   └── CustomerDto.cs
│   │   └── DependencyInjection.cs
│   │
│   ├── OrderManagement.Infrastructure/  # Frameworks & drivers (EF Core)
│   │   ├── Persistence/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── UnitOfWork.cs
│   │   │   ├── Configurations/
│   │   │   │   ├── CustomerConfiguration.cs
│   │   │   │   ├── OrderConfiguration.cs
│   │   │   │   └── CustomerProfileConfiguration.cs
│   │   │   └── Repositories/
│   │   │       ├── CustomerRepository.cs
│   │   │       └── OrderRepository.cs
│   │   └── DependencyInjection/
│   │       └── InfrastructureServiceExtensions.cs
│   │
│   └── OrderManagement.API/             # Interface adapters (controllers)
│       ├── Controllers/
│       │   ├── CustomersController.cs
│       │   └── OrdersController.cs
│       ├── Middleware/
│       │   └── GlobalExceptionMiddleware.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── appsettings.Development.json
│
└── tests/
    └── OrderManagement.Tests/
        ├── Application/
        │   ├── Commands/
        │   │   ├── CreateCustomerCommandHandlerTests.cs
        │   │   └── CreateOrderCommandHandlerTests.cs
        │   ├── Queries/
        │   │   └── GetCustomerByIdQueryHandlerTests.cs
        │   └── DomainEntityTests.cs
        └── TestDbContextFactory.cs
```

---

## Architecture & Design Approach (DDD)

This project applies **Domain-Driven Design (DDD)**:

### Why DDD?
The domain model is the heart of the application. DDD keeps business rules inside the domain and prevents them from leaking into controllers, infrastructure, or other layers.

### Key DDD Concepts Applied

| Concept | Implementation |
|---|---|
| **Aggregate Root** | `Customer` — the entry point for all operations on orders and profiles |
| **Entities** | `Customer`, `Order`, `CustomerProfile` all extend `BaseEntity` with identity-based equality |
| **Domain Rules** | Enforced inside aggregate methods (`PlaceOrder`, `SetProfile`), never in controllers |
| **Domain Exceptions** | `DomainException` signals business rule violations (distinct from technical errors) |
| **Infrastructure Independence** | Domain has zero dependencies on EF Core or any framework |
| **Encapsulation** | `Order` can only be created via `Customer.PlaceOrder()` — the constructor is `internal` |

### Layer Dependencies (Dependency Rule)
```
API  →  Application  →  Domain
Infrastructure  →  Application (implements interfaces)
```
Infrastructure implements application interfaces (e.g., `IUnitOfWork`) — the domain and application layers never reference infrastructure directly.

---

## CQRS Implementation

CQRS (Command Query Responsibility Segregation) separates **writes** from **reads** using **MediatR**.

### Commands (Write Side)
| Command | Handler | Purpose |
|---|---|---|
| `CreateCustomerCommand` | `CreateCustomerCommandHandler` | Creates a new customer (optionally with profile) |
| `CreateOrderCommand` | `CreateOrderCommandHandler` | Places an order for an existing customer |

- Commands return the new entity's ID
- Commands enforce business rules (e.g., customer must exist)
- Commands delegate domain logic to aggregates

### Queries (Read Side)
| Query | Handler | Returns |
|---|---|---|
| `GetCustomerByIdQuery` | `GetCustomerByIdQueryHandler` | `CustomerDto` (with profile + orders) |
| `GetOrdersByCustomerIdQuery` | `GetOrdersByCustomerIdQueryHandler` | `IReadOnlyList<OrderDto>` |

- Queries are read-only — no `SaveChanges` is ever called
- Queries return DTOs, never domain entities (protecting the domain model)

### MediatR Pipeline Behaviors (cross-cutting concerns)
```
Request → LoggingBehavior → ValidationBehavior → Handler
```
- **LoggingBehavior**: logs entry, exit, and elapsed time for every request
- **ValidationBehavior**: runs FluentValidation before the handler; throws `ValidationException` on failure

---

## Repository & Unit of Work

### Repository Pattern
Each repository implements a typed interface defined in the **Application** layer:
- `ICustomerRepository` / `CustomerRepository`
- `IOrderRepository` / `OrderRepository`

Repositories are **thin** — they delegate to EF Core's `DbContext`. No manual change tracking needed; EF handles it automatically.

### Unit of Work
`IUnitOfWork` exposes repositories and coordinates persistence:

```csharp
public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IOrderRepository Orders { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

**Key rule**: Handlers access repositories **only** through `IUnitOfWork`. Repositories are **never** injected directly.

```csharp
// ✅ Correct
public CreateCustomerCommandHandler(IUnitOfWork unitOfWork, ...)

// ❌ Wrong — never do this
public CreateCustomerCommandHandler(ICustomerRepository repo, ...)
```

EF Core's `DbContext` is itself a Unit of Work implementation. `UnitOfWork` wraps it behind an interface so the application layer stays infrastructure-agnostic.

---

## FluentValidation

Validators are co-located with their commands:

```
CreateCustomerCommand.cs
CreateCustomerCommandValidator.cs   ← same folder
CreateCustomerCommandHandler.cs
```

### Example rules enforced:
- Customer name is required and max 200 characters
- Email must be valid format
- Order total must be greater than zero
- Order date cannot be in the future
- CustomerId must be positive

> **Note**: "Customer must exist" is a **business rule** validated in the handler (requires DB access), not in the FluentValidation validator (which is for structural/format validation only).

All validators are auto-registered via `AddValidatorsFromAssembly()` and invoked automatically by `ValidationBehavior` in the MediatR pipeline.

---

## EF Core & Migrations

- **Database**: SQLite (default, zero configuration). Change to SQL Server by updating `appsettings.json`.
- **Approach**: Code First with Fluent API configuration
- **Migrations**: Applied automatically on startup via `db.Database.Migrate()`

### Relationships configured via Fluent API

**One-to-Many** (Customer → Orders):
```csharp
builder.HasMany(c => c.Orders)
    .WithOne(o => o.Customer)
    .HasForeignKey(o => o.CustomerId)
    .OnDelete(DeleteBehavior.Cascade);
```

**One-to-One** (Customer → CustomerProfile):
```csharp
builder.HasOne(c => c.Profile)
    .WithOne(p => p.Customer)
    .HasForeignKey<CustomerProfile>(p => p.CustomerId)
    .OnDelete(DeleteBehavior.Cascade);
```

### To create/apply migrations manually:
```bash
cd src/OrderManagement.API

# Create a new migration
dotnet ef migrations add InitialCreate --project ../OrderManagement.Infrastructure --startup-project .

# Apply migrations
dotnet ef database update --project ../OrderManagement.Infrastructure --startup-project .
```

---

## How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Steps

```bash
# 1. Clone the repository
git clone <repo-url>
cd OrderManagement

# 2. Restore dependencies
dotnet restore

# 3. Run the API (migrations apply automatically)
cd src/OrderManagement.API
dotnet run
```

The API starts at `https://localhost:5001` (or `http://localhost:5000`).

---

## How to Run Tests

```bash
# From the solution root
dotnet test

# With detailed output
dotnet test --logger "console;verbosity=detailed"

# Run a specific test class
dotnet test --filter "ClassName=CreateCustomerCommandHandlerTests"
```

---

## Swagger / API Access

Swagger UI is available **in development mode** at the root URL:

```
http://localhost:5000
```

or

```
https://localhost:5001
```

### Available Endpoints

| Method | URL | Description |
|---|---|---|
| `POST` | `/api/customers` | Create a new customer |
| `GET` | `/api/customers/{id}` | Get customer by ID (with profile + orders) |
| `POST` | `/api/orders` | Create an order for a customer |
| `GET` | `/api/customers/{customerId}/orders` | Get all orders for a customer |

### Sample Request: Create Customer
```json
POST /api/customers
{
  "name": "Alice Smith",
  "email": "alice@example.com",
  "address": "123 Main St",
  "phoneNumber": "+1-800-555-0100"
}
```

### Sample Request: Create Order
```json
POST /api/orders
{
  "customerId": 1,
  "orderDate": "2024-06-15T00:00:00Z",
  "totalAmount": 149.99
}
```

---

## SOLID Principles Applied

| Principle | Where |
|---|---|
| **S**ingle Responsibility | Each class has one job: handlers only handle, validators only validate, controllers only route |
| **O**pen/Closed | New validators and behaviors plug into the pipeline without modifying existing code |
| **L**iskov Substitution | `UnitOfWork` implements `IUnitOfWork`; any implementation can replace it |
| **I**nterface Segregation | `ICustomerRepository` and `IOrderRepository` are separate, focused interfaces |
| **D**ependency Inversion | Application defines interfaces; Infrastructure implements them. High-level modules never depend on low-level modules |

---

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET 8 | Runtime |
| ASP.NET Core | Web framework |
| Entity Framework Core 8 | ORM / Code First |
| SQLite | Default database (zero config) |
| MediatR | CQRS / mediator pattern |
| FluentValidation | Command validation |
| Swashbuckle | Swagger / OpenAPI |
| xUnit | Unit testing |
| Moq | Mocking |
| FluentAssertions | Test assertion library |
| EF In-Memory | In-memory database for tests |
