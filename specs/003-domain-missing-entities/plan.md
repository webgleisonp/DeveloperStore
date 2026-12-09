# Plano de Implementação: Entidades Ausentes na Camada de Domínio

**Branch**: `003-domain-missing-entities` | **Data**: 2026-12-09 | **Spec**: [spec.md](file:///C:/Projects/DeveloperStore/specs/003-domain-missing-entities/spec.md)
**Entrada**: Especificação da funcionalidade em `/specs/003-domain-missing-entities/spec.md`

## Resumo

Implementar exclusivamente na camada `DeveloperStore.Domain` (com cobertura unitária em `DeveloperStore.Domain.Tests`) os agregados-raiz, entidades-filhas, enumerações, erros de domínio, serviços de domínio e contratos de repositório ausentes no modelo atual: `Customer` (`CustomerAddress`, `CustomerContact`), `Order` (`OrderItem`), `Payment` e `Shipping`. Todos os novos tipos seguirão rigorosamente as regras de DDD do `AGENTS.md` (construtores privados, setters privados, fábricas `Create` retornando `Result`/`Result<T>`, coleções somente leitura, reutilização dos Value Objects `Name` e `Address`, e herança de auditoria via `Entity`).

## Contexto Técnico

**Linguagem/Versão**: C# / .NET 10.0 (`net10.0`, `Nullable` habilitado, `ImplicitUsings` habilitado)  
**Dependências Primárias**: Nenhuma dependência externa ou referência de projeto em `DeveloperStore.Domain` (SDK puro `Microsoft.NET.Sdk`)  
**Armazenamento**: Não aplicável nesta feature (camada `DeveloperStore.Infra.Data` explicitamente excluída; persistência futura em PostgreSQL 17 via EF Core 10)  
**Testes**: xUnit (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`) em `tests/DeveloperStore.Domain.Tests`  
**Plataforma Alvo**: Biblioteca de domínio multiplataforma .NET 10.0  
**Tipo de Projeto**: Biblioteca de Domínio (Clean Architecture + DDD) isolada  
**Metas de Desempenho**: Execução completa da suíte unitária de domínio em `< 5 segundos`  
**Restrições**: Zero alterações em `Application`, `Infra.Data`, `Infra.Messaging`, `Presentation.Api` e `Presentation.Endpoints`; zero dependências externas em `DeveloperStore.Domain`; `Product`, `Cart` e `CartItem` existentes permanecem inalterados  
**Escopo/Dimensão**: 4 novos agregados-raiz (`Customer`, `Order`, `Payment`, `Shipping`), 3 novas entidades-filhas (`CustomerAddress`, `CustomerContact`, `OrderItem`), 4 enumerações (`OrderStatus`, `PaymentMethod`, `PaymentStatus`, `ShippingStatus`), 4 contratos de repositório, 1 contrato/serviço de domínio (`ICustomerService`) e extensão de `DomainErrors`

## Verificação da Constituição

*GATE: Aprovado antes da Fase 0 e revalidado após a Fase 1.*

- [x] **Dependências da Clean Architecture**: `DeveloperStore.Domain` não referencia nenhum outro projeto nem pacote externo.
- [x] **Agregados DDD e Regras Protegidas**: Entidades e agregados usam construtores privados, setters privados, fábricas `Create` com `Result`/`Result<T>`, coleções backing field expostas como `IReadOnlyCollection<T>` e repositórios apenas para agregados-raiz (`ICustomerRepository`, `IOrderRepository`, `IPaymentRepository`, `IShippingRepository`).
- [x] **CQRS com Handlers Protegidos**: Não aplicável nesta feature (camada `Application` excluída).
- [x] **Persistência Atômica e Separação de Leitura**: Não aplicável nesta feature (camadas `Application` e `Infra.Data` excluídas).
- [x] **Identidade, Autorização e Propriedade**: `Customer` referencia `KeycloakUserId` (`Guid`) derivado do Keycloak sem armazenar credenciais locais; `Order` preserva `CustomerId`.
- [x] **Auditoria, Exclusão Lógica e Imutabilidade**: Todas as entidades herdam campos de auditoria via `Entity`/`AggregateRoot` sem atribuição automática no domínio; `Order` preserva snapshot imutável de `Address` e `OrderItem` com `UnitPrice` congelado.
- [x] **Eventos e Observabilidade**: Não aplicável nesta feature (camadas `Application` e `Infra.Messaging` excluídas).
- [x] **Exceção de Isolamento de Camada (Princípio VIII)**: A especificação exclui explicitamente `Application`, `Infra.Data`, `Infra.Messaging` e `Presentation`; a verificação é focada em `DeveloperStore.Domain.Tests` (já existente sob `tests/`). Testcontainers não se aplica porque não há infraestrutura nesta feature.

### Riscos de Compatibilidade na Integração Futura

- Features futuras de `DeveloperStore.Application` e `DeveloperStore.Infra.Data` precisarão:
  1. Adicionar mapeamentos Fluent API (`IEntityTypeConfiguration<T>`) para `Customer`, `CustomerAddress`, `CustomerContact`, `Order`, `OrderItem`, `Payment` e `Shipping` (incluindo índices únicos parciais em PostgreSQL para `keycloak_user_id`, `is_principal`, `idempotency_key` e `cart_id`).
  2. Implementar `ICustomerRepository`, `IOrderRepository`, `IPaymentRepository`, `IShippingRepository` e registrar `ICustomerService` na injeção de dependência.
  3. Integrar o controle de reserva/baixa/liberação de estoque em `Product` (`available_quantity` e `reserved_quantity`) antes de habilitar os casos de uso de checkout e pagamento.

## Estrutura do Projeto

### Documentação (esta feature)

```text
specs/003-domain-missing-entities/
├── plan.md              # Este arquivo
├── research.md          # Saída da Fase 0
├── data-model.md        # Saída da Fase 1
├── quickstart.md        # Saída da Fase 1
├── contracts/
│   └── domain-api.md    # Saída da Fase 1
└── tasks.md             # Saída futura (/speckit.tasks)
```

### Código-Fonte (raiz do repositório)

```text
src/
└── DeveloperStore.Domain/
    ├── Abstractions/
    │   ├── Repositories/
    │   │   ├── ICustomerRepository.cs      # Novo
    │   │   ├── IOrderRepository.cs         # Novo
    │   │   ├── IPaymentRepository.cs       # Novo
    │   │   └── IShippingRepository.cs      # Novo
    │   └── Services/
    │       └── ICustomerService.cs         # Novo
    ├── Entities/
    │   ├── Customer.cs                     # Novo
    │   ├── CustomerAddress.cs              # Novo
    │   ├── CustomerContact.cs              # Novo
    │   ├── Order.cs                        # Novo
    │   ├── OrderItem.cs                    # Novo
    │   ├── Payment.cs                      # Novo
    │   └── Shipping.cs                     # Novo
    ├── Enums/
    │   ├── OrderStatus.cs                  # Novo
    │   ├── PaymentMethod.cs                # Novo
    │   ├── PaymentStatus.cs                # Novo
    │   └── ShippingStatus.cs               # Novo
    ├── Errors/
    │   └── DomainErrors.cs                 # Atualizado
    └── Services/
        └── CustomerService.cs              # Novo (internal sealed)

tests/
└── DeveloperStore.Domain.Tests/
    ├── Entities/
    │   ├── CustomerTests.cs                # Novo
    │   ├── OrderTests.cs                   # Novo
    │   ├── PaymentTests.cs                 # Novo
    │   └── ShippingTests.cs                # Novo
    └── Services/
        └── CustomerServiceTests.cs         # Novo
```

**Decisão de Estrutura**: Utilizar exatamente a estrutura já consolidada em `src/DeveloperStore.Domain` e `tests/DeveloperStore.Domain.Tests`, sem criar novos projetos e sem tocar em nenhuma outra camada de produção.

## Rastreamento de Complexidade

> Nenhuma violação à Constituição identificada. Todas as regras das Seções I a VIII e a Exceção de Isolamento de Camada são integralmente atendidas.
