# Especificacao: Refatoracao da camada de dominio existente

**Feature Branch**: `002-domain-only-refactor`  
**Criado**: 2026-12-08  
**Status**: Draft  
**Entrada**: Manter apenas a refatoracao da camada de dominio existente, alinhando suas entidades e value objects aos limites DDD descritos em `AGENTS.md` e preservando as regras de negocio aplicaveis em `docs/Readme.md`.

## Clarificacoes

### Sessao 2026-12-08

- Q: O escopo deve incluir apenas os seis tipos de negocio listados ou todos os tipos de producao do projeto Domain? → A: Todos os tipos de producao do Domain, incluindo contratos de repositorio, Result, erros, enums e abstracoes compartilhadas.
- Q: Que validacoes devem ser aplicadas a Rating, cujas regras nao estao definidas no README? → A: Excluir Rating do escopo, pois nao esta documentado em `docs/Readme.md`.
- Q: Qual identificador deve representar o dono do Cart no modelo? → A: Usar `CustomerId` como Guid, sem adicionar o agregado Customer.
- Q: Como representar o ciclo de vida do Cart descrito no README? → A: Usar um estado explicito `Active`/`Closed` no Domain.
- Q: A refatoracao deve adicionar uma operacao para limpar os itens e fechar automaticamente o Cart? → A: Nao; manter apenas o fechamento explicito, sem adicionar a operacao de limpeza.
- Q: Que tipos devem implementar os contratos de auditoria? → A: `Entity` implementara os contratos de auditoria para todas as entidades.
- Q: Quais tipos e propriedades devem compor os contratos de auditoria? → A: `CreatedAt` e `CreatedBy` sao requeridos; `UpdatedAt`, `UpdatedBy`, `DeletedAt` e `DeletedBy` sao opcionais. Usar `DateTimeOffset` e `Guid`.
- Q: Quando os campos obrigatorios de criacao devem ser preenchidos? → A: Apenas em feature futura de Infraestrutura; nesta feature o Domain declara os contratos e propriedades sem atribuir valores.

## Cenarios de usuario e testes

### Historia 1 - Regras de dominio protegidas (Prioridade: P1)

Como consumidor dos modelos de dominio, quero que entidades e value objects somente possam ser criados e alterados por operacoes validadas, para que estados invalidos nao sejam introduzidos externamente.

**Por que esta prioridade**: A protecao de invariantes e o objetivo central da refatoracao e a base para que as demais camadas possam integrar o modelo posteriormente.

**Teste independente**: Testar `Product`, `Cart`, `CartItem`, `Name` e `Address` sem banco de dados ou servicos externos; verificar factories, erros, comportamentos validos e que uma operacao rejeitada nao altera o estado.

**Cenarios de aceitacao**:

1. **Dado** dados validos para uma entidade ou value object, **quando** o consumidor chama sua factory `Create`, **entao** recebe um resultado de sucesso com um objeto valido.
2. **Dado** dados invalidos segundo as regras de dominio existentes, **quando** o consumidor chama `Create` ou um comportamento de alteracao, **entao** recebe o erro de dominio correspondente e o objeto permanece inalterado.
3. **Dado** uma entidade ou value object criado, **quando** um consumidor tenta construir ou alterar seu estado diretamente, **entao** a API do dominio nao oferece construtor publico nem setter publico.
4. **Dado** um agregado com itens, **quando** um consumidor acessa sua colecao, **entao** consegue le-la sem poder adicionar ou remover itens diretamente.
5. **Dado** uma instancia de Product, Cart ou CartItem, **quando** seus comportamentos de dominio validos sao executados, **entao** as regras de negocio documentadas sao preservadas, usando `CustomerId` para representar o proprietario do Cart.
6. **Dado** um Cart criado, **quando** sua operacao explicita de fechamento e executada, **entao** seu estado passa de `Active` para `Closed`, e um Cart fechado nao aceita novos itens.

### Historia 2 - Limites da camada Domain (Prioridade: P1)

Como equipe que mantem o dominio, quero refatorar os tipos existentes sem acoplar Domain a infraestrutura ou ampliar a feature para outros contextos, para que as regras de negocio continuem independentes.

**Por que esta prioridade**: A feature deve produzir somente um modelo de dominio mais seguro; integracao e mudancas nas camadas consumidoras pertencem a trabalhos separados.

**Teste independente**: Verificar as referencias do projeto e os tipos publicos de Domain; confirmar que o Domain nao passa a depender de Application, Infra.Data, Presentation, provedores de identidade, bancos ou brokers.

**Cenarios de aceitacao**:

