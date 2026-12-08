# DeveloperStore Development Guidelines

This document describes how DeveloperStore is implemented.

This is a .NET 10 C# Web API project built under Clean Architecture rules, with SOLID principles, CQRS (without MediatR), and DDD concepts.

## Refactoring and Testing Rules

- A feature may refactor one architectural layer in isolation only when the specification
  explicitly excludes the other production layers. It must preserve the target layer's behavior
  and not require unrelated changes outside that scope.
- If a target layer has no test project, create `tests/DeveloperStore.{Layer}.Tests` and reference
  only the target layer and direct test dependencies.
- Infrastructure features and integration tests must use Testcontainers for external systems
  such as PostgreSQL, RabbitMQ and Redis. Mocks may supplement containers but must not replace
  database, migration or broker behavior.

## Active Technologies
- C# / .NET 10.0 + ASP.NET Core 10.0.15, EF Core 10.0.15, Npgsql EF Core 10.0.4, Keycloak 26.5.2, Redis Cache, RabbitMQ (001-domain-ddd-refactor)
- PostgreSQL 17, schema `public`; Keycloak usa schema `keycloak` (001-domain-ddd-refactor)

- C# / .NET 10.0 + ASP.NET Core 10.0.15, EF Core 10.0.15, Npgsql EF Core 10.0.4, Keycloak 26.5.2, Redis Cache, and RabbitMQ.

## Project Structure

```text
src/
 DeveloperStore.Application/
 DeveloperStore.Domain/
 DeveloperStore.Infra.Data/
 DeveloperStore.Infra.Messaging/
 DeveloperStore.Presentation.Api/
 DeveloperStore.Presentation.Endpoints/
tests/
 DeveloperStore.Application.Tests/
 DeveloperStore.Domain.Tests/
 DeveloperStore.Infra.Data.Tests/
```

## Layers Description

Following Clean Architecture and DDD guidelines, the layers below must obey these rules:

### DeveloperStore.Domain

The core layer in the solution. It concentrates Entities, Repository abstractions, Value Objects, Domain Services, Aggregates, Domain Errors, Domain Exceptions, and Shared resources to be used across all other layers.

This layer shall **never** depend on other layers or external libraries.

**Entities**

Entities represent parts of a bounded context that are defined by a unique identifier and lifecycle.

* Entity classes must not have public constructors.
* Entity properties must not have public setters (use `private set`).
* Entity classes must always be instantiated via a static Factory method (`Create`) that returns a `Result` or `Result<T>` object.
* Entity classes must always validate their own business rules and return `DomainErrors` through `Result.Failure`.
* Entities must be mapped to Entity Framework using Fluent Mapping in an independent configuration class inside the `DeveloperStore.Infra.Data` layer.

```csharp
// Example (Child Entity inside an Aggregate)
public sealed class OrderItem : Entity
{
    // For EF Core materialization
    private OrderItem() { }

    private OrderItem(Guid id, Guid productId, int quantity, decimal unitPrice)
    {
        Id = id;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public static Result<OrderItem> Create(Guid productId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            return Result.Failure<OrderItem>(DomainErrors.OrderItem.InvalidQuantity);
        }

        return new OrderItem(Guid.NewGuid(), productId, quantity, unitPrice);
    }
}
```

**Repository**

Repositories define contracts to persist and retrieve Aggregate Roots, remaining completely independent of database engines, drivers, or data access frameworks.

* Async methods must end with the `Async` suffix and accept a `CancellationToken`.

```csharp
// Example
public interface ICustomerRepository
{
    Task<Guid> AddAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}
```

**Value Objects**

Value Objects represent parts of a bounded context defined purely by their attributes, without a unique identity.

* Value Objects must be `records`.
* Value Objects must not have public constructors.
* Value Object properties must not have public setters.
* Value Objects must always be instantiated via a static Factory method (`Create`) that returns a `Result` or `Result<T>` object.
* Value Objects must always validate their own business rules and return `DomainErrors` through `Result.Failure`.
* Value Objects must be mapped to Entity Framework using Fluent Mapping (`ComplexProperty` or `OwnsOne`/`OwnsMany`) inside the owning Entity's mapping class.

