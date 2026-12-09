# Implementation Plan: Refatoracao da camada de dominio existente

**Branch**: `002-domain-only-refactor` | **Date**: 2026-12-08 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/002-domain-only-refactor/spec.md`

## Summary

Refatorar os tipos existentes em `DeveloperStore.Domain` para preservar invariantes,
encapsular estado e aplicar os contratos DDD sem alterar Application, Infra.Data ou
Presentation. Nesta feature serao introduzidos `ICreatable`, `IUpdatable` e `IDeletable`,
implementados pela base `Entity`, com campos de auditoria privados e sem interceptors ou
preenchimento de identidade/tempo.

## Technical Context

**Language/Version**: C# / .NET 10 (`net10.0`)  
**Primary Dependencies**: Nenhuma dependencia externa no projeto Domain  
**Storage**: N/A; persistencia e mapeamento EF ficam fora desta feature  
**Testing**: xUnit em `tests/DeveloperStore.Domain.Tests`  
**Target Platform**: Biblioteca .NET no mesmo repositorio  
**Project Type**: Refatoracao isolada da camada Domain  
**Performance Goals**: Nenhuma meta de performance; somente verificacao funcional do modelo  
**Constraints**: Producao apenas em `src/DeveloperStore.Domain`; sem modificar outras camadas  
**Scale/Scope**: Product, Cart, CartItem, Name, Address, Entity, resultados, erros e contratos de repositorio

## Constitution Check

*GATE: Avaliado antes da pesquisa e novamente apos o desenho.*

- PASS: Domain continua sem dependencias de Application, Infra, Presentation ou frameworks externos.
- PASS: Entities usam factories, constructors privados e private setters.
- PASS: Aggregate Cart usa colecao privada exposta como leitura.
- PASS: Repositories permanecem apenas para agregados-raiz.
- PASS: A excecao de refatoracao isolada esta registrada na constituicao v1.1.0.
- PASS: Testes ficam em um projeto dedicado de Domain; Infraestrutura nao recebe codigo nesta feature.
- N/A: CQRS, IUnitOfWork, IApplicationDbContext, Keycloak, eventos e HTTP ficam fora do escopo.
- DEFERIDO: interceptors EF, persistencia dos campos de auditoria e soft delete ficam para Infraestrutura.

## Project Structure

### Documentation

```text
specs/002-domain-only-refactor/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── domain-api.md
└── tasks.md
```

### Source

```text
src/DeveloperStore.Domain/
├── Abstractions/
├── Entities/
├── Enums/
├── Errors/
├── Shared/
│   ├── Entity.cs
│   ├── ICreatable.cs
│   ├── IUpdatable.cs
│   ├── IDeletable.cs
│   └── Result.cs
└── ValueObjects/

tests/DeveloperStore.Domain.Tests/
└── Domain contract and invariant tests
```

**Structure Decision**: Um unico projeto Domain e um projeto de testes dedicado.
Nenhum artefato HTTP, Infraestrutura, Application ou EF sera criado nesta feature.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Persistencia de auditoria omitida temporariamente | Domain-only refactor com interceptors reservados para Infraestrutura | Implementar EF/interceptors agora exigiria alterar Application/Infra/Data, violando o escopo isolado |
