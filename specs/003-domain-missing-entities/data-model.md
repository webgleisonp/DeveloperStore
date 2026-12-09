# Modelo de Dados de Domínio: Entidades Ausentes

**Branch**: `003-domain-missing-entities` | **Data**: 2026-12-09

## 1. Enumerações (Enums)

### `OrderStatus`
- `Open`
- `PaymentProcessing`
- `AwaitingPayment`
- `Paid`
- `Shipping`
- `Completed`
- `Canceled`

### `PaymentMethod`
- `CreditCard`
- `Pix`
- `Boleto`

### `PaymentStatus`
- `Processing`
- `AwaitingPayment`
- `Approved`
- `Refused`
- `Refunded`

### `ShippingStatus`
- `Preparing`
- `Shipped`
- `DeliveryAttemptFailed`
- `Delivered`
- `Returned`
- `Lost`

---

## 2. Agregados e Entidades

### 2.1 `Customer` (`AggregateRoot`)
- **Atributos**:
  - `Guid KeycloakUserId` (obrigatório, `!= Guid.Empty`)
  - `Name Name` (Value Object reutilizado, obrigatório)
  - `string Email` (obrigatório, formato básico válido)
  - `string? Phone` (opcional; ou derivado do contato principal)
  - `IReadOnlyCollection<CustomerAddress> Addresses` (backing field `_addresses`)
  - `IReadOnlyCollection<CustomerContact> Contacts` (backing field `_contacts`)
  - `bool IsDeleted` (auxiliar de domínio baseado em estado lógico ou propriedade/método de verificação)
- **Invariantes e Comportamentos**:
  - `Create(Guid keycloakUserId, Name? name, string? email, string? phone = null)` → valida `keycloakUserId != Guid.Empty`, `name != null`, `email` não vazio e formato válido.
  - `AddAddress(CustomerAddress? address)` → se `address.IsPrincipal`, desmarca o endereço principal ativo anterior atomicamente; se for o primeiro endereço ativo, pode marcá-lo como principal.
  - `SetPrincipalAddress(Guid addressId)` → localiza endereço ativo; se não encontrado, retorna falha; desmarca o anterior e marca o alvo como principal.
  - `RemoveAddress(Guid addressId)` → impede exclusão lógica do único endereço principal ativo enquanto houver endereços ativos ou sem promover outro antes.
  - `AddContact(CustomerContact? contact)` → mesma regra de principalidade única entre contatos ativos.
  - `SetPrincipalContact(Guid contactId)` → localiza contato ativo e promove a principal desmarcando o anterior.
  - `RemoveContact(Guid contactId)` → impede exclusão lógica do único contato principal ativo.
  - `CanDelete(bool hasActiveOrders)` / `EnsureCanDelete(bool hasActiveOrders)` → retorna falha (`DomainErrors.Customer.HasActiveOrders`) se `hasActiveOrders == true`.

### 2.2 `CustomerAddress` (`Entity`)
- **Atributos**:
  - `Guid CustomerId`
  - `Address Address` (Value Object reutilizado, obrigatório)
  - `bool IsPrincipal`
  - `bool IsActive` (ou controle interno para distinguir ativo/removido logicamente no agregado)
- **Invariantes**:
  - `Create(Address? address, bool isPrincipal = false)` → valida `address != null`.
  - Métodos `internal` para `AttachTo(Customer)`, `MarkAsPrincipal()`, `UnmarkPrincipal()`, `Deactivate()`.

### 2.3 `CustomerContact` (`Entity`)
- **Atributos**:
  - `Guid CustomerId`
  - `string Email` (obrigatório, formato válido)
  - `string Phone` (obrigatório, não vazio)
  - `bool IsPrincipal`
  - `bool IsActive`
- **Invariantes**:
  - `Create(string? email, string? phone, bool isPrincipal = false)` → valida `email` e `phone`.
  - Métodos `internal` para `AttachTo(Customer)`, `MarkAsPrincipal()`, `UnmarkPrincipal()`, `Deactivate()`.

### 2.4 `Order` (`AggregateRoot`)
- **Atributos**:
  - `Guid CustomerId` (obrigatório, `!= Guid.Empty`)
  - `Guid CartId` (obrigatório, `!= Guid.Empty`)
  - `Address ShippingAddress` (snapshot imutável do Value Object `Address`, obrigatório)
  - `decimal TotalAmount` (calculado pela soma de `Quantity * UnitPrice` dos itens, `> 0`)
  - `OrderStatus Status` (inicia em `OrderStatus.Open`)
  - `IReadOnlyCollection<OrderItem> OrderItems` (backing field `_orderItems`)
