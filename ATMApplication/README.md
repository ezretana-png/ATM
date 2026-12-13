# ATM Application - TM Coding Exercise

A web-based ATM application that allows users to manage two bank accounts (Deposits, Withdrawals, and Transfers), built with a clean, scalable, and modern architecture.

## 🚀 Technology Stack

*   **Backend:** .NET 10 (C#), ASP.NET Core Web API
*   **Database:** SQLite with Entity Framework Core 10
*   **Validation:** FluentValidation (v12)
*   **Frontend:** Angular 22 (Vite + esbuild), TypeScript
*   **Testing:** xUnit (v3)

## 🏗️ Architecture & Technical Decisions (Tradeoffs)

The project follows **Clean Architecture** principles, dividing the code into layers with unidirectional dependencies (`Domain <- Application <- Infrastructure <- Api`). This ensures that the core business logic (Domain) is independent of frameworks, databases, and user interfaces.

### 1. Domain Layer
*   **Entities:** `Account` and `Transaction`. The `Account` is the Aggregate Root. Balance modifications can only occur through domain methods (`Deposit`, `Withdraw`, `Transfer`).
*   **Value Objects:** The `Money` object was implemented to avoid "primitive obsession" (using raw `decimal` values) and to centralize rounding and currency validation rules.
*   **Domain Exceptions:** `InsufficientFundsException`, `InvalidTransactionException`. Business rules fail by throwing specific exceptions rather than returning boolean flags.

### 2. Application Layer
*   **Use Cases:** `AccountService` orchestrates operations. It has no knowledge of how data is persisted; it only interacts with the `IAccountRepository` interface.
*   **DTOs:** Immutable `record` types are used to transfer data, ensuring that domain entities are never directly exposed to the API or modified via JSON payloads.

### 3. Infrastructure Layer
*   **EF Core + SQLite:** SQLite was chosen over EF InMemory because it supports real relational transactions and persistence, which is crucial for testing the atomicity of transfers.
*   **Concurrency (Tradeoff):** Initially, `RowVersion` (optimistic concurrency) was considered, but SQLite does not natively support it for `byte[]`. Given the requirement for a *Single-user* environment, it was omitted to avoid over-engineering, relying instead on atomic `SaveChangesAsync()` calls.
*   **Guid Generation (Tradeoff):** `.ValueGeneratedNever()` was configured in EF Core for primary keys. Since Guids are generated in the client (Domain), this prevents EF Core from mistakenly attempting an `UPDATE` instead of an `INSERT` when saving new transactions.

### 4. API Layer
*   **Validation:** Implemented using FluentValidation 12. *Note:* The legacy `FluentValidation.AspNetCore` package is deprecated. A global **Action Filter** (`IAsyncActionFilter`) was implemented to validate DTOs, keeping the controllers clean and avoiding obsolete dependencies.
*   **Error Handling:** A global `ExceptionHandlingMiddleware` intercepts exceptions and maps them to standard HTTP responses (RFC 7807 ProblemDetails). Mappings: `NotFoundException` -> 404, `DomainException` -> 400, `InsufficientFundsException` -> 409 Conflict.
*   **Security:** HTTPS is strictly enforced in the local environment.

---

## 🛠️ How to Run Locally

### Prerequisites
*   .NET 10 SDK
*   Node.js (v20 or higher)

### 1. Backend (API)
1. Open the `ATMApplication.sln` solution in Visual Studio.
2. Ensure `ATM.Api` is set as the startup project and press **F5**.
3. The API will run on `https://localhost:7225`. The SQLite database (`atm.db`) is auto-created on the first run with 2 seed accounts.

### 2. Frontend (Angular)
1. Open a terminal and navigate to the `ATMFE` folder.
2. Run `npm install` (if not already installed) and then `npm start`.
3. Open your browser at `https://localhost:4200` (Accept the self-signed certificate warning).

---

## 🧪 Testing
The project includes unit tests for the Domain layer using xUnit.
To run them:
*   Via CLI: `dotnet test`
*   Via Visual Studio: Open the Test Explorer and click "Run All".