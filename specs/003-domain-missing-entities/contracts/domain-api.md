# Contratos da Camada de Domínio (`DeveloperStore.Domain`)

**Branch**: `003-domain-missing-entities` | **Data**: 2026-12-09

## 1. Contratos de Repositório (`Abstractions/Repositories/`)

Todos os métodos assíncronos utilizam o sufixo `Async` e aceitam `CancellationToken`. Apenas agregados-raiz possuem repositórios.

- **`ICustomerRepository`**:
  - `Task AddAsync(Customer customer, CancellationToken cancellationToken = default);`
  - `Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);`
  - `Task<Customer?> GetByKeycloakUserIdAsync(Guid keycloakUserId, CancellationToken cancellationToken = default);`
  - `Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);`

- **`IOrderRepository`**:
  - `Task AddAsync(Order order, CancellationToken cancellationToken = default);`
  - `Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);`
  - `Task<Order?> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default);`
  - `Task<IReadOnlyCollection<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);`
  - `Task<bool> HasActiveOrdersByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);`
  - `Task UpdateAsync(Order order, CancellationToken cancellationToken = default);`

- **`IPaymentRepository`**:
  - `Task AddAsync(Payment payment, CancellationToken cancellationToken = default);`
  - `Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);`
  - `Task<Payment?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);`
  - `Task<IReadOnlyCollection<Payment>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);`
  - `Task UpdateAsync(Payment payment, CancellationToken cancellationToken = default);`

- **`IShippingRepository`**:
  - `Task AddAsync(Shipping shipping, CancellationToken cancellationToken = default);`
  - `Task<Shipping?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);`
  - `Task<IReadOnlyCollection<Shipping>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);`
  - `Task UpdateAsync(Shipping shipping, CancellationToken cancellationToken = default);`

## 2. Contrato de Domain Service (`Abstractions/Services/` ou `Services/`)

- **`ICustomerService`** (interface `public`, implementação `internal sealed` usando `ICustomerRepository` e `IOrderRepository`):
  - `Task<bool> ExistsByKeycloakUserIdAsync(Guid keycloakUserId, CancellationToken cancellationToken = default);`
  - `Task<Result> EnsureCanDeleteAsync(Customer customer, CancellationToken cancellationToken = default);`

## 3. Erros de Domínio (`Errors/DomainErrors.cs`)

Novas classes estáticas aninhadas em `DomainErrors`:
- `DomainErrors.Customer`: `KeycloakUserIdRequired`, `NameRequired`, `EmailRequired`, `EmailInvalid`, `AddressRequired`, `AddressNotFound`, `CannotRemovePrincipalAddress`, `ContactRequired`, `ContactNotFound`, `CannotRemovePrincipalContact`, `HasActiveOrders`.
- `DomainErrors.CustomerAddress`: `AddressRequired`.
- `DomainErrors.CustomerContact`: `EmailRequired`, `EmailInvalid`, `PhoneRequired`.
- `DomainErrors.Order`: `CustomerIdRequired`, `CartIdRequired`, `ShippingAddressRequired`, `ItemsRequired`, `InvalidStatusTransition`, `CannotCancelOrder`.
- `DomainErrors.OrderItem`: `ProductIdRequired`, `QuantityInvalid`, `UnitPriceInvalid`.
- `DomainErrors.Payment`: `OrderIdRequired`, `IdempotencyKeyRequired`, `MethodInvalid`, `AmountInvalid`, `GatewayTransactionIdRequired`, `FailureReasonRequired`, `InvalidStatusTransition`.
- `DomainErrors.Shipping`: `OrderIdRequired`, `CarrierRequired`, `TrackingCodeRequired`, `ShippedAtRequired`, `DeliveredAtRequired`, `InvalidStatusTransition`.