- **Invariantes e Transições de Estado**:
  - `Create(Guid customerId, Guid cartId, Address? shippingAddress, IEnumerable<OrderItem>? items)` → valida `customerId != Guid.Empty`, `cartId != Guid.Empty`, `shippingAddress != null`, `items != null` e ao menos 1 item válido; calcula `TotalAmount`.
  - Itens e `ShippingAddress` são imutáveis após a criação.
  - `StartPaymentProcessing()`: permitido apenas em `Open` ou `AwaitingPayment` → transita para `PaymentProcessing`.
  - `MarkAwaitingPayment()`: permitido apenas em `PaymentProcessing` → transita para `AwaitingPayment`.
  - `RevertToOpenFromPaymentFailure()`: permitido apenas em `PaymentProcessing` → transita para `Open`.
  - `MarkAsPaid()`: permitido apenas em `PaymentProcessing` ou `AwaitingPayment` → transita para `Paid`.
  - `StartShipping()`: permitido apenas em `Paid` → transita para `Shipping`.
  - `Complete()`: permitido apenas em `Shipping` → transita para `Completed`.
  - `Cancel()`: permitido apenas em `Open` ou `AwaitingPayment` → transita para `Canceled` (bloqueado em `PaymentProcessing`, `Paid`, `Shipping`, `Completed`, `Canceled`).

### 2.5 `OrderItem` (`Entity`)
- **Atributos**:
  - `Guid OrderId`
  - `Guid ProductId` (obrigatório, `!= Guid.Empty`)
  - `int Quantity` (`> 0`)
  - `decimal UnitPrice` (`> 0`, congelado na criação)
  - `decimal TotalPrice` (`Quantity * UnitPrice`)
- **Invariantes**:
  - `Create(Guid productId, int quantity, decimal unitPrice)` → valida `productId != Guid.Empty`, `quantity > 0`, `unitPrice > 0`.

### 2.6 `Payment` (`AggregateRoot`)
- **Atributos**:
  - `Guid OrderId` (obrigatório, `!= Guid.Empty`)
  - `string IdempotencyKey` (obrigatório, não vazio)
  - `PaymentMethod Method` (`CreditCard`, `Pix`, `Boleto`)
  - `decimal Amount` (`> 0`)
  - `PaymentStatus Status` (inicia em `PaymentStatus.Processing`)
  - `string? GatewayTransactionId`
  - `string? FailureReason`
- **Invariantes e Transições de Estado**:
  - `Create(Guid orderId, string? idempotencyKey, PaymentMethod method, decimal amount)` → valida `orderId != Guid.Empty`, `idempotencyKey` não vazio, `Enum.IsDefined(method)`, `amount > 0`.
  - `MarkAwaitingPayment(string? gatewayTransactionId = null)`: permitido apenas em `Processing` → transita para `AwaitingPayment`.
  - `Approve(string? gatewayTransactionId)`: permitido apenas em `Processing` ou `AwaitingPayment`; exige `gatewayTransactionId` não vazio → transita para `Approved`.
  - `Refuse(string? failureReason)`: permitido apenas em `Processing` ou `AwaitingPayment`; exige `failureReason` não vazio → transita para `Refused`.
  - `Refund()`: permitido apenas em `Approved` → transita para `Refunded`.

### 2.7 `Shipping` (`AggregateRoot`)
- **Atributos**:
  - `Guid OrderId` (obrigatório, `!= Guid.Empty`)
  - `string? Carrier`
  - `string? TrackingCode`
  - `ShippingStatus Status` (inicia em `ShippingStatus.Preparing`)
  - `DateTimeOffset? ShippedAt`
  - `DateTimeOffset? DeliveredAt`
- **Invariantes e Transições de Estado**:
  - `Create(Guid orderId)` → valida `orderId != Guid.Empty`, inicia em `Preparing`.
  - `Dispatch(string? carrier, string? trackingCode, DateTimeOffset shippedAt)`: permitido apenas em `Preparing`; exige `carrier` e `trackingCode` não vazios e `shippedAt != default` → transita para `Shipped`.
  - `MarkDeliveryAttemptFailed()`: permitido apenas em `Shipped` ou `DeliveryAttemptFailed` → transita para `DeliveryAttemptFailed`.
  - `MarkDelivered(DateTimeOffset deliveredAt)`: permitido apenas em `Shipped` ou `DeliveryAttemptFailed`; exige `deliveredAt != default` → transita para `Delivered`.
  - `MarkReturned()`: permitido apenas em `Shipped` ou `DeliveryAttemptFailed` → transita para `Returned`.
  - `MarkLost()`: permitido apenas em `Shipped` ou `DeliveryAttemptFailed` → transita para `Lost`.
