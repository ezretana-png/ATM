# ATM Application - TM Coding Exercise

A web-based ATM application that allows users to manage two bank accounts, including deposits, withdrawals, and transfers, built with a clean, scalable, and modern architecture.

For the full-stack picture, including the Angular frontend and repository-wide architecture, see the [root README](../README.md).

## Technology Stack

| Area | Technology | Version or constraint | Purpose |
| --- | --- | --- | --- |
| Backend | .NET, C#, ASP.NET Core Web API | .NET 10 (`net10.0`) | HTTP API and dependency injection |
| Solution | `ATMApplication.slnx` | Modern .NET solution format | Backend project and test orchestration |
| Persistence | Entity Framework Core and SQLite | EF Core and SQLite provider 10.0.12 | Relational object mapping and file-backed persistence |
| Validation | FluentValidation | 12.2.0 | Request DTO validation |
| Frontend | Angular, TypeScript | Angular 22; standalone components, Signals, and `OnPush` | Browser UI |
| Frontend tooling | Angular application builder, Vitest, and jsdom | esbuild-based application builder; Vitest 4 (Vite-based); jsdom 28 | Frontend build and tests |
| Backend testing | xUnit, .NET Test SDK, coverlet, FluentAssertions | xUnit 2.9.3; xUnit runner 3.1.4; .NET Test SDK 17.14.1; FluentAssertions 8.11.0 | Unit and HTTP-level integration tests |

## Architecture and Technical Decisions

The backend follows **Clean Architecture** principles with unidirectional dependencies:

```text
Domain <- Application <- Infrastructure <- Api
```

Each layer depends only on the layer beneath it. The domain has no project or external package dependencies, keeping the core business rules independent of frameworks, databases, and user interfaces.

### Domain Layer

- **Entities:** `Account` and `Transaction`. `Account` acts as the aggregate root and owns its transaction collection. After construction, balance changes are applied through `Deposit`, `Withdraw`, `TransferOut`, and `TransferIn`; the `Balance` setter is private.
- **Value objects:** The `Money` record encapsulates an amount and currency instead of passing raw `decimal` values through the domain. `Money.Create` rejects negative amounts and rounds to two decimal places with banker's rounding (`MidpointRounding.ToEven`). The default currency is `USD`; currency codes are carried by the value object, but no currency allow-list validation is currently enforced.
- **Domain exceptions:** `DomainException` is the base exception, with `InvalidTransactionException` for invalid operations and `InsufficientFundsException` for insufficient balances. Business rules fail by throwing specific exceptions rather than returning boolean flags. The application layer separately uses `NotFoundException` when an account does not exist.

### Application Layer

- **Use cases:** `AccountService` orchestrates account listing, transaction history, deposits, withdrawals, and transfers. It does not know how data is persisted and interacts with persistence only through `IAccountRepository`.
- **DTOs:** Immutable `record` types are used to transfer data between layers. Domain entities are never exposed directly as API response models or bound from JSON payloads.

### Infrastructure Layer

- **EF Core and SQLite:** SQLite was chosen over the EF Core InMemory provider because it supports file-backed relational persistence and transaction semantics, which is important when exercising transfer atomicity. The trade-off is that tests and local runs interact with a real SQLite database rather than an entirely in-memory store.
- **Omitted concurrency token:** `RowVersion` was initially considered for optimistic concurrency, but SQLite does not support the database-generated row-version behavior used by SQL Server. The provider-generated concurrency token was therefore omitted for this single-user exercise rather than adding a custom concurrency mechanism. Each use case loads the account, applies the operation, and persists it through one EF Core `SaveChangesAsync` call; a transfer's tracked changes are committed atomically.
- **Client-generated GUID keys:** Both `Account` and `Transaction` use GUID primary keys. Their EF Core mappings call `.ValueGeneratedNever()` so EF Core does not assume that the database generates the key or try to retrieve a generated value. For newly supplied client IDs, this also prevents EF Core from marking the entity as modified instead of added. Transaction IDs are created in the domain with `Guid.NewGuid()`, and account IDs are supplied by the domain or seed configuration.
- **`EnsureCreated` schema bootstrap:** `Database.EnsureCreated()` creates the initial SQLite schema and applies the seed data when the database does not already exist. This keeps local setup simple without requiring migration commands, but it does not create migration history. EF Core migrations will need to be introduced before evolving a deployed schema.