1. **Dado** o projeto Domain, **quando** suas dependencias sao avaliadas, **entao** ele nao referencia outros projetos da solucao nem frameworks de persistencia, apresentacao ou integracao.
2. **Dado** o escopo desta feature, **quando** a refatoracao e concluida, **entao** somente codigo de producao da camada Domain e testes focados nesse dominio sao alterados.
3. **Dado** contextos ainda inexistentes no modelo atual, como Customer, Order, Payment e Shipment, **quando** esta feature e executada, **entao** nenhum desses agregados ou seus casos de uso e introduzido.
4. **Dado** contratos de repositorio definidos em Domain, **quando** sua conformidade arquitetural e verificada, **entao** somente agregados-raiz possuem contratos de repositorio; entidades-filhas sao acessadas pelo agregado-raiz.

### Casos limite

- Factory recebe `null`, string vazia ou dados fora dos limites definidos pela regra atual.
- Um metodo de alteracao rejeita a mudanca; valores e colecoes anteriores permanecem iguais.
- Um agregado e criado sem itens e recebe posteriormente item valido ou nulo, conforme as regras existentes.
- Um Cart fechado recebe uma tentativa de adicionar item.
- Um consumidor tenta converter ou alterar uma colecao somente leitura.
- Um requisito do README demanda persistencia, identidade, autorizacao, transporte HTTP ou operacao externa; essa demanda nao deve ser implementada nesta feature.
- O tipo `Rating` e a propriedade correspondente em `Product` permanecem fora da refatoracao e sem alteracoes nesta feature.
- Os campos de auditoria sao declarados no Domain; nesta etapa suas propriedades podem nao ter valor atribuido e nao sao preenchidas por factories.

## Requisitos

### Requisitos funcionais

- **RF-001**: Os tipos concretos de entidade existentes em Domain devem ser instanciados por factories `Create` que retornem `Result` ou `Result<T>`.
- **RF-002**: Construtores de entidades e value objects dentro do escopo nao devem ser publicos; propriedades de estado nao devem expor setters publicos.
- **RF-003**: Cada entidade ou value object dentro do escopo deve validar suas regras de negocio existentes e retornar os erros de dominio correspondentes por meio do padrao Result.
- **RF-004**: Colecoes pertencentes a agregados devem ser mantidas por estado interno privado e expostas somente por contratos de leitura que nao permitam mutacao externa.
- **RF-005**: As operacoes existentes de Product, Cart e CartItem devem preservar suas regras de negocio documentadas, exceto ajustes de encapsulamento necessarios para proteger invariantes.
- **RF-006**: Cart deve referenciar seu proprietario por `CustomerId` do tipo Guid, sem introduzir o agregado Customer ou integrar identidade externa.
- **RF-007**: Cart deve representar explicitamente os estados `Active` e `Closed`, iniciar ativo, oferecer fechamento explicito e rejeitar adicoes de itens quando fechado.
- **RF-008**: Value objects dentro do escopo devem permanecer baseados em valor, imutaveis para consumidores e construidos por factories que validam suas regras existentes.
- **RF-009**: A camada Domain nao deve depender de Application, Infra.Data, Presentation, EF Core, PostgreSQL, Keycloak, Redis, RabbitMQ ou outros detalhes de infraestrutura.
- **RF-010**: A feature nao deve criar novos contextos, agregados de negocio, endpoints, persistencia, migracoes, autenticacao, autorizacao ou mensageria.
- **RF-011**: Nenhum arquivo de producao fora do projeto `src/DeveloperStore.Domain` deve ser alterado por esta feature.
- **RF-012**: Os contratos de repositorio definidos em Domain devem existir somente para agregados-raiz; entidades-filhas devem ser acessadas por meio do agregado-raiz.
- **RF-013**: Testes desta feature devem validar diretamente o comportamento do dominio, sem exigir banco de dados, API, Keycloak, Redis ou RabbitMQ.
- **RF-014**: A classe base `Entity` deve expor os contratos de auditoria `ICreatable`, `IUpdatable` e `IDeletable`, tornando esses dados disponiveis para todas as entidades sem implementar interceptors. `IUpdatable` e a forma canonica; `IUpdateble` nao sera usado.
- **RF-015**: Os contratos de auditoria devem conter propriedades de leitura; a atribuicao dos valores continua fora desta feature e sera implementada futuramente pela camada de Infraestrutura.
- **RF-016**: `ICreatable` deve expor `CreatedAt` como `DateTimeOffset` e `CreatedBy` como `Guid`; `IUpdatable` deve expor `UpdatedAt` como `DateTimeOffset?` e `UpdatedBy` como `Guid?`; `IDeletable` deve expor `DeletedAt` como `DateTimeOffset?` e `DeletedBy` como `Guid?`.
- **RF-017**: Os setters das propriedades de auditoria nao podem ser publicos; atribuicao sera encapsulada por mecanismos definidos nas classes concretas ou futuramente pelos interceptors de Infraestrutura.
- **RF-018**: Esta feature nao deve atribuir `CreatedAt` ou `CreatedBy` nas factories e nao deve acessar hora atual ou identidade; o preenchimento fica reservado aos interceptors futuros de Infraestrutura.

