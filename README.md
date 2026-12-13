# ATM

A full-stack ATM application for listing accounts, reviewing transaction history, and performing deposits, withdrawals, and transfers. The repository combines a .NET 10 Clean Architecture API with an Angular 22 standalone frontend, a SQLite database managed by Entity Framework Core, and automated domain, API integration, and frontend tests.

Repository: [github.com/ezretana-png/ATM](https://github.com/ezretana-png/ATM)

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Repository Layout](#repository-layout)
- [Domain Model](#domain-model)
- [API Reference](#api-reference)
- [Frontend](#frontend)
- [Getting Started](#getting-started)
- [Testing](#testing)
- [Architecture Decisions and Tradeoffs](#architecture-decisions-and-tradeoffs)
- [Security](#security)
- [Known Limitations and Next Steps](#known-limitations-and-next-steps)
- [License](#license)
- [Author](#author)

## Features

### Backend

- Clean Architecture layers with unidirectional dependencies and a framework-independent domain model.
- Account listing and per-account transaction history through a REST API.
- Deposit, withdrawal, and transfer use cases with business rules enforced by domain entities.
- A `Money` value object that rejects negative values and applies two-decimal banker's rounding.
- EF Core persistence with SQLite, relational mappings, cascade deletion, and seed data.
- FluentValidation request validation through a global action filter.
- Centralized exception handling with consistent HTTP status mapping and ProblemDetails-shaped JSON.
- HTTPS development profile, restricted CORS policy, and a native OpenAPI endpoint exposed in development.
- xUnit domain tests and HTTP-level integration tests backed by a real SQLite file.

### Frontend

- Angular 22 standalone components with no NgModules.
- Signal-based state and derived state with `computed`.
- `OnPush` change detection.
- Account selection, balances, transaction history, deposits, withdrawals, and transfers in one screen.
- Relative API URLs through an Angular development proxy.
- Clear red and green success/error feedback for operations.
- Vitest and jsdom component tests.

## Tech Stack

| Area 						| Technology 						| Version or constraint 				| Purpose 											|
| --- 						| --- 								| --- 									| --- 												|
| Backend runtime 			| .NET / ASP.NET Core 				| .NET 10 (`net10.0`) 					| HTTP API and dependency injection 				|
| Backend language 			| C# 								| .NET 10 target 						| Domain, application, infrastructure, and API code |
| Solution format 			| `.slnx` 							| `ATMApplication.slnx` 				| Modern .NET solution definition 					|
| Persistence 				| Entity Framework Core 			| 10.0.12 								| Relational object mapping and change tracking 	|
| Database 					| SQLite 							| EF Core provider 10.0.12 				| Local file-backed persistence 					|
| Validation 				| FluentValidation 					| 12.2.0 								| Request DTO validation 							|
| API documentation 		| ASP.NET Core OpenAPI 				| 10.0.12 								| Development OpenAPI output 						|
| Backend testing 			| xUnit, .NET Test SDK, coverlet 	| xUnit 2.9.3 							| Unit and integration test execution 				|
| Integration assertions 	| FluentAssertions 					| 8.11.0 								| Available to the integration test project 		|
| Frontend framework 		| Angular 							| 22; core 22.3.3 in the lockfile 		| Standalone component application 					|
| Frontend language 		| TypeScript 						| `~6.0.2`; 6.0.3 in the lockfile 		| Frontend implementation 							|
| Frontend HTTP 			| Angular `HttpClient` and RxJS 	| RxJS `~7.8.0` 						| API communication 								|
| Frontend testing 			| Vitest and jsdom 					| Vitest 4 / jsdom 28 					| Component unit tests 								|
| Frontend tooling 			| Angular CLI and build tooling 	| Angular 22 							| Development server and production build 			|
| Node.js 					| Supported runtime 				| `^20.19.0 || ^22.12.0 || >=24.0.0` 	| Frontend build and test runtime 					|

## Architecture

### Backend: Clean Architecture

The backend uses unidirectional dependencies in the order `Domain <- Application <- Infrastructure <- Api`. Each layer depends only on the layer beneath it; the domain has no project or external package dependencies.

```text
┌──────────────────────────────┐
│          ATM.Api              │
│ Controllers, validation,     │
│ middleware, dependency setup  │
└──────────────┬───────────────┘
               │ depends on
               v
┌──────────────────────────────┐
│     ATM.Infrastructure        │
│ EF Core, SQLite, repository  │
│ implementations, DI           │
└──────────────┬───────────────┘
               │ depends on
               v
┌──────────────────────────────┐
│       ATM.Application         │
│ DTOs, repository interface,  │
│ account use cases             │
└──────────────┬───────────────┘
               │ depends on
               v
┌──────────────────────────────┐
│         ATM.Domain            │
│ Entities, Money, domain rules │
│ and domain exceptions         │
└──────────────────────────────┘
```

The API delegates use cases to `AccountService`. The application layer depends on `IAccountRepository`, while the infrastructure layer implements that contract with EF Core. Domain entities are never exposed directly as API response models; the application layer maps them to DTOs.

### Frontend

```text
┌───────────────────────────────────────┐
│             ATMFE/src                 │
│                                       │
│ main.ts                               │
│   └── bootstraps the root component   │
│                                       │
│ app/                                  │
│   ├── app.ts                          │
│   │   └── Signals, computed state,     │
│   │       OnPush, user interactions    │
│   ├── app.html / app.css              │
│   ├── app.config.ts                   │
│   │   └── Router and HttpClient setup  │
│   ├── app.routes.ts                   │
│   ├── services/atm.service.ts         │
│   │   └── Typed HTTP API calls        │
│   ├── models/atm.models.ts            │
│   └── app.spec.ts                     │
│                                       │
│ proxy.conf.json                       │
│   └── Forwards /api to the backend    │
└───────────────────────────────────────┘
```

## Repository Layout

```text
ATM/
├── ATMApplication/
│   ├── ATM.Domain/
│   ├── ATM.Application/
│   ├── ATM.Infrastructure/
│   ├── ATM.Api/
│   ├── ATM.Domain.Tests/
│   ├── ATM.Api.IntegrationTests/
│   ├── ATMApplication.slnx
│   └── README.md
├── ATMFE/
│   ├── src/
│   │   ├── app/
│   │   ├── main.ts
│   │   ├── index.html
│   │   └── styles.css
│   ├── public/
│   ├── angular.json
│   ├── package.json
│   ├── package-lock.json
│   ├── proxy.conf.json
│   └── README.md
├── .gitignore
└── README.md
```

## Domain Model

### Account

`ATM.Domain/Entities/Account.cs` is the aggregate root for an account. It owns the current balance and its transaction collection. Balance changes are exposed through behavior methods rather than public setters:

- `Deposit(Money)` requires a positive amount and records a deposit.
- `Withdraw(Money)` requires a positive amount, rejects withdrawals above the available balance, and records a withdrawal.
- `TransferOut(Money, Guid)` applies the same positivity and balance checks and records the outgoing side of a transfer.
- `TransferIn(Money, Guid)` requires a positive amount and records the incoming side of a transfer.

Transfers use a shared `TransactionGroupId` so both sides can be associated in transaction history.

### Transaction

`ATM.Domain/Entities/Transaction.cs` records the account, type, amount, resulting balance, UTC occurrence time, and optional transfer group identifier. The supported types are `Deposit`, `Withdrawal`, `TransferIn`, and `TransferOut`.

### Money

`ATM.Domain/ValueObjects/Money.cs` wraps a decimal amount and currency code. `Money.Create` rejects negative amounts and rounds values to two decimal places using `MidpointRounding.ToEven` (banker's rounding). The type also provides arithmetic and comparison operators. The default currency for current operations is `USD`.

### Exceptions and invariants

- `DomainException` is the base exception for domain-specific failures.
- `InvalidTransactionException` represents an invalid operation, such as a non-positive transaction amount.
- `InsufficientFundsException` represents an operation that exceeds the available balance.
- `NotFoundException` represents a missing account and is mapped separately to HTTP 404.

Domain methods enforce transaction positivity, withdrawal and transfer balance limits, and creation of the corresponding transaction record. Constructor-level account invariants remain a documented limitation.

## API Reference

The API base URL for the default development profile is `https://localhost:7225`.

| Method | Route | Purpose | Success | Relevant errors |
| --- | --- | --- | --- | --- |
| `GET` | `/api/accounts` | List all accounts and balances | `200 OK` | `500` for unexpected failures |
| `GET` | `/api/accounts/{id}/transactions` | List an account's transactions, newest first | `200 OK` | `404` if the account does not exist; `500` for unexpected failures |
| `POST` | `/api/accounts/{id}/deposit` | Deposit funds into an account | `204 No Content` | `400` for invalid input; `404` if the account does not exist; `500` for unexpected failures |
| `POST` | `/api/accounts/{id}/withdraw` | Withdraw funds from an account | `204 No Content` | `400` for invalid input; `404` if the account does not exist; `409` for insufficient funds; `500` for unexpected failures |
| `POST` | `/api/accounts/transfer` | Transfer funds between two accounts | `204 No Content` | `400` for invalid input or the same source and target; `404` if either account does not exist; `409` for insufficient funds; `500` for unexpected failures |

### Request bodies

Deposit and withdrawal requests contain a positive amount:

```json
{
  "amount": 100.00
}
```

Transfer requests identify distinct source and target accounts and contain a positive amount:

```json
{
  "fromAccountId": "11111111-1111-1111-1111-111111111111",
  "toAccountId": "22222222-2222-2222-2222-222222222222",
  "amount": 100.00
}
```

### Error handling

`ExceptionHandlingMiddleware` catches exceptions before they reach the client and returns JSON with `status`, `title`, and `detail` fields in a ProblemDetails-shaped response. The current mapping is:

| Exception | Status |
| --- | --- |
| `NotFoundException` | `404 Not Found` |
| `InsufficientFundsException` | `409 Conflict` |
| `DomainException` | `400 Bad Request` |
| Any other exception | `500 Internal Server Error` |

Stack traces are not returned to the client. Unknown exceptions are logged server-side and converted to a 500 response.

### Validation

FluentValidation validators are registered from the API assembly and executed by the global `ValidationFilter` before controller actions run. Amounts must be greater than zero; transfer account identifiers must be present and different. Validation failures return `400 Bad Request` with an `errors` collection containing the affected property and message.

## Frontend

The frontend uses Angular standalone components and `bootstrapApplication`; no NgModules are present. The root component uses Signals for mutable state and `computed` for derived state, together with `ChangeDetectionStrategy.OnPush`.

`AtmService` uses `HttpClient` and relative URLs such as `/api/accounts` and `/api/accounts/{id}/transactions`. This keeps environment-specific backend URLs out of application code.

During development, `ATMFE/proxy.conf.json` forwards `/api` requests to `https://localhost:7225`. The Angular development server therefore proxies the request server-side and the browser sees a same-origin request, avoiding a cross-origin request and the need for permissive CORS. `secure: false` allows the proxy to accept the local development certificate; it is a local-development setting and should not be copied to production. The API also has a restricted CORS policy for the Angular development origin `http://localhost:4200`.

The interface displays account balances and transaction history, and reloads both after successful operations. Alerts use green styling for success and red styling for errors, and messages are cleared automatically after four seconds.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Node.js `^20.19.0 || ^22.12.0 || >=24.0.0`
- npm; `package.json` specifies npm 11.13.0 as the package manager

### Run the backend

From the repository root:

```powershell
dotnet restore ".\ATMApplication\ATMApplication.slnx"
dotnet run --project ".\ATMApplication\ATM.Api\ATM.Api.csproj"
```

The API starts at `https://localhost:7225` using the `https` launch profile. The SQLite database is created as `atm.db` in the API project's working directory. On first startup, the schema and two seed accounts are created.

### Run the frontend

From the `ATMFE` directory:

```powershell
npm ci
npm start
```

The Angular development server uses HTTPS and is available at `https://localhost:4200`. Accept the local development certificate if prompted by the browser.

### How the two applications connect

1. Start the backend at `https://localhost:7225`.
2. Start the Angular development server.
3. The frontend calls relative URLs beginning with `/api`.
4. The Angular proxy forwards those requests to `https://localhost:7225/api`.
5. The API returns JSON, which the frontend updates through Signals.

### Seed accounts

| ID | Name | Initial balance |
| --- | --- | --- |
| `11111111-1111-1111-1111-111111111111` | Cuenta de Ahorros | `1000.00` |
| `22222222-2222-2222-2222-222222222222` | Cuenta Corriente | `500.00` |

The seed is applied when EF Core creates the schema. If `atm.db` already exists, `EnsureCreated` does not recreate it.

## Testing

Run the backend tests from the repository root:

```powershell
dotnet test ".\ATMApplication\ATMApplication.slnx"
```

The backend suite contains:

- `ATM.Domain.Tests`: three xUnit tests covering rejection of negative money, two-decimal banker's rounding, and the `Money` addition operator.
- `ATM.Api.IntegrationTests`: four HTTP-level tests using `WebApplicationFactory<Program>` and a real `integration_test.db` SQLite file. They cover account listing, withdrawal with insufficient funds returning 409, a successful deposit returning 204, and invalid negative withdrawal input returning 400.

Run the frontend tests from the `ATMFE` directory:

```powershell
npm test -- --watch=false
```

The frontend suite contains two Vitest component tests that verify the root component can be created and renders its title.

## Architecture Decisions and Tradeoffs

### SQLite instead of EF Core InMemory

SQLite is used instead of the EF Core InMemory provider because it exercises real relational behavior, SQL generation, constraints, and transactional persistence. This gives the integration tests and local development a more representative execution model. The trade-off is that tests and local runs interact with a file-backed database rather than an entirely in-memory store.

### Concurrency token omitted

A `RowVersion` or database-generated concurrency token was omitted because SQLite does not support database-generated row-version behavior in the same way as SQL Server. Optimistic concurrency is therefore currently handled at the application level: each use case loads the account, applies the operation, and persists it through one EF Core save operation instead of comparing a provider-generated token. A robust conflict-detection strategy remains future work if concurrent writers are introduced.

### Client-generated GUID keys

Both `Account` and `Transaction` use GUID primary keys. EF mappings call `.ValueGeneratedNever()` so EF Core does not assume the database generates the key or attempt an update where an insert is required. This keeps key generation explicit in the domain and aligns the persistence model with client-created entities.

### FluentValidation through an action filter

The API uses FluentValidation 12 with dependency-injection registration and a global `IAsyncActionFilter`. This avoids the deprecated `FluentValidation.AspNetCore` package while keeping validation before action execution and controllers thin. The trade-off is maintaining a small custom filter instead of relying on a package-provided integration.

### Central exception-handling middleware

A single middleware component maps known exceptions to HTTP status codes and returns consistent JSON. This avoids repeated try/catch blocks in controllers and gives clients one error contract. The trade-off is that the response uses a small ProblemDetails-shaped object rather than ASP.NET Core's full `ProblemDetails` type.

### `EnsureCreated` for schema bootstrap

`Database.EnsureCreated()` is used to create the initial SQLite schema and seed data. This keeps local setup simple and avoids requiring migration commands before the first run. The trade-off is the absence of migration history, which will need to be addressed before evolving a deployed schema.

### Angular standalone components and Signals

Standalone components remove the need for NgModule declarations, while Signals provide explicit reactive state and `computed` values with less manual change-detection plumbing. `OnPush` further reduces unnecessary rendering work. The trade-off is that familiarity with the newer standalone and Signals APIs is required.

### Development proxy instead of permissive CORS

The Angular development proxy forwards `/api` requests to the backend, so the browser remains on a single origin. This is safer and simpler than enabling unrestricted CORS and keeps the API's own CORS policy narrow. Production hosting must be configured separately with an appropriate origin and TLS configuration.

### Vitest and jsdom

The frontend uses Angular 22's Vitest and jsdom test stack rather than the older Karma and Jasmine setup. This follows the framework's current default toolchain and avoids maintaining parallel test infrastructure. The trade-off is a smaller integration ecosystem than Karma in some specialized scenarios.

### Repository hygiene and secrets

The repository-level `.gitignore` excludes .NET build output, Node dependencies, Angular build output, SQLite database files and sidecars, local configuration, certificates, keys, and common secret files. No credentials are committed. Local secrets should be supplied with .NET user secrets or environment variables, and environment-specific configuration should remain outside source control.

## Security

- HTTPS is used by the backend launch profile and `UseHttpsRedirection` is enabled for HTTP requests.
- The Angular development server also uses HTTPS.
- Backend input is validated with FluentValidation before controller actions execute.
- Domain methods reject invalid transaction amounts and insufficient withdrawals.
- Controllers do not contain credentials, connection secrets, or persistence details.
- SQLite uses the local `Data Source=atm.db` connection string, which contains no credentials.
- Error responses do not include stack traces; unexpected exceptions are logged server-side.
- `.gitignore` excludes databases, certificates, keys, environment files, and local secret configuration.
- The backend CORS policy is restricted to the Angular development origin rather than allowing arbitrary origins.
- `secure: false` in the development proxy is limited to accepting a local development certificate and should not be used for production routing.

## Known Limitations and Next Steps

- The schema is currently bootstrapped with `EnsureCreated`. EF Core migrations and a versioned migration history are planned for schema evolution.
- The frontend route table is currently empty because the application is implemented as a single screen. Additional routed features can be introduced as the UI grows.
- Dedicated unit tests for the `Account` entity and its transaction invariants are still to be added.
- Domain invariants are not yet enforced in the entity's public constructor. Constructor validation is planned so invalid initial balances and account data cannot be introduced directly.
- Multi-account operations currently rely on one EF Core save operation. Explicit transaction orchestration in the application or infrastructure boundary is planned for more complex workflows.

## License

This project is currently unlicensed and proprietary. No open-source license has been granted, so the code may not be copied, modified, or redistributed without permission from the author.

## Author

Edwin Zuñiga <ezretana@gmail.com>