```csharp
public sealed record Address
{
    // For EF Core materialization (if mapped via OwnsOne/OwnsMany)
    private Address() { }

    private Address(string city, string street, int number, string postCode, string? latitude, string? longitude)
    {
        City = city;
        Street = street;
        Number = number;
        PostCode = postCode;
        Latitude = latitude;
        Longitude = longitude;
    }

    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public int Number { get; private set; }
    public string PostCode { get; private set; } = null!;
    public string? Latitude { get; private set; }
    public string? Longitude { get; private set; }

    public static Result<Address> Create(
        string? city,
        string? street,
        int number,
        string? postCode,
        string? latitude = null,
        string? longitude = null)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return Result.Failure<Address>(DomainErrors.Address.CityRequired);
        }

        if (string.IsNullOrWhiteSpace(street))
        {
            return Result.Failure<Address>(DomainErrors.Address.StreetRequired);
        }

        if (string.IsNullOrWhiteSpace(postCode))
        {
            return Result.Failure<Address>(DomainErrors.Address.PostCodeRequired);
        }

        return new Address(city, street, number, postCode, latitude, longitude);
    }
}
```

**Domain Services**

Domain Services encapsulate domain business rules that span across multiple aggregates or require domain-level queries (such as uniqueness checks) that do not naturally belong to a single Entity or Value Object.

* All domain service implementations must adhere to SOLID and Clean Code principles.
* Only the contracts (interfaces) should be `public`; implementations must be `internal sealed`.

```csharp
// Contract example
public interface ICustomerService
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    bool IsEligibleAge(DateTime birthDate);
}

// Implementation example
internal sealed class CustomerService(ICustomerRepository repository) : ICustomerService
{
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetByNameAsync(name, cancellationToken);
        return customer is not null;
    }

    public bool IsEligibleAge(DateTime birthDate)
    {
        var age = DateTime.UtcNow.Year - birthDate.Year;
        if (birthDate.Date > DateTime.UtcNow.AddYears(-age)) age--;
        return age >= 18;
    }
}
```

**Aggregates**

Aggregates represent clusters of domain objects (Entities and Value Objects) treated as a single unit, responsible for protecting and validating their own invariant rules. Only Aggregate Roots can be directly queried or persisted via Repositories.

* Collection properties must be backed by private fields and exposed as `IReadOnlyCollection<T>` or `IReadOnlyList<T>` to prevent external mutation.

```csharp
// Example
public sealed class Customer : AggregateRoot
{
    private readonly List<ShippingAddress> _shippingAddresses = [];

    // For EF Core materialization
    private Customer() { }

    private Customer(Guid id, string name, DateTime birthDate)
    {
        Id = id;
        Name = name;
        BirthDate = birthDate;
    }

    public string Name { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }

    // Protects the internal collection from external mutations
    public IReadOnlyCollection<ShippingAddress> ShippingAddresses => _shippingAddresses.AsReadOnly();

    public static Result<Customer> Create(string name, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Customer>(DomainErrors.Customer.NameIsRequired);
        }

        return new Customer(Guid.NewGuid(), name, birthDate);
    }

    public Result AddNewShippingAddress(ShippingAddress newShippingAddress)
    {
        var alreadyExists = _shippingAddresses.Any(a =>
            a.City == newShippingAddress.City &&
            a.Street == newShippingAddress.Street &&
            a.Number == newShippingAddress.Number);

        if (alreadyExists)
        {
            return Result.Failure(DomainErrors.Customer.DuplicateAddress);
        }

        _shippingAddresses.Add(newShippingAddress);
        return Result.Success();
    }
}
```

**Domain Errors**

Domain Errors represent static classes grouping all expected business rule failures to be shared across the application via the Result pattern.

```csharp
// Example
public static class DomainErrors
{
    public static class Customer
    {
        public static readonly Error NameIsRequired = new("C001", "Customer name is required.");
        public static readonly Error DuplicateAddress = new("C002", "This shipping address already exists for the customer.");
    }

    public static class Address
    {
        public static readonly Error CityRequired = new("A001", "City is required.");
        public static readonly Error StreetRequired = new("A002", "Street is required.");
        public static readonly Error PostCodeRequired = new("A003", "Post code is required.");
    }

    public static class OrderItem
    {
        public static readonly Error InvalidQuantity = new("O001", "Quantity must be greater than zero.");
    }
}
```

**Shared**

Shared contains base abstractions (`Entity`, `AggregateRoot`, `Result`, `Error`, `PaginatedResult<T>`) responsible for supporting uniform communication across layers.

