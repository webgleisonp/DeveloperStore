# Tarefas: Entidades Ausentes na Camada de Domínio

**Entrada**: Documentos de design em `/specs/003-domain-missing-entities/`  
**Pré-requisitos**: `plan.md` (obrigatório), `spec.md` (obrigatório), `research.md`, `data-model.md`, `contracts/domain-api.md`, `quickstart.md`

**Testes**: Incluídos por se tratar de funcionalidade de domínio com critério explícito de validação unitária isolada em `tests/DeveloperStore.Domain.Tests`.

**Organização**: As tarefas estão agrupadas por história de usuário para permitir implementação e testes independentes de cada incremento.

## Formato: `- [ ] [ID] [P?] [Story?] Descrição com caminho do arquivo`

- **[P]**: Pode ser executado em paralelo (arquivos diferentes, sem dependência de tarefas incompletas)
- **[Story]**: História de usuário correspondente (`US1`, `US2`, `US3`, `US4`, `US5`)
- Caminhos exatos de arquivo incluídos em todas as descrições

---

## Fase 1: Setup (Estrutura e Verificação Inicial)

**Propósito**: Confirmar integridade do projeto de Domínio e do projeto de testes antes das alterações

- [X] T001 Verificar compilação e testes atuais de base em `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj` e `tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj`
- [X] T002 [P] Garantir visibilidade de tipos `internal` do domínio para o projeto de testes (`InternalsVisibleTo` para `DeveloperStore.Domain.Tests`) em `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj`

---

## Fase 2: Fundacional (Pré-requisitos Bloqueantes)

**Propósito**: Criar enumerações e erros de domínio compartilhados antes da implementação das histórias de usuário

**⚠️ CRÍTICO**: Nenhuma implementação de história de usuário deve iniciar antes da conclusão desta fase

- [X] T003 [P] Criar enumeração `OrderStatus` (`Open`, `PaymentProcessing`, `AwaitingPayment`, `Paid`, `Shipping`, `Completed`, `Canceled`) em `src/DeveloperStore.Domain/Enums/OrderStatus.cs`
- [X] T004 [P] Criar enumeração `PaymentMethod` (`CreditCard`, `Pix`, `Boleto`) em `src/DeveloperStore.Domain/Enums/PaymentMethod.cs`
- [X] T005 [P] Criar enumeração `PaymentStatus` (`Processing`, `AwaitingPayment`, `Approved`, `Refused`, `Refunded`) em `src/DeveloperStore.Domain/Enums/PaymentStatus.cs`
- [X] T006 [P] Criar enumeração `ShippingStatus` (`Preparing`, `Shipped`, `DeliveryAttemptFailed`, `Delivered`, `Returned`, `Lost`) em `src/DeveloperStore.Domain/Enums/ShippingStatus.cs`
- [X] T007 Adicionar as classes estáticas de erros de domínio (`Customer`, `CustomerAddress`, `CustomerContact`, `Order`, `OrderItem`, `Payment`, `Shipping`) em `src/DeveloperStore.Domain/Errors/DomainErrors.cs`

**Checkpoint**: Fundação pronta — a implementação das histórias de usuário pode começar em paralelo

---

## Fase 3: História de Usuário 1 - Perfil do Cliente, Endereços e Contatos (Prioridade: P1) 🎯 MVP

**Objetivo**: Implementar o agregado-raiz `Customer`, entidades-filhas `CustomerAddress` e `CustomerContact`, contrato `ICustomerRepository`, serviço `ICustomerService`/`CustomerService` e testes unitários de invariantes.

**Teste Independente**: Executar `CustomerTests` e `CustomerServiceTests` validando criação com `keycloak_user_id`, reutilização de `Name` e `Address`, promoção atômica de principal, bloqueio de exclusão do único principal ativo e bloqueio de exclusão com pedidos ativos.

### Testes da História 1

- [X] T008 [P] [US1] Criar testes unitários para `Customer`, `CustomerAddress` e `CustomerContact` em `tests/DeveloperStore.Domain.Tests/Entities/CustomerTests.cs`

### Implementação da História 1

