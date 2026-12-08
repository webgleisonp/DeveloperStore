# Research: Refatoracao da camada de dominio existente

## Auditoria no Domain

### Decisao

- Criar `ICreatable`, `IUpdatable` e `IDeletable` em `src/DeveloperStore.Domain/Shared/`.
- Implementar os tres contratos em `Entity`.
- Declarar `CreatedAt: DateTimeOffset`, `CreatedBy: Guid`, `UpdatedAt: DateTimeOffset?`,
  `UpdatedBy: Guid?`, `DeletedAt: DateTimeOffset?` e `DeletedBy: Guid?`.
- Usar propriedades privadas e `private set`; nao atribuir valores nas factories.

### Rationale

O Domain pode declarar capacidade de auditoria sem depender de EF, identidade ou tempo externo.
Interceptadores e o fornecimento efetivo dos valores pertencem a uma feature futura de
Infraestrutura, conforme a separacao solicitada.

### Alternatives considered

- Colocar os campos diretamente em cada entidade: rejeitado por duplicacao e porque todas
  entidades devem compartilhar o mesmo contrato.
- Atribuir os campos no Domain: rejeitado por introduzir responsabilidade de infraestrutura
  e identidade no nucleo do dominio.
- Criar os interceptors nesta feature: rejeitado porque excede o escopo Domain-only.

## Decisoes

### Manter a biblioteca Domain independente

- **Decision**: Nenhuma dependencia de framework ou projeto sera adicionada ao projeto Domain.
- **Rationale**: `AGENTS.md` proibe referencias externas na camada Domain, e o projeto atual
  (`DeveloperStore.Domain.csproj`) nao declara PackageReference.
- **Alternatives considered**: Adicionar EF Core ou tipos de infraestrutura para materializacao
  e auditoria; rejeitado porque viola o limite de dependencias e excede RF-009.

### Validar o escopo em testes isolados de Domain

- **Decision**: Usar um projeto `tests/DeveloperStore.Domain.Tests` dedicado, baseado em xUnit
  e nas versoes centralizadas no repositorio.
- **Rationale**: O unico projeto de testes atual e `DeveloperStore.Application.Tests`, que
  referencia Application e Domain. Um projeto dedicado permite executar as verificacoes do
  modelo sem compilar consumidores que serao atualizados em uma etapa posterior.
- **Alternatives considered**: Colocar novos testes no projeto Application.Tests; rejeitado
  para evitar acoplamento de compilacao com camadas fora do escopo. A solucao atual tambem
  contem um erro de compilacao preexistente nesse projeto: `CreateCartCommandHandlerTests`
  instancia `CartItemsRequest` com tres argumentos, embora o tipo nao exponha esse construtor.

### Remover contratos de repositorio de entidades filhas

- **Decision**: Manter contratos somente para agregados-raiz e remover o contrato dedicado a
  CartItem; o contrato de Cart deve expressar a consulta por CustomerId.
- **Rationale**: `AGENTS.md` determina que entidades filhas sejam persistidas e recuperadas
  atraves do agregado-raiz. CartItem pertence ao agregado Cart.
- **Alternatives considered**: Manter ICartItemsRepository por compatibilidade; rejeitado por
  violar a regra de ownership do agregado. A compatibilidade com Application/Infra sera tratada
  fora desta feature.

### Representar o ciclo de vida do Cart explicitamente

- **Decision**: Criar um estado de dominio para `Active` e `Closed`, inicializar o Cart em
  `Active`, disponibilizar uma transicao explicita para `Closed` e impedir novas adicoes apos
  o fechamento.
- **Rationale**: O README define esses estados e o ciclo de vida. Uma operacao de limpeza de
  itens e o fluxo de conversao para Order foram excluidos pela especificacao.
- **Alternatives considered**: Preservar `bool Active`; rejeitado por nao representar os
  estados nomeados do modelo de negocio.

### Tratar Rating e fluxos transversais como fora de escopo

- **Decision**: Nao alterar `Rating` nem `Product.Rating`; nao implementar estoque, auditoria
  persistida, soft delete, autorizacao, checkout, pagamentos ou envio.
- **Rationale**: Rating nao e definido em `docs/Readme.md`; os demais fluxos requerem
  persistencia, Application ou outros agregados expressamente excluidos.
- **Alternatives considered**: Expandir o Domain com os fluxos completos do README; rejeitado
  porque alteraria o escopo declarado de refatoracao Domain-only.

## Findings de compatibilidade

- `Cart.UserId` e consumido por Application, Presentation e Infra.Data; a nova propriedade
  `CustomerId` exige adaptacao posterior dos consumidores e mapeamentos.
- `ICartsRepository` e `ICartItemsRepository` sao usados fora de Domain. A remocao/renomeacao
  prevista torna a solucao incompleta ate a etapa de integracao, conforme aceito na spec.
- `Cart.Active` e `SetActive(bool)` tambem possuem consumidores. Substituicao por estado
  nomeado deve ser integrada posteriormente.
- O plano nao atualiza migrations ou snapshots do EF Core.