```csharp
public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
}

public class Result
{
    // Base Result implementation
}

public sealed class PaginatedResult<T> : Result
{
    // Paginated Result implementation
}
```

### DeveloperStore.Application

The orchestration layer of the solution. Under Clean Architecture, this layer sits directly above `DeveloperStore.Domain` and is responsible for coordinating application workflows, enforcing application-level security/orchestration, and translating external requests into domain actions. It contains **no business rules**—all domain invariants remain strictly encapsulated within the Domain layer.

This layer depends **only** on `DeveloperStore.Domain` and lightweight abstractions (such as `Microsoft.Extensions.Logging.Abstractions`, `Microsoft.Extensions.DependencyInjection.Abstractions`, and `Microsoft.EntityFrameworkCore` for read-only query projections). It must never reference `DeveloperStore.Infra.Data` or Presentation layers.

**CQRS & Protected Execution (`IApplicationSender` Without MediatR)**

Read and write operations are strictly separated into distinct execution paths without third-party mediator libraries, keeping stack traces clean, explicit, and strongly typed.

* **Protected Encapsulation:** Concrete `Command`, `Query`, and `Handler` implementations must remain `internal sealed` inside `DeveloperStore.Application` (with `InternalsVisibleTo` enabled only for `DeveloperStore.Application.Tests` and `DeveloperStore.Presentation.*` when mapping DTOs, or exposed strictly through factory interfaces). External layers execute use cases exclusively through the public `IApplicationSender` dispatcher abstraction—never instantiating or resolving handlers directly.
* **Commands** mutate state, interact with Domain Aggregates/Repositories, commit transactions via `IUnitOfWork`, and publish integration events.
* **Queries** are read-only operations that bypass Repositories and Domain Aggregates, projecting data directly into Response DTOs for optimal performance.

```csharp
// Public CQRS & Protected Sender Contracts
public interface ICommand<TResponse>;
public interface IQuery<TResponse>;

public interface IApplicationSender
{
    Task<Result<TResponse>> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);
    Task<Result<TResponse>> QueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);
}

// Internal Handler Contracts (Never exposed outside Application)
internal interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

internal interface IQueryHandler<in TQuery, TResponse> where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
```

**Use Cases (Commands & Queries)**

Each business use case is organized by feature slice (e.g., `Customers/Commands/CreateCustomer`, `Customers/Queries/GetCustomersPaged`) and implemented as `internal sealed` types.

* Handlers must orchestrate fetching entities, invoking domain factory/behavior methods, persisting changes, logging execution milestones, and dispatching events.
* Queries must map projected data into Response DTOs using the Response DTO's static `MapToResponse{Name}` method.

```csharp
// Internal Command & Handler Use Case Example
internal sealed record CreateCustomerCommand(string Name, DateTime BirthDate) : ICommand<Guid>;

internal sealed class CreateCustomerCommandHandler(
    ICustomerRepository customerRepository,
    ICustomerService customerService,
    IUnitOfWork unitOfWork,
    IEventBus eventBus,
    ILogger<CreateCustomerCommandHandler> logger) : ICommandHandler<CreateCustomerCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(CreateCustomerCommand command, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting customer creation for {CustomerName}", command.Name);

        if (await customerService.ExistsByNameAsync(command.Name, cancellationToken))
        {
            logger.LogWarning("Customer creation aborted: {CustomerName} already exists", command.Name);
            return Result.Failure<Guid>(DomainErrors.Customer.DuplicateName);
        }

        var customerResult = Customer.Create(command.Name, command.BirthDate);
        if (customerResult.IsFailure)
        {
            return Result.Failure<Guid>(customerResult.Error);
        }

        var customer = customerResult.Value;
        await customerRepository.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await eventBus.PublishAsync(
            new CustomerCreatedIntegrationEvent(customer.Id, customer.Name, DateTime.UtcNow),
            cancellationToken);

        logger.LogInformation("Customer {CustomerId} created successfully", customer.Id);
        return Result.Success(customer.Id);
    }
}
```

**Request and Response DTOs (Presentation Boundary)**

Request and Response DTOs are used exclusively by the `Presentation` layer as the external API contract, isolating internal Commands, Queries, and Domain models from HTTP/endpoint consumers.

