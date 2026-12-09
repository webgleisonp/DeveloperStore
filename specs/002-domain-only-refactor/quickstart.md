# Quickstart: validar a refatoracao Domain

## Pre-requisitos

- .NET SDK compativel com os projetos `net10.0`.
- Restauracao dos pacotes definida pelos manifests existentes.

## Validacao focada

1. Compilar apenas a biblioteca Domain:

   ```powershell
   dotnet build .\src\DeveloperStore.Domain\DeveloperStore.Domain.csproj
   ```

2. Executar os testes isolados do projeto Domain:

   ```powershell
   dotnet test .\tests\DeveloperStore.Domain.Tests\DeveloperStore.Domain.Tests.csproj
   ```

3. Confirmar que Domain nao referencia outros projetos ou pacotes externos:

   ```powershell
   dotnet list .\src\DeveloperStore.Domain\DeveloperStore.Domain.csproj reference
   dotnet list .\src\DeveloperStore.Domain\DeveloperStore.Domain.csproj package
   ```

## Cobertura requerida

- Factories e validacoes de Product, Cart, CartItem, Name e Address.
- Falhas de mutacao preservam o estado anterior.
- Construtores e setters nao publicos; colecoes nao mutaveis pelo consumidor.
- Cart inicia `Active`, transita explicitamente para `Closed` e rejeita adicao de itens fechado.
- Contratos de repositorio existem apenas para agregados-raiz.
- `Entity` implementa os contratos de auditoria com propriedades privadas.
- Nenhum valor de auditoria e atribuido pelas factories nesta feature.

## Limite da verificacao

Os projetos Application, Infra.Data e Presentation nao sao atualizados nesta feature. Mudancas
na API publica de Domain podem impedir sua compilacao ate uma etapa posterior de integracao.
O teste atual de Application tambem tem uma falha de compilacao preexistente em
`CreateCartCommandHandlerTests`, que instancia `CartItemsRequest` com tres argumentos.
Nao corrigir essa falha como parte desta feature.