- [X] T009 [P] [US1] Implementar entidade-filha `CustomerAddress` reutilizando `Address` em `src/DeveloperStore.Domain/Entities/CustomerAddress.cs`
- [X] T010 [P] [US1] Implementar entidade-filha `CustomerContact` em `src/DeveloperStore.Domain/Entities/CustomerContact.cs`
- [X] T011 [US1] Implementar agregado-raiz `Customer` reutilizando `Name`, gerenciando `_addresses` e `_contacts`, regra de principalidade atômica e `CanDelete(bool hasActiveOrders)` em `src/DeveloperStore.Domain/Entities/Customer.cs` (depende de T009, T010)
- [X] T012 [P] [US1] Criar contrato de repositório `ICustomerRepository` em `src/DeveloperStore.Domain/Abstractions/Repositories/ICustomerRepository.cs` (depende de T011)
- [X] T013 [P] [US1] Criar contrato `ICustomerService` em `src/DeveloperStore.Domain/Abstractions/Services/ICustomerService.cs` (depende de T011)
- [X] T014 [US1] Implementar `CustomerService` (`internal sealed`) em `src/DeveloperStore.Domain/Services/CustomerService.cs` (depende de T012, T013 e T019)
- [X] T015 [US1] Criar testes unitários para `CustomerService` em `tests/DeveloperStore.Domain.Tests/Services/CustomerServiceTests.cs` (depende de T014)

**Checkpoint**: História 1 funcional e validada de forma independente

---

## Fase 4: História de Usuário 2 - Pedido e Itens de Pedido (Prioridade: P1)

**Objetivo**: Implementar o agregado-raiz `Order`, entidade-filha `OrderItem`, snapshot imutável de `Address`, transições do ciclo de vida e contrato `IOrderRepository`.

**Teste Independente**: Executar `OrderTests` validando criação com itens e snapshot de `Address`, congelamento de `UnitPrice`, imutabilidade pós-criação e todas as transições válidas/inválidas de `OrderStatus`.

### Testes da História 2

- [X] T016 [P] [US2] Criar testes unitários para `Order` e `OrderItem` em `tests/DeveloperStore.Domain.Tests/Entities/OrderTests.cs`

### Implementação da História 2

- [X] T017 [P] [US2] Implementar entidade-filha `OrderItem` em `src/DeveloperStore.Domain/Entities/OrderItem.cs`
- [X] T018 [US2] Implementar agregado-raiz `Order` com snapshot imutável de `Address`, cálculo de `TotalAmount` e máquina de estados `OrderStatus` em `src/DeveloperStore.Domain/Entities/Order.cs` (depende de T017)
- [X] T019 [P] [US2] Criar contrato de repositório `IOrderRepository` em `src/DeveloperStore.Domain/Abstractions/Repositories/IOrderRepository.cs` (depende de T018)

**Checkpoint**: História 2 funcional e validada de forma independente

---

## Fase 5: História de Usuário 3 - Pagamento do Pedido (Prioridade: P2)

**Objetivo**: Implementar o agregado-raiz `Payment` (`1:N` com `Order`), validações de `idempotency_key` e `PaymentMethod`, controle de estados (`Processing`, `AwaitingPayment`, `Approved`, `Refused`, `Refunded`) e contrato `IPaymentRepository`.

**Teste Independente**: Executar `PaymentTests` validando criação com idempotência e método fechado, aprovação com `gateway_transaction_id`, recusa com `failure_reason`, reembolso e rejeição de transições inválidas.

### Testes da História 3

- [X] T020 [P] [US3] Criar testes unitários para `Payment` em `tests/DeveloperStore.Domain.Tests/Entities/PaymentTests.cs`

### Implementação da História 3

- [X] T021 [US3] Implementar agregado-raiz `Payment` em `src/DeveloperStore.Domain/Entities/Payment.cs`
- [X] T022 [P] [US3] Criar contrato de repositório `IPaymentRepository` em `src/DeveloperStore.Domain/Abstractions/Repositories/IPaymentRepository.cs` (depende de T021)

**Checkpoint**: História 3 funcional e validada de forma independente

---

## Fase 6: História de Usuário 4 - Envio e Rastreamento da Entrega (Prioridade: P2)

**Objetivo**: Implementar o agregado-raiz `Shipping` (`1:N` com `Order` para suportar reenvios), controle de estados (`Preparing`, `Shipped`, `DeliveryAttemptFailed`, `Delivered`, `Returned`, `Lost`) e contrato `IShippingRepository`.

**Teste Independente**: Executar `ShippingTests` validando início em `Preparing`, bloqueio de despacho sem `carrier` ou `tracking_code`, despacho válido com `shipped_at`, falha de entrega, conclusão com `delivered_at`, devolução e extravio.