* All Request and Response DTOs must be immutable `sealed record` types.
* **Request DTOs (Input Validation & Mapping):**
  * Input validation is mandatory **only** for checking expected data types/formats and required input fields (leaving domain business rules to the Domain layer).
  * Request DTOs must implement transformation methods named `MapToCommand{Name}` or `MapToQuery{Name}` to convert validated inputs into Application Commands/Queries.
* **Response DTOs (Output Mapping Only):**
  * Response DTOs require **no validation**—only transformation mapping.
  * Commands and Queries (or projections) must convert output data using static `MapToResponse{Name}` methods defined on the Response DTO.

```csharp
// Request DTO Example (Presentation Layer)
public sealed record CreateCustomerRequest(string? Name, DateTime? BirthDate)
{
    public Result Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return Result.Failure(new Error("REQ001", "Name is required."));

        if (!BirthDate.HasValue || BirthDate.Value == default)
            return Result.Failure(new Error("REQ002", "BirthDate is required and must be a valid date."));

        return Result.Success();
    }

    internal CreateCustomerCommand MapToCommandCreateCustomer() =>
        new(Name!.Trim(), BirthDate!.Value);
}

// Response DTO Example (Presentation / Application Boundary)
public sealed record CustomerSummaryResponse(Guid Id, string Name, DateTime BirthDate, int AddressCount)
{
    public static CustomerSummaryResponse MapToResponseCustomerSummary(Customer customer) =>
        new(customer.Id, customer.Name, customer.BirthDate, customer.ShippingAddresses.Count);
}
```

**Unit of Work (`IUnitOfWork`)**

Coordinates atomic persistence across one or more repository operations within a single database transaction.

* The interface is defined in `DeveloperStore.Application` and implemented in `DeveloperStore.Infra.Data` wrapping EF Core's `DbContext.SaveChangesAsync`.
* Repositories must **never** call `SaveChangesAsync` internally; transaction commits are exclusively controlled by Command Handlers via `IUnitOfWork`.

```csharp
// UnitOfWork contract
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

**Paginated Queries via `IApplicationDbContext` (No Repositories & Raw SQL Support)**

Read-heavy and paginated queries must bypass Repositories to avoid loading full Aggregate graphs into memory. Instead, Query Handlers depend on `IApplicationDbContext`—a read-oriented abstraction over EF Core's `DbContext` implemented in `DeveloperStore.Infra.Data`.

* Use `AsNoTracking()` for LINQ projections directly into Response DTOs.
* For complex reporting, performance-critical filters, or PostgreSQL-specific optimizations, `IApplicationDbContext` exposes `DatabaseFacade` and raw SQL query execution (`SqlQueryRaw<T>` / `FromSqlInterpolated`) directly mapped to unmapped DTO records.
* Paginated queries must always return `Result<PaginatedResult<TResponse>>`.

```csharp
// Application DbContext Abstraction
public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DatabaseFacade Database { get; }

    IQueryable<TResult> SqlQueryRaw<TResult>(string sql, params object[] parameters);
}

// Internal Paginated Query & Handler Example (LINQ Projection + Raw SQL Option)
internal sealed record GetCustomersPagedQuery(int PageNumber, int PageSize, string? NameFilter)
    : IQuery<PaginatedResult<CustomerSummaryResponse>>;

internal sealed class GetCustomersPagedQueryHandler(
    IApplicationDbContext dbContext,
    ILogger<GetCustomersPagedQueryHandler> logger)
    : IQueryHandler<GetCustomersPagedQuery, PaginatedResult<CustomerSummaryResponse>>
{
    public async Task<Result<PaginatedResult<CustomerSummaryResponse>>> HandleAsync(
        GetCustomersPagedQuery query,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Fetching paged customers. Page: {Page}, Size: {Size}", query.PageNumber, query.PageSize);

        var baseQuery = dbContext.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.NameFilter))
        {
            baseQuery = baseQuery.Where(c => EF.Functions.ILike(c.Name, $"%{query.NameFilter}%"));
        }

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .OrderBy(c => c.Name)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(c => new CustomerSummaryResponse(
                c.Id,
                c.Name,
                c.BirthDate,
                c.ShippingAddresses.Count))
            .ToListAsync(cancellationToken);

        var paginatedResult = PaginatedResult<CustomerSummaryResponse>.Create(
            items,
            totalCount,
            query.PageNumber,
            query.PageSize);

        return Result.Success(paginatedResult);
    }
}
```

```csharp
// Alternative Raw SQL Query Pattern using IApplicationDbContext (EF Core 8/10 unmapped types)
var rawResults = await dbContext
    .SqlQueryRaw<CustomerSummaryResponse>(
        """
        SELECT c."Id", c."Name", c."BirthDate", COUNT(sa."Id")::int AS "AddressCount"
        FROM "Customers" c
        LEFT JOIN "ShippingAddresses" sa ON sa."CustomerId" = c."Id"
        WHERE ({0} IS NULL OR c."Name" ILIKE '%' || {0} || '%')
        GROUP BY c."Id", c."Name", c."BirthDate"
        ORDER BY c."Name"
        LIMIT {1} OFFSET {2}
        """,
        query.NameFilter ?? (object)DBNull.Value,
        query.PageSize,
        (query.PageNumber - 1) * query.PageSize)
    .ToListAsync(cancellationToken);