### Elementos-chave do Domain

- **Product**: produto de catalogo existente, com titulo, preco, descricao, categoria, imagem e comportamentos de validacao/alteracao atuais; sua propriedade `Rating` permanece inalterada e fora do escopo.
- **Cart**: carrinho existente, pertencente a um `CustomerId`, com data, estado `Active` ou `Closed` e itens, cujas mutacoes devem permanecer sob controle do agregado.
- **CartItem**: item existente do carrinho, com produto, quantidade, preco e comportamentos de validacao atuais.
- **Name e Address**: value objects existentes que representam dados por valor e validam suas regras atuais.
- **Rating**: tipo e propriedade atualmente existentes, explicitamente fora da refatoracao por nao haver regra correspondente em `docs/Readme.md`.
- **Result e DomainErrors**: abstracoes existentes para representar sucesso e falhas de dominio.
- **Contratos de repositorio e abstracoes compartilhadas**: interfaces, enums, resultados, erros e demais tipos de producao existentes no projeto Domain, sujeitos aos limites arquiteturais de `AGENTS.md`.
- **Auditoria**: `ICreatable`, `IUpdatable` e `IDeletable` sao contratos puros do Domain; interceptors, relacao com identidade autenticada e persistencia ficam para feature posterior.
- **Entity**: base comum de entidades; carrega os contratos de auditoria e deve fornecer propriedades privadas aos consumidores externos.

## Criterios de sucesso

### Resultados mensuraveis

- **CS-001**: 100% das entidades e value objects dentro do escopo podem ser criados por suas factories e nenhuma possui construtor publico.
- **CS-002**: 100% das propriedades de estado expostas por entidades e value objects dentro do escopo possuem setters nao publicos.
- **CS-003**: 100% das colecoes de agregados podem ser enumeradas externamente, mas nao alteradas por consumidores atraves da API publica do dominio.
- **CS-004**: Cada regra de validacao existente nos tipos refatorados possui ao menos um teste de sucesso e um teste de rejeicao correspondente.
- **CS-005**: Para cada comportamento rejeitado, os testes confirmam que o estado anterior do objeto nao mudou.
- **CS-006**: A lista de arquivos de producao alterados pela feature contem apenas arquivos sob `src/DeveloperStore.Domain`.
- **CS-007**: O projeto Domain continua sem referencias a outros projetos da solucao ou a bibliotecas de infraestrutura.
- **CS-008**: Nenhum contrato de repositorio do Domain oferece acesso direto a uma entidade filha.
- **CS-009**: O ciclo do Cart inicia em `Active`, permite fechamento explicito para `Closed` e rejeita a adicao de itens quando fechado.
- **CS-010**: 100% das entidades derivadas de `Entity` implementam os contratos de auditoria e 100% dessas propriedades possuem setters nao publicos.
- **CS-011**: A auditoria de cada entidade distingue corretamente campos obrigatorios de criacao e campos opcionais de atualizacao/exclusao, sem nenhum interceptor ou dependencia de Infraestrutura no Domain.

## Assumptions

- `AGENTS.md` define os limites arquiteturais e padroes de modelagem; `docs/Readme.md` e a fonte de regras de negocio.
- O escopo abrange os tipos de producao existentes no projeto Domain, incluindo Product, Cart, CartItem, Name, Address, contratos de repositorio, erros, enums e abstracoes compartilhadas; `Rating` e a propriedade correspondente em `Product` ficam explicitamente excluidos.
- `Cart.CustomerId` e um identificador Guid do Customer existente fora deste escopo; nao sera criado um agregado Customer nem integrado um provedor de identidade.
- O Domain oferecera o fechamento explicito do Cart, mas nao adicionara operacao para limpar itens nem implementara o fluxo de conversao para Order.
- Nao serao adicionadas regras novas de negocio nem alteradas regras existentes por inferencia. O comportamento atual, inclusive desconto/limites de quantidade documentados no codigo, e preservado nesta refatoracao.
- Este escopo pode exigir uma etapa posterior de integracao para alinhar Application, Infra.Data e Presentation caso APIs publicas do dominio precisem mudar. Essa etapa nao faz parte desta feature.
- Testes podem ser mantidos ou adicionados em um projeto de testes existente; essa excecao nao autoriza alterar codigo de producao fora de Domain.
- Nenhum banco, migracao ou servico externo e necessario para validar o dominio.
- Os campos de auditoria nao recebem valores nem relacoes com identidade nesta feature; apenas os contratos e suas propriedades privadas sao implementados no Domain.
