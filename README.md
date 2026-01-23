# OrderScheduler

OrderScheduler is a .NET 6 solution for scheduling and processing orders.

## Projects

- `OrderScheduler` - Application/host project.
- `OrderScheduler.Domain` - Domain model and business rules.
- `OrderSchduler.Application` - Application layer (use cases, services).
- `OrderScheduler.Infrastructure` - Infrastructure concerns (IO, persistence, integrations).

## Prerequisites

- .NET SDK 6.x

## Build

From the repository root:

```powershell
dotnet build
```

## Run

If `OrderScheduler` is the runnable project:

```powershell
dotnet run --project .\OrderScheduler\OrderScheduler.csproj
```

## Test

```powershell
dotnet test
```