```

**Event-Driven Architecture (EDA) & Event Publishing**

Side effects across bounded contexts or asynchronous workflows are decoupled using Event-Driven Architecture backed by RabbitMQ.

* Integration events are immutable `sealed record` contracts defined in `DeveloperStore.Application` (e.g., `Contracts/Events`).
* Handlers publish integration events through the `IEventBus` abstraction **only after** `IUnitOfWork.SaveChangesAsync` succeeds, guaranteeing state consistency before notifying external consumers.

```csharp
// Integration Event Contract & Event Bus Abstraction
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
}

public sealed record CustomerCreatedIntegrationEvent(
    Guid CustomerId,
    string Name,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
}

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent;
}
```

**Logging**

Structured logging is mandatory across all Command and Query handlers using `Microsoft.Extensions.Logging.ILogger<T>`.

* Always use structured message templates (`{PropertyName}`) instead of string interpolation (`$""`) to preserve log indexing and avoid unnecessary allocations.
* Never log sensitive PII, credentials, or tokens.
* Use `LogInformation` for key command milestones, `LogWarning` for expected business rule rejections, and `LogDebug` for query execution diagnostics.

### DeveloperStore.Infra.Data

The persistence and data access infrastructure layer of the solution. Under Clean Architecture, this layer implements the repository abstractions defined in `DeveloperStore.Domain` and the `IApplicationDbContext` and `IUnitOfWork` contracts defined in `DeveloperStore.Application`.

This layer depends on `DeveloperStore.Domain`, `DeveloperStore.Application`, and data access packages (`Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`). It must **never** be referenced directly by `Domain`, `Application`, or `Presentation.Endpoints`—only `Presentation.Api` references it at startup for Dependency Injection registration.

**DbContext (DeveloperStoreDbContext)**

The central Entity Framework Core database context targeting PostgreSQL via Npgsql.

* Must be declared as `internal` `sealed` `class` `DeveloperStoreDbContext`(`DbContextOptions<DeveloperStoreDbContext> options`) : `DbContext(options)`, `IApplicationDbContext`.
* Must automatically discover and apply all Fluent API configurations from the assembly via `modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeveloperStoreDbContext).Assembly)`.
* Implements ``IApplicationDbContext.SqlQueryRaw<TResult>`` delegating directly to `Database.SqlQueryRaw<TResult>(sql, parameters)` to support read-only raw SQL queries in `DeveloperStore.Application`.

```csharp
// DbContext Implementation Example
internal sealed class DeveloperStoreDbContext(DbContextOptions<DeveloperStoreDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();

    public IQueryable<TResult> SqlQueryRaw<TResult>(string sql, params object[] parameters) =>
        Database.SqlQueryRaw<TResult>(sql, parameters);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeveloperStoreDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
```

**Entity Configurations (Configurations/)**

All domain entities and value objects must be mapped exclusively via Fluent API inside `IEntityTypeConfiguration<T>` classes—never using Data Annotations inside `DeveloperStore.Domain`.

* Configuration classes must be `internal` `sealed` and named `{EntityName}Configuration.cs`.
* Private backing fields for collections (e.g., `_shippingAddresses`, `_items`) must be explicitly configured with `PropertyAccessMode.Field`.

Value Objects must be mapped using ComplexProperty (for single value objects) or OwnsOne/OwnsMany (for nullable or collection value objects).

```csharp
// Fluent Mapping Configuration Example
internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.BirthDate)
            .IsRequired();

        builder.HasMany(c => c.ShippingAddresses)
            .WithOne()
            .HasForeignKey("CustomerId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(Customer.ShippingAddresses))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
```

**Repositories (Repositories/)**

Concrete implementations of Domain repository interfaces.

* Aggregate Root Rule (DDD): Repositories must exist only for Aggregate Roots (e.g., `CartsRepository`, `ProductsRepository`, `CustomersRepository`). Child entities (such as `CartItems`) must never have standalone repositories; they are persisted and loaded through their parent Aggregate Root.
* Implementations must be `internal` `sealed`, use singular naming (`{AggregateName}Repository.cs`), and accept `DeveloperStoreDbContext` via primary constructor.
* Repositories must never call `SaveChangesAsync()` internally.
* Repositories must never implement business or orquestration rules.
```csharp
// Repository Implementation Example
internal sealed class CustomerRepository(DeveloperStoreDbContext dbContext) : ICustomerRepository
{
    public async Task<Guid> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
        return customer.Id;
    }

    public async Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await dbContext.Customers
            .Include(c => c.ShippingAddresses)
            .FirstOrDefaultAsync(c => c.Name == name, cancellationToken);
    }
}
```

**Unit of Work (UnitOfWork.cs)**

Commits all tracked changes across repositories in a single atomic transaction.
* Must be implemented as `internal` `sealed` `class` `UnitOfWork`(`DeveloperStoreDbContext dbContext`) : `IUnitOfWork`

```csharp
// UnitOfWork Implementation
internal sealed class UnitOfWork(DeveloperStoreDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
```

**Migrations (Migrations/)**

EF Core schema migrations targeting PostgreSQL.

* Must be generated and maintained exclusively inside `DeveloperStore.Infra.Data/Migrations` using `DeveloperStore.Presentation.Api` as the startup project.
* Never edit generated migration designer files manually.

**Dependency Injection (DependencyInjection.cs)**

Exposes a single public static extension method AddInfraData to register all persistence services while keeping every implementation class internal.

```csharp
// Dependency Injection Registration Example
public static class DependencyInjection
{
    public static IServiceCollection AddInfraData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<DeveloperStoreDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly(typeof(DeveloperStoreDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<DeveloperStoreDbContext>());

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register Aggregate Root repositories
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartRepository, CartRepository>();

        return services;
    }
}
```

### DeveloperStore.Infra.Messaging

The Event-Driven Architecture (EDA) messaging infrastructure layer of the solution. Under Clean Architecture, this layer implements the `IEventBus` abstraction defined in `DeveloperStore.Application`, isolating RabbitMQ connection management, topology declaration (exchanges, queues, bindings), message serialization, and background event consumption from the rest of the application.

This layer depends **only** on `DeveloperStore.Application` (for `IEventBus`, `IIntegrationEvent`, and `IApplicationSender` when dispatching consumed events into use cases) and `RabbitMQ.Client` (v7+ async API). It must **never** be referenced by `Domain`, `Application`, or `Presentation.Endpoints`—only `Presentation.Api` references it at startup for Dependency Injection registration.

**Folder & File Structure**

```text
DeveloperStore.Infra.Messaging/
 Configuration/
  RabbitMqSettings.cs
 Connection/
  IRabbitMqConnectionManager.cs
  RabbitMqConnectionManager.cs
 Consumers/
  IntegrationEventConsumerBackgroundService.cs
 Publishers/
  RabbitMqEventBus.cs
 DependencyInjection.cs
```

 **Configuration (Configuration/RabbitMqSettings.cs)**

Strongly-typed configuration bound via `IOptions<RabbitMqSettings>` from `appsettings.json` ("RabbitMq" section).
* Must be implemented as `internal` `sealed` `class` `RabbitMqSettings` with init properties and required modifiers for mandatory connection fields.

```csharp
// RabbitMQ Settings Example
internal sealed class RabbitMqSettings
{
    public const string SectionName = "RabbitMq";

    public required string HostName { get; init; }
    public int Port { get; init; } = 5672;
    public required string UserName { get; init; }
    public required string Password { get; init; }
    public string VirtualHost { get; init; } = "/";
    public string ExchangeName { get; init; } = "developerstore.events";
}
```

**Connection Management (Connection/)**

Manages a single shared, thread-safe, resilient RabbitMQ `IConnection` across the application lifecycle (implementing `IAsyncDisposable`), avoiding expensive TCP connection churn per published message.
* Must be registered as a Singleton in DI.
* Channels (`IChannel`) must be created per publish operation (or pooled) and properly disposed after confirmation.

```csharp
// Connection Manager Contract & Implementation Example
internal interface IRabbitMqConnectionManager : IAsyncDisposable
{
    Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default);
}

