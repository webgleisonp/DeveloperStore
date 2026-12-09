# Quickstart: Verificação da Camada de Domínio

**Branch**: `003-domain-missing-entities` | **Data**: 2026-12-09

## Pré-requisitos
- SDK do .NET 10.0 instalado.

## Compilar apenas a camada de Domínio
```powershell
dotnet build src/DeveloperStore.Domain/DeveloperStore.Domain.csproj
```

## Executar apenas os testes unitários do Domínio
```powershell
dotnet test tests/DeveloperStore.Domain.Tests/DeveloperStore.Domain.Tests.csproj
```

## Verificações de Isolamento
- Confirmar que `src/DeveloperStore.Domain/DeveloperStore.Domain.csproj` não possui `<ProjectReference>` nem `<PackageReference>`.
- Confirmar via `git status` que apenas arquivos em `src/DeveloperStore.Domain/` e `tests/DeveloperStore.Domain.Tests/` foram adicionados ou modificados.
