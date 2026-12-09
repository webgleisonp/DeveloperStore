# Pesquisa Técnica: Entidades Ausentes na Camada de Domínio

**Branch**: `003-domain-missing-entities` | **Data**: 2026-12-09

## Decisões Arquiteturais e de Modelagem

### 1. Fronteiras de Agregados-Raiz e Entidades-Filhas

- **Decisão**: Modelar `Customer`, `Order`, `Payment` e `Shipping` como agregados-raiz (`AggregateRoot`) e `CustomerAddress`, `CustomerContact` e `OrderItem` como entidades-filhas (`Entity`).
- **Justificativa**:
  - `Customer` protege a invariante de principalidade (`is_principal`) entre seus múltiplos endereços e contatos, além das regras de exclusão lógica.
  - `Order` protege a atomicidade dos `OrderItem`s, o congelamento de preço unitário, o snapshot de endereço de entrega e as transições do ciclo de vida.
  - `Payment` é agregado-raiz próprio (`1:N` com `Order`) para suportar múltiplas tentativas de pagamento com `idempotency_key` única sem carregar nem mutar o agregado `Order` em cada tentativa recusada.
  - `Shipping` é agregado-raiz próprio (`1:N` com `Order`) para suportar histórico de envios e criação de envio de reposição após `RETURNED` ou `LOST`.
- **Alternativas consideradas**:
  - Incluir `Payment` e `Shipping` como entidades-filhas dentro de `Order`: rejeitado porque acoplaria o ciclo de vida de transações de pagamento (com múltiplas tentativas/retentativas) e eventos logísticos de envio ao mesmo limite transacional do agregado `Order`, violando a granularidade recomendada no `AGENTS.md` e no modelo de dados da API.

### 2. Reutilização de Value Objects Existentes (`Name` e `Address`)

- **Decisão**: Reutilizar `Name` (em `Customer`) e `Address` (em `CustomerAddress` e como snapshot imutável em `Order`).
- **Justificativa**: Ambos já existem em `DeveloperStore.Domain/ValueObjects`, seguem o padrão `sealed record` com construtor privado e `Create(...)` retornando `Result<T>`, e evitam duplicação de regras de validação.
- **Alternativas consideradas**:
  - Criar um `ShippingSnapshot` separado com campo `State`: rejeitado na clarificação Q2 para manter consistência e reutilização no domínio atual.

### 3. Regra de Exclusão de `Customer` com Pedidos Ativos

- **Decisão**: O agregado `Customer` expõe validação comportamental explícita (`SoftDelete(bool hasActiveOrders)` ou `CanDelete(bool hasActiveOrders)`) que rejeita a exclusão quando `hasActiveOrders == true`, complementada opcionalmente por um Domain Service (`ICustomerService` com implementação `internal sealed`) que consulta `IOrderRepository`.
- **Justificativa**: Preserva o princípio DDD de que agregados não referenciam repositórios diretamente, mantendo a regra de negócio testável no agregado e a orquestração de consulta cross-aggregate encapsulada em Domain Service conforme `AGENTS.md`.
- **Alternativas consideradas**:
  - Validar apenas na camada `Application`: rejeitado na clarificação Q3 por enfraquecer a expressividade das regras no domínio.

### 4. Snapshot de Endereço e Imutabilidade de Itens em `Order`

- **Decisão**: `Order.Create(...)` recebe `customerId`, `cartId`, `Address shippingAddress` e a lista inicial de itens (`OrderItem` ou dados validados), calcula `TotalAmount` a partir dos itens (`sum(quantity * unitPrice)`), inicia em `OrderStatus.Open`, armazena o `Address` como snapshot imutável e não expõe métodos públicos para adicionar, remover ou editar itens ou o endereço após a criação.
- **Justificativa**: Atende diretamente à regra de negócio de imutabilidade pós-checkout e ao Princípio VI da Constituição.

### 5. Auditoria e Exclusão Lógica (`Entity`)

- **Decisão**: Todas as novas entidades herdam de `AggregateRoot` (que herda de `Entity`) ou `Entity`, recebendo automaticamente `Id`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `DeletedAt`, `DeletedBy` sem atribuí-los no domínio (exceto eventual marcação lógica controlada quando aplicável, mantendo preenchimento de timestamps/atores na infraestrutura).
- **Justificativa**: Alinhado à decisão já estabelecida na feature `002-domain-only-refactor` e ao `AGENTS.md`.

### 6. Contratos de Repositório e Domain Errors

- **Decisão**: Definir `ICustomerRepository`, `IOrderRepository`, `IPaymentRepository` e `IShippingRepository` em `DeveloperStore.Domain/Abstractions/Repositories`, com métodos assíncronos terminados em `Async` e aceitando `CancellationToken`. Agrupar novos erros em `DomainErrors` (`Customer`, `CustomerAddress`, `CustomerContact`, `Order`, `OrderItem`, `Payment`, `Shipping`).
- **Justificativa**: Segue estritamente o padrão já adotado em `ICartRepository`, `IProductRepository` e `DomainErrors.cs`.
