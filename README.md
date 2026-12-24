# dotnet-projects

C# / .NET (8 and 10) practice projects and small APIs, from fundamentals up to an EF Core web API.

| Folder | What's in it |
|---|---|
| `PracticeSession/` | Fundamentals recap: classes, encapsulation, collections, switch/pattern matching, exceptions (bank account, gradebook, inventory, log analyzer, traffic controller, cloud billing engine) |
| `PracticeTwo/` | Abstract classes and static classes: `BankAccount` hierarchy, `CurrencyConverter` |
| `nov5/` | Constructors, object initializers, inheritance (`Shape`, `Vehicle` → `Car` / `Motorcycle` / `Truck`) |
| `Ex07/` | Exercise 7 scaffold |
| `revision/` | Revision session: classes and encapsulation (`Student`), an abstract `Membership` base class with `BasicMembership` / `PremiumMembership`, and an `IMembershipReport` interface implemented by `MembershipReport`; plus loop, array and input-parsing warm-ups |
| `practice/` | Learning log toward backend work: validated constructors, polymorphism, a shopping cart, generics and LINQ reports, a wallet service with transfers, async aggregation with `Task.WhenAll`, and `IDisposable` / `using` resource cleanup |
| `ServerApi/` | First minimal API: `MapGet` / `MapPost` routes |
| `EquiBillApi/` | Property and utility-bill splitting API: ASP.NET Core controllers, DTOs, EF Core + SQLite (buildings, units, tenants, utility bills, invoices) |
| `BlazorSample/` | Blazor Server starter app with interactive server rendering |
| `Ecommerce/` | Product catalogue API as a small solution (`Ecommerce.slnx`): `src/EcommerceApi` is a minimal API with async CRUD endpoints, validation, filters, an `IProductService` backed by EF Core + SQLite (with an in-memory version for tests), problem details, CORS, Scalar API docs and request-timing middleware; `tests/EcommerceApi.Tests` has xunit unit tests and `WebApplicationFactory` integration tests. GitHub Actions builds and tests it whenever it changes |

## Running a project

```bash
cd <ProjectFolder>
dotnet run
```

For the APIs, Swagger is available at `/swagger` in development.

For EquiBillApi, create the database first:

```bash
cd EquiBillApi
dotnet ef database update
```

For the Ecommerce solution, run the tests from its folder:

```bash
cd Ecommerce
dotnet test
```
