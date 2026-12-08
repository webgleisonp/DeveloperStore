# Tasks: Refatoracao da camada de dominio existente

**Input**: Artefatos de design em `/specs/002-domain-only-refactor/`  
**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/domain-api.md`

**Tests**: Incluidos porque a especificacao exige verificacao direta dos invariantes,
contratos de auditoria e isolamento da camada Domain.

**Organization**: Tarefas agrupadas pelas historias da especificacao. Nenhuma tarefa altera
codigo de producao fora de `src/DeveloperStore.Domain`.

## Phase 1: Setup

**Purpose**: Criar a base de testes dedicada ao Domain.

- [x] T001 Create projeto xUnit `tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj` com target `net10.0`, referencias de pacote centralizadas e referencia somente a `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj`
- [x] T002 Registrar `tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj` em `DeveloperStore.sln`

---

## Phase 2: Foundational

**Purpose**: Confirmar que o projeto de testes pode ser executado isoladamente antes das
implementacoes de cada historia.

- [x] T003 Verificar a compilacao inicial de `tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj` sem referencia a Application, Infra.Data ou Presentation

**Checkpoint**: A infraestrutura de testes Domain esta pronta.

---

## Phase 3: User Story 1 - Regras de dominio e auditoria protegidas (Priority: P1) 🎯 MVP

**Goal**: Proteger invariantes de Product, Cart, CartItem, Name e Address e expor
contratos de auditoria por meio da base Entity sem interceptors ou persistencia.

**Independent Test**: Executar `tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj`
e confirmar factories, estado inalterado apos falhas, colecoes protegidas, ciclo
`Active` -> `Closed` e contratos/tipos de auditoria.

### Tests for User Story 1

- [x] T004 [P] [US1] Criar `tests/DeveloperStore.Domain.Tests/Entities/ProductTests.cs` para validar factory, alteracoes rejeitadas e colecao nao mutavel
- [x] T005 [P] [US1] Criar `tests/DeveloperStore.Domain.Tests/Entities/CartTests.cs` para validar `CustomerId`, estado inicial `Active`, fechamento explicito e rejeicao de itens apos fechamento
- [x] T006 [P] [US1] Criar `tests/DeveloperStore.Domain.Tests/Entities/CartItemAndValueObjectTests.cs` para validar CartItem, Name e Address
- [x] T007 [P] [US1] Criar `tests/DeveloperStore.Domain.Tests/Shared/AuditContractTests.cs` para validar `ICreatable`, `IUpdatable`, `IDeletable`, tipos, nulabilidade e setters nao publicos
- [x] T008 [P] [US1] Criar `tests/DeveloperStore.Domain.Tests/Architecture/DomainDependencyTests.cs` para confirmar que Domain nao referencia Application, Infra.Data, Presentation, EF Core ou provedores externos

### Implementation for User Story 1

- [x] T009 [P] [US1] Refatorar `src/DeveloperStore.Domain/Entities/Product.cs` para encapsular estado e colecoes sem alterar `Rating` ou `Product.Rating`
- [x] T010 [P] [US1] Refatorar `src/DeveloperStore.Domain/Entities/Cart.cs` e adicionar `src/DeveloperStore.Domain/Enums/CartStatus.cs` para representar `Active` e `Closed` e fornecer fechamento explicito
- [x] T011 [US1] Refatorar `src/DeveloperStore.Domain/Entities/CartItem.cs` como entidade filha do agregado Cart, mantendo factories, validacoes e desconto existentes
- [x] T012 [P] [US1] Criar `src/DeveloperStore.Domain/Shared/ICreatable.cs` com `CreatedAt: DateTimeOffset` e `CreatedBy: Guid`
- [x] T013 [P] [US1] Criar `src/DeveloperStore.Domain/Shared/IUpdatable.cs` com `UpdatedAt: DateTimeOffset?` e `UpdatedBy: Guid?`
- [x] T014 [P] [US1] Criar `src/DeveloperStore.Domain/Shared/IDeletable.cs` com `DeletedAt: DateTimeOffset?` e `DeletedBy: Guid?`
- [x] T015 [US1] Atualizar `src/DeveloperStore.Domain/Shared/Entity.cs` para implementar `ICreatable`, `IUpdatable` e `IDeletable` com propriedades e `private set`
- [x] T016 [US1] Executar `dotnet test tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj --filter FullyQualifiedName~AuditContractTests` e ajustar os contratos ate que os testes passem
- [x] T017 [US1] Executar `dotnet test tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj` e ajustar os testes ate que todas as invariantes Domain passem

**Checkpoint**: US1 implementa Domain encapsulado e contratos de auditoria sem implementar persistencia ou interceptors.

---

## Phase 4: User Story 2 - Limites da camada Domain (Priority: P1)

**Goal**: Preservar somente repositorios de agregados-raiz e verificar o isolamento do
projeto Domain.

**Independent Test**: Os testes de arquitetura passam e `dotnet list` confirma ausencias
de referencias externas e de repositorio proprio para CartItem.

### Tests for User Story 2

- [x] T018 [P] [US2] Criar `tests/DeveloperStore.Domain.Tests/Architecture/RepositoryContractTests.cs` para verificar contratos de agregados-raiz e ausencia de repositorio para CartItem

### Implementation for User Story 2

- [x] T019 [P] [US2] Renomear `src/DeveloperStore.Domain/Abstractions/Repositories/ICartsRepository.cs` para `src/DeveloperStore.Domain/Abstractions/Repositories/ICartRepository.cs` e trocar consulta por `UserId` para `CustomerId`
- [x] T020 [P] [US2] Remover `src/DeveloperStore.Domain/Abstractions/Repositories/ICartItemsRepository.cs`, pois CartItem pertence ao agregado Cart
- [x] T021 [US2] Executar `dotnet test tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj --filter FullyQualifiedName~RepositoryContractTests` e corrigir apenas contratos em `src/DeveloperStore.Domain/Abstractions/Repositories/`

**Checkpoint**: US2 passa sem alterar Application, Infra.Data, Presentation ou migrations.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Validar compilacao, dependencia, artefatos de planejamento e compatibilidade.

- [x] T022 Executar `dotnet build` para `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj`
- [x] T023 Executar `dotnet list src/DeveloperStore.Domain/DeveloperStore.Domain.csproj reference` e `dotnet list src/DeveloperStore.Domain/DeveloperStore.Domain.csproj package`
- [x] T024 Atualizar `specs/002-domain-only-refactor/data-model.md` e `specs/002-domain-only-refactor/contracts/domain-api.md` para separar contratos de auditoria Domain de interceptors/persistencia futura em Infraestrutura
- [x] T025 Atualizar `specs/002-domain-only-refactor/plan.md` para incluir os contratos de auditoria no gate de Domain e registrar a persistencia/interceptores como etapa futura
- [x] T026 Revisar `specs/002-domain-only-refactor/tasks.md` e remover ou substituir qualquer afirmacao contraditoria de que auditoria nao sera implementada; registrar que esta feature implementa somente contratos Domain
- [x] T027 Revisar o diff em `src/DeveloperStore.Domain/` e `tests/DeveloperStore.Domain.Tests/`, preservando alteracoes preexistentes em outras camadas e registrando incompatibilidades pendentes

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup depende de T001/T002.
- Foundational depende de Setup e bloqueia todas as historias.
- US1 e US2 dependem de T003 e podem executar em paralelo.
- Polish depende da conclusao de US1 e US2.

### User Story Dependencies

- US1: independente; cobre invariantes, lifecycle e auditoria no Domain.
- US2: independente; cobre arquitetura dos repositorios e isolamento.

### Within Each User Story

- Escrever testes antes da implementacao.
- Em US1, T012-T014 podem executar em paralelo; T015 depende dos tres contratos.
- Em US2, T019-T020 podem executar em paralelo apos T018.

### Parallel Opportunities

- T004-T008 podem executar em paralelo.
- T009-T014 podem executar em paralelo por arquivos diferentes.
- T018 precede T019-T021; T019 e T020 podem executar em paralelo.

---

## Parallel Example: User Story 1

```text
Task: T007 Audit contract tests in tests/DeveloperStore.Domain.Tests/Shared/AuditContractTests.cs
Task: T008 Domain dependency tests in tests/DeveloperStore.Domain.Tests/Architecture/DomainDependencyTests.cs
Task: T012 ICreatable interface in src/DeveloperStore.Domain/Shared/ICreatable.cs
Task: T013 IUpdatable interface in src/DeveloperStore.Domain/Shared/IUpdatable.cs
Task: T014 IDeletable interface in src/DeveloperStore.Domain/Shared/IDeletable.cs
```

---

## Implementation Strategy

### MVP First

1. Concluir setup e testes Foundation.
2. Implementar US1: invariantes e contratos de auditoria.
3. Executar testes Domain e interromper para validar o contrato.
4. Implementar US2: repositorios-raiz.
5. Executar o polish final.

### Incremental Delivery

1. Setup + Foundation.
2. US1 validada independentemente.
3. US2 validada independentemente.
4. Artefatos e compatibilidade validados.
5. Integracao de Application/Infra fica como feature posterior.

---

## Notes

- IDs sequenciais e formato checklist foram aplicados.
- Marcador `[P]` indica tarefas em arquivos independentes.
- `[US1]` e `[US2]` sao obrigatorios nas fases de historia.
- Esta feature implementa apenas contratos de auditoria no Domain; nao implementa
  interceptors, persistencia EF, identity, hora de infraestrutura ou soft delete.
- O erro preexistente em `tests/DeveloperStore.Application.Tests/UseCases/Carts/CreateCartCommandHandlerTests.cs`
  nao sera corrigido nesta feature.