### Testes da História 4

- [X] T023 [P] [US4] Criar testes unitários para `Shipping` em `tests/DeveloperStore.Domain.Tests/Entities/ShippingTests.cs`

### Implementação da História 4

- [X] T024 [US4] Implementar agregado-raiz `Shipping` em `src/DeveloperStore.Domain/Entities/Shipping.cs`
- [X] T025 [P] [US4] Criar contrato de repositório `IShippingRepository` em `src/DeveloperStore.Domain/Abstractions/Repositories/IShippingRepository.cs` (depende de T024)

**Checkpoint**: História 4 funcional e validada de forma independente

---

## Fase 7: História de Usuário 5 - Isolamento e Conformidade da Camada de Domínio (Prioridade: P1)

**Objetivo**: Garantir que apenas `DeveloperStore.Domain` e `DeveloperStore.Domain.Tests` foram alterados e que todas as regras de DDD e Clean Architecture foram respeitadas.

**Teste Independente**: Inspecionar `DeveloperStore.Domain.csproj`, modificações no repositório e regras de encapsulamento (construtores privados, setters privados, coleções somente leitura, ausência de repositórios para entidades-filhas).

- [X] T026 [US5] Verificar ausência de dependências externas ou referências a outros projetos em `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj`
- [X] T027 [US5] Validar via testes de reflexão ou revisão estrutural que todas as novas entidades e agregados possuem construtores privados, setters privados e coleções `IReadOnlyCollection<T>` em `tests/DeveloperStore.Domain.Tests/`

---

## Fase 8: Polimento e Validação Final

**Propósito**: Verificação completa de compilação, execução de testes e aderência ao `quickstart.md`

- [X] T028 Executar build completo do projeto de Domínio (`dotnet build src/DeveloperStore.Domain/DeveloperStore.Domain.csproj`)
- [X] T029 Executar toda a suíte de testes do Domínio (`dotnet test tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj`) e confirmar tempo `< 5s`
- [X] T030 Confirmar via `git status` que nenhum arquivo de produção fora de `src/DeveloperStore.Domain/` foi alterado conforme `specs/003-domain-missing-entities/quickstart.md`

---

## Dependências e Ordem de Execução

### Dependências entre Fases

- **Setup (Fase 1)**: Sem dependências — inicia imediatamente.
- **Fundacional (Fase 2)**: Depende da Fase 1 — BLOQUEIA todas as histórias de usuário.
- **Histórias de Usuário (Fases 3 a 6)**: Dependem da Fase 2.
  - **US2 (`Order`)**, **US3 (`Payment`)** e **US4 (`Shipping`)** são totalmente independentes entre si e podem rodar em paralelo após a Fase 2.
  - **US1 (`Customer`)** é independente na modelagem do agregado (`T008`–`T013`); apenas `CustomerService` (`T014`–`T015`) depende de `IOrderRepository` (`T019` da US2).
- **US5 (Fase 7)** e **Polimento (Fase 8)**: Dependem da conclusão das histórias de usuário desejadas.

### Oportunidades de Paralelismo

- Na **Fase 2**: `T003`, `T004`, `T005`, `T006` podem ser executados em paralelo.
- Após a **Fase 2**: `US2`, `US3`, `US4` e a parte principal de `US1` (`T008`–`T013`) podem ser executados em paralelo por arquivos distintos.
- Dentro de **US1**: `T009` e `T010` em paralelo; `T012` e `T013` em paralelo após `T011`.

---

## Estratégia de Implementação

### MVP Primeiro (US1 + US2)

1. Concluir Fase 1 (Setup) e Fase 2 (Fundacional).
2. Implementar **US2** (`Order`, `OrderItem`, `IOrderRepository`) e **US1** (`Customer`, `CustomerAddress`, `CustomerContact`, `ICustomerRepository`, `ICustomerService`, `CustomerService`).
3. Validar `CustomerTests`, `CustomerServiceTests` e `OrderTests` de forma independente.

### Entrega Incremental

1. Adicionar **US3** (`Payment`, `IPaymentRepository`) → validar `PaymentTests`.
2. Adicionar **US4** (`Shipping`, `IShippingRepository`) → validar `ShippingTests`.
3. Concluir **US5** e **Polimento** (`dotnet build` + `dotnet test` + validação de isolamento).
