# Netflix Clone Shared

A small shared library for services in the "netflix-clone" solution.

Purpose
- Provide common building blocks: a Result model, CQRS/MediatR helpers, pipeline behaviors (idempotency, transaction), and centralized exception middleware.

Key features
- Integration helpers for MediatR and FluentValidation.
- Idempotency support via `IRequestIdempotencyStore` and `IdempotencyBehavior`.
- Transaction support via `IUnitOfWork` and `TransactionBehavior`.
- Standardized result types (`Result`, `Success`, `Failure`) for handlers.
- Central exception handling middleware: `ExceptionHandlingMiddleware`.

Prerequisites
- .NET 8 SDK
- MediatR, FluentValidation, and Microsoft.Extensions.* packages in the consuming project.

Quick usage
1. Register mediator and behaviors in your DI container:

```csharp
services.AddMediator(new AssemblyReference(typeof(SomeHandler).Assembly));
// or provide an appropriate assembly reference for your handlers
```

2. Provide an implementation of `IUnitOfWork` if you want `TransactionBehavior` to manage transactions (e.g. EF Core `DbContext` wrapper).

3. Provide an implementation of `IRequestIdempotencyStore` to enable idempotency behavior. An in-memory store is provided for development:

```csharp
services.AddIdempotenceRequest();
```

Notes and caveats
- `IUnitOfWork` is an interface only. Implement it in your project (with EF Core you may expose or control `IDbContextTransaction`). Consider `IAsyncDisposable` if your implementation holds disposable resources.
- `AssemblyReference` used in `AddMediator` must be available in the consuming project. Replace with `Assembly`/`Type` if you prefer a different approach.
- The project includes an in-memory idempotency store for convenience. Replace with a Redis or database-backed store for production scenarios.
- Review `Results/*` types and standardize error codes/messages across your services for consistent API responses.

Example registration (Program.cs)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediator(new AssemblyReference(typeof(Program).Assembly));
builder.Services.AddIdempotenceRequest();
// Register IUnitOfWork implementation here

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.Run();
```