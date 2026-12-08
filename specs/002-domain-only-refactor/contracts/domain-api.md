# Domain API: contratos afetados

Este documento e uma referencia interna para consumidores da biblioteca Domain. Nao define
HTTP nem autoriza mudancas em Application, Infra.Data ou Presentation nesta feature.

## Modelos

- Entidades e value objects no escopo sao criados por `Create` e retornam `Result` ou
  `Result<T>`.
- Construtores nao sao publicos e setters de estado nao sao publicos.
- Colecoes de agregados sao expostas para leitura sem oferecer mutacao externa.
- Product preserva os comportamentos existentes; `Rating` e `Product.Rating` nao mudam.
- Cart usa `CustomerId: Guid`, tem estados `Active` e `Closed`, inicia ativo, pode ser fechado
  explicitamente e rejeita `AddItem` quando fechado.
- CartItem permanece entidade filha de Cart e nao possui contrato de repositorio proprio.
- `Entity` implementa `ICreatable`, `IUpdatable` e `IDeletable`.
- Os campos de auditoria usam `DateTimeOffset`/`Guid` para criacao e tipos opcionais para
  atualizacao/exclusao. Setters nao sao publicos.
- Os valores de auditoria nao sao preenchidos nesta feature.

## Auditoria

Os contratos ficam no Domain como dados puros. A Infraestrutura tera uma feature futura para
atribuir os valores com UTC e a identidade autenticada e para implementar interceptors e
mapeamento EF. Nenhum interceptor, DbContext ou provedora de identidade e criado aqui.

## Repositorios

- `IProductRepository` continua sendo contrato do agregado-raiz Product.
- O contrato de Cart deve ser singular (`ICartRepository`) e consultar por `CustomerId`.
- `ICartItemsRepository` deixa de fazer parte da API de Domain.
- Operacoes assincronas terminam em `Async` e recebem `CancellationToken`.

## Compatibilidade

As mudancas de nome/propriedade/estado e a remocao do repositorio filho podem quebrar os
consumidores atuais. Atualizar esses consumidores, configuracoes EF, migracoes, endpoints e
DTOs exige uma etapa de integracao separada. Esta feature nao declara a solucao completa ou
integrada enquanto essa etapa nao ocorrer.

### Compatibilidade detectada pela validacao

A compilacao da solucao inteira nao passa enquanto Application continuar referenciando
`ICartsRepository` e `ICartItemsRepository`, pois os consumidores antigos exigem contratos
removidos/renomeados nesta feature. Os erros sao compatibilidade Domain/Application e nao
erros no projeto Domain isolado.