### API Layer

- **Validation:** FluentValidation 12.2.0 is registered through `FluentValidation.DependencyInjectionExtensions`. The deprecated `FluentValidation.AspNetCore` package is not used. Instead, the global `ValidationFilter` implements `IAsyncActionFilter` and validates action arguments before controller actions execute, keeping controllers thin and avoiding obsolete dependencies. Amounts must be greater than zero, and transfer account identifiers must be present and different.
- **Error handling:** The global `ExceptionHandlingMiddleware` catches exceptions and returns a small ProblemDetails-shaped JSON object with `status`, `title`, and `detail` fields. This is not the complete ASP.NET Core `ProblemDetails` type. The exception-to-status mapping is:

  | Exception | HTTP status |
  | --- | --- |
  | `NotFoundException` | `404 Not Found` |
  | `InsufficientFundsException` | `409 Conflict` |
  | `DomainException` | `400 Bad Request` |
  | Any other exception | `500 Internal Server Error` |

- **Security:** The local launch profile uses HTTPS at `https://localhost:7225`, and `UseHttpsRedirection()` is enabled for HTTP requests. The `AllowAngular` CORS policy is restricted to the development origin `http://localhost:4200`.

### Frontend Integration

The Angular frontend calls relative URLs beginning with `/api`. During development, `../ATMFE/proxy.conf.json` forwards those requests to `https://localhost:7225`. The proxy keeps browser requests same-origin and avoids relying on permissive CORS. Its `secure: false` option allows the local development proxy to accept the backend's development certificate; it is a local-development setting and should not be copied to production.

## Repository Hygiene and Secrets

The repository-level `../.gitignore` excludes .NET build output, Node dependencies, Angular build output, SQLite database files and sidecars, local configuration, certificates, keys, and common secret files. Credentials should not be committed. Local secrets should be supplied with .NET user secrets or environment variables, and environment-specific configuration should remain outside source control.

## How to Run Locally

### Prerequisites

- .NET 10 SDK
- Node.js `^20.19.0 || ^22.12.0 || >=24.0.0`
- npm; `../ATMFE/package.json` specifies npm 11.13.0 as the package manager

### Backend API

From the `ATMApplication` directory, restore and run the API:

```powershell
dotnet restore ".\ATMApplication.slnx"
dotnet run --project ".\ATM.Api\ATM.Api.csproj"
```

To build the complete solution without restoring separately:

```powershell
dotnet build ".\ATMApplication.slnx" -v:m
```

Alternatively, in Visual Studio:

1. Open `ATMApplication.slnx`.
2. Set `ATM.Api` as the startup project and press **F5**.
3. The API listens at `https://localhost:7225`.

The SQLite database file, `atm.db`, is created in the API project's working directory when the schema does not already exist. The first schema creation also applies two seed accounts.

### Frontend Application

From the repository's `../ATMFE` directory:

```powershell
npm install
npm start
```

Open `https://localhost:4200` in the browser and accept the local development certificate warning if prompted.

### Seed Data

| ID | Name | Initial balance |
| --- | --- | --- |
| `11111111-1111-1111-1111-111111111111` | Cuenta de Ahorros | `1000.00` |
| `22222222-2222-2222-2222-222222222222` | Cuenta Corriente | `500.00` |

The seed is applied when EF Core creates the schema. If `atm.db` already exists, `EnsureCreated` does not recreate the database or reapply the seed.

## Testing

The backend contains both domain unit tests and HTTP-level integration tests. From the `ATMApplication` directory, run the complete solution test suite:

```powershell
dotnet test ".\ATMApplication.slnx"
```

The test projects cover the following areas:

- `ATM.Domain.Tests`: three xUnit tests covering rejection of negative money, two-decimal banker's rounding, and the `Money` addition operator.
- `ATM.Api.IntegrationTests`: four HTTP-level tests using `WebApplicationFactory<Program>` and a real `integration_test.db` SQLite file. They cover account listing, withdrawal with insufficient funds returning `409 Conflict`, a successful deposit returning `204 No Content`, and invalid negative withdrawal input returning `400 Bad Request`.

In Visual Studio, open Test Explorer and run all tests.

## Documentation

See the [root repository README](../README.md) for the full-stack architecture, API reference, frontend overview, security notes, and repository-level tradeoffs.
