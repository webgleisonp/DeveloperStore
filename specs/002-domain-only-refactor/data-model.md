# Modelo de dados de dominio: Refatoracao Domain-only

Este artefato descreve os tipos de dominio existentes e os limites alterados nesta feature.
Nao define schema, mapeamento EF Core, migrations ou DTOs de Presentation.

## Product

- **Tipo**: agregado-raiz existente.
- **Estado no escopo**: `Id`, `Title`, `Price`, `Description`, `Category` e `Image`.
- **Comportamento**: factory Result e metodos de dominio preservam as validacoes e os
  resultados existentes.
- **Colecao relacionada**: `CartItems` nao pode ser mutada por consumidores atraves da API
  publica; CartItem continua pertencendo ao agregado Cart.
- **Fora de escopo**: `Rating` e a propriedade `Product.Rating` permanecem inalterados.
- **Tambem fora de escopo**: estoque disponivel/reservado, disponibilidade, auditoria persistida,
  soft delete, unicidade entre produtos e concorrencia de atualizacao.

## Cart

- **Tipo**: agregado-raiz existente.
- **Estado no escopo**:
  - `Id`: identidade herdada da entidade.
  - `CustomerId`: `Guid` que identifica o Customer dono; nao e uma referencia a um agregado
    Customer nesta feature.
  - `CreateDate`: data de criacao existente, validada conforme a regra atual.
  - `Status`: estado explicitamente nomeado, com valores `Active` e `Closed`.
  - `CartItems`: colecao de entidades-filhas, armazenada internamente e exposta como leitura.
- **Transicao**: factory cria `Active`; operacao explicita fecha o Cart (`Active` -> `Closed`).
  Um Cart fechado rejeita novas adicoes. Nao ha transicao de reabertura especificada.
- **Fora de escopo**: limpar itens, conversao para Order, garantir unicidade de Cart ativo por
  Customer, validacao de estoque, propriedade/autorizacao e persistencia de auditoria.

## CartItem

- **Tipo**: entidade filha do agregado Cart; nao possui contrato de repositorio proprio.
- **Estado**: `Id`, `CartId`, `ProductId`, `Quantity` e `Price`; referencias de navegacao
  existentes sao mantidas conforme a necessidade do modelo.
- **Comportamento**: manter validacoes atuais de quantidade/preco e calculo de desconto atual,
  sem inferir regras adicionais do README.
- **Ownership**: adicionar, fechar ou consultar itens ocorre atraves do Cart em Domain.

## Value Objects

### Name

- `FirstName`, `LastName`.
- Factoria `Create` preserva validacoes atuais de campos requeridos e nomes diferentes.
- Record imutavel, sem construtor publico nem setters publicos.

### Address

- `City`, `Street`, `Number`, `PostCode`, `Latitude` opcional e `Longitude` opcional.
- Factoria `Create` preserva validacoes atuais dos campos obrigatorios.
- Record imutavel, sem construtor publico nem setters publicos.

### Rating

Fora do escopo: nao alterar o tipo, os dados ou o comportamento atuais.

## Tipos compartilhados e contratos

## Auditoria no Domain

- `ICreatable` expoe:
  - `DateTimeOffset CreatedAt`
  - `Guid CreatedBy`
- `IUpdatable` expoe:
  - `DateTimeOffset? UpdatedAt`
  - `Guid? UpdatedBy`
- `IDeletable` expoe:
  - `DateTimeOffset? DeletedAt`
  - `Guid? DeletedBy`
- `Entity` implementa os tres contratos.
- Todas as propriedades sao privadas ao consumidor externo e usam `private set`.
- Esta feature declara somente os contratos e propriedades. Nao atribui hora ou identidade,
  nao implementa interceptors e nao adiciona dependencias de Infraestrutura.

- **Entity / AggregateRoot**: identidade comum e base para os tipos existentes.
- **Result / Result<T> / Error / DomainErrors**: representar sucesso e falhas esperadas; sem
  dependencia de framework externo.
- **Repositorios**: contratos apenas para agregados-raiz (`Product` e `Cart`); sem repositorio
  dedicado a `CartItem`. Metodos assincronos mantem o sufixo `Async` e CancellationToken.
- **Enums e abstracoes**: manter no projeto Domain, sem adicionar dependencias externas.

## Exclusoes

Customer, Order, Payment, Shipment, stock reservation, audit records, ownership authorization,
database constraints, EF mappings, migrations, HTTP contracts e integration events nao sao
entidades ou contratos novos desta feature.