internal sealed class RabbitMqConnectionManager(IOptions<RabbitMqSettings> options)
    : IRabbitMqConnectionManager
{
    private readonly RabbitMqSettings _settings = options.Value;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    private IConnection? _connection;

    public async Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        if (_connection is { IsOpen: true })
        {
            return await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
        }

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is not { IsOpen: true })
            {
                var factory = new ConnectionFactory
                {
                    HostName = _settings.HostName,
                    Port = _settings.Port,
                    UserName = _settings.UserName,
                    Password = _settings.Password,
                    VirtualHost = _settings.VirtualHost
                };

                _connection = await factory.CreateConnectionAsync(cancellationToken);
            }

            return await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        _connectionLock.Dispose();
    }
}
```

**Event Publisher (Publishers/RabbitMqEventBus.cs)**

Implements `IEventBus` using a Topic Exchange (`ExchangeType.Topic`) with durable exchanges and persistent messages (`DeliveryModes.Persistent`).
* Must be `internal sealed class RabbitMqEventBus.`
* Routing keys must be derived consistently from the event contract name in kebab-case or dot-notation (e.g., CustomerCreatedIntegrationEvent $\rightarrow$ customer.created).
* Messages must include metadata headers (`MessageId = @event.EventId`, `Timestamp`, `Type = typeof(TEvent).Name`, `ContentType = "application/json"`) to guarantee idempotency and traceability on consumers.

```csharp
// EventBus Publisher Implementation Example
internal sealed class RabbitMqEventBus(
    IRabbitMqConnectionManager connectionManager,
    IOptions<RabbitMqSettings> options,
    ILogger<RabbitMqEventBus> logger) : IEventBus
{
    private readonly RabbitMqSettings _settings = options.Value;

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent
    {
        await using var channel = await connectionManager.CreateChannelAsync(cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        var routingKey = ResolveRoutingKey(typeof(TEvent).Name);
        var body = JsonSerializer.SerializeToUtf8Bytes(@event);

        var properties = new BasicProperties
        {
            MessageId = @event.EventId.ToString(),
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            Timestamp = new AmqpTimestamp(new DateTimeOffset(@event.OccurredOnUtc).ToUnixTimeSeconds()),
            Type = typeof(TEvent).Name
        };

        await channel.BasicPublishAsync(
            exchange: _settings.ExchangeName,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "Published integration event {EventType} ({EventId}) to exchange {Exchange} with routing key {RoutingKey}",
            typeof(TEvent).Name,
            @event.EventId,
            _settings.ExchangeName,
            routingKey);
    }

    private static string ResolveRoutingKey(string eventTypeName) =>
        eventTypeName
            .Replace("IntegrationEvent", string.Empty)
            .ToLowerInvariant();
}
```

**Event Consumers (Consumers/)**

When the service needs to react to external or asynchronous integration events, consumers must be implemented as internal sealed BackgroundService workers.
* Consumers must never contain business logic or directly access `DeveloperStoreDbContext`. Instead, they create an `IServiceScope`, map the incoming event payload into an internal Application `ICommand<TResponse>`, and dispatch it via `IApplicationSender`.
* Explicit acknowledgments (`BasicAckAsync` on success, `BasicNackAsync` with Dead-Letter Exchange routing on failure) are mandatory to prevent message loss.

**Dependency Injection (DependencyInjection.cs)**

Exposes a single public static extension method `AddInfraMessaging` to register RabbitMQ `settings`, `connection management`, `IEventBus`, and hosted consumers while keeping all implementation classes internal.

```csharp
// Dependency Injection Registration Example
public static class DependencyInjection
{
    public static IServiceCollection AddInfraMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<RabbitMqSettings>()
            .Bind(configuration.GetSection(RabbitMqSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IRabbitMqConnectionManager, RabbitMqConnectionManager>();
        services.AddScoped<IEventBus, RabbitMqEventBus>();

        return services;
    }
}
```
