# Especificação de Funcionalidade: Entidades Ausentes na Camada de Domínio

**Branch da Feature**: `003-domain-missing-entities`  
**Criado em**: 2026-12-09  
**Status**: Rascunho  
**Entrada**: Descrição do usuário: "create a specification to implement inside domain layer the rest of the entities that are missing. - Output in pt-br"

## Clarificações

### Sessão 2026-12-09

- Q: O agregado `Product` existente deve ser alterado nesta feature para incluir controle de estoque (`available_quantity` e `reserved_quantity`)? → A: Não; manter `Product` inalterado nesta feature e implementar apenas as entidades ausentes (`Customer`, `Order`, `Payment`, `Shipping`).
- Q: Os novos agregados devem reutilizar os Value Objects `Name` e `Address` já existentes no domínio ou criar novos? → A: Reutilizar os Value Objects existentes (`Name` para nome do cliente; `Address` em `CustomerAddress` e como snapshot de entrega em `Order`).
- Q: Como o agregado `Customer` deve impor a regra que bloqueia a exclusão lógica quando existem pedidos ativos? → A: Validar no agregado via parâmetro explícito (`hasActiveOrders`) complementado por Domain Service se necessário, sem acoplar o agregado a repositórios.
- Q: Qual deve ser a cardinalidade entre `Order` e `Shipping`? → A: Relacionamento `1:N` entre `Order` e `Shipping`, permitindo novo envio de reposição quando o anterior estiver `LOST` ou `RETURNED`.
- Q: Como o método de pagamento em `Payment` deve ser modelado no domínio? → A: Enumeração de domínio fechada (`CreditCard`, `Pix`, `Boleto`).

## Cenários de Usuário e Testes *(obrigatório)*

### História de Usuário 1 - Perfil do Cliente, Endereços e Contatos (Prioridade: P1)

Como consumidor dos modelos de domínio, quero representar o cliente autenticado, seus endereços de entrega e seus contatos com regras de unicidade, principalidade e proteção de invariantes, para que nenhum perfil, endereço ou contato seja criado ou alterado em estado inválido.

**Por que esta prioridade**: O cliente é a entidade central que origina carrinhos, pedidos, pagamentos e entregas; sem ele e seus endereços/contatos validados, os demais fluxos de compra não possuem proprietário nem destino de entrega.

**Teste independente**: Pode ser testado isoladamente no domínio criando um cliente vinculado a um identificador de usuário do Keycloak, adicionando múltiplos endereços e contatos, promovendo um novo principal e validando que tentativas de estado inválido ou exclusão indevida são rejeitadas.

**Cenários de Aceitação**:

1. **Dado** um identificador válido de usuário do Keycloak e dados válidos de perfil, **quando** o perfil do cliente é criado, **então** o domínio retorna um cliente válido com campos de auditoria declarados e sem permitir alteração direta sem validação.
2. **Dado** um cliente ativo, **quando** o primeiro endereço de entrega e o primeiro contato são adicionados, **então** ambos podem ser definidos como principais (`is_principal = true`) e qualquer tentativa de adicionar um novo endereço ou contato como principal desmarca atomicamente o registro principal anterior.
3. **Dado** um cliente com apenas um endereço ou contato principal ativo, **quando** há tentativa de exclusão lógica desse único registro principal enquanto ativo, **então** o domínio bloqueia a operação até que outro registro seja promovido a principal.
4. **Dado** um cliente que possui pedidos ativos (`OPEN`, `PAYMENT_PROCESSING`, `AWAITING_PAYMENT`, `PAID` ou `SHIPPING`), **quando** há tentativa de exclusão lógica do perfil do cliente, **então** o domínio rejeita a operação.

---

### História de Usuário 2 - Pedido e Itens de Pedido (Prioridade: P1)

Como consumidor dos modelos de domínio, quero representar o pedido e seus itens com congelamento de preço e snapshot do endereço de entrega, além de um ciclo de vida controlado, para garantir integridade histórica e financeira da compra após o checkout.

**Por que esta prioridade**: O pedido formaliza a conversão do carrinho em compra, preserva os valores praticados no momento da aquisição e orquestra as transições para pagamento e envio.

**Teste independente**: Pode ser testado isoladamente criando um pedido a partir de um carrinho ativo com ao menos um item e um endereço principal, verificando a imutabilidade dos itens e do endereço após a criação e validando todas as transições de estado permitidas e proibidas.

**Cenários de Aceitação**:

1. **Dado** um carrinho ativo com ao menos um item válido e um cliente com endereço de entrega principal, **quando** o pedido é criado, **então** ele inicia no estado `OPEN`, calcula/consolida o valor total, congela o preço unitário em cada item do pedido e armazena um snapshot imutável do endereço de entrega.
2. **Dado** um carrinho sem itens ou um cliente sem endereço principal, **quando** há tentativa de criação do pedido, **então** o domínio rejeita a operação.
3. **Dado** um pedido já criado, **quando** há tentativa de editar seus itens ou seu endereço de entrega snapshot, **então** o modelo de domínio não permite a alteração.
4. **Dado** um pedido no estado `OPEN` ou `AWAITING_PAYMENT`, **quando** o cancelamento é solicitado, **então** o pedido transita para `CANCELED`; **quando** o pedido está em `PAYMENT_PROCESSING`, `PAID`, `SHIPPING` ou `COMPLETED`, **então** o cancelamento é bloqueado.

---

### História de Usuário 3 - Pagamento do Pedido (Prioridade: P2)

Como consumidor dos modelos de domínio, quero representar as transações de pagamento vinculadas a um pedido com chave de idempotência, método, status e histórico de tentativas, para assegurar que apenas pedidos pagos avancem para envio e que falhas sejam registradas.

**Por que esta prioridade**: O pagamento valida a liquidação financeira do pedido e impede que pedidos não aprovados entrem em preparação de entrega, mantendo rastreabilidade de recusas e reembolsos.

**Teste independente**: Pode ser testado isoladamente criando tentativas de pagamento para um pedido elegível (`OPEN` ou `AWAITING_PAYMENT`), simulando aprovação, aguardando pagamento assíncrono, recusa com motivo de falha e reembolso, validando as regras de cada transição.

**Cenários de Aceitação**:

1. **Dado** um pedido elegível (`OPEN` ou `AWAITING_PAYMENT`) com valor total maior que zero, **quando** uma tentativa de pagamento é criada com método válido e chave de idempotência única, **então** o registro é iniciado de forma válida e associado ao pedido.
2. **Dado** uma tentativa de pagamento em processamento ou aguardando pagamento, **quando** o gateway aprova a transação, **então** o pagamento transita para `APPROVED`, registra o identificador da transação do gateway e habilita o pedido para avançar ao estado `PAID`.
3. **Dado** uma tentativa de pagamento recusada pelo gateway, **quando** a recusa é registrada, **então** o pagamento transita para `REFUSED` com o respectivo motivo de falha, preservando o histórico de tentativas no pedido.
4. **Dado** um pagamento aprovado, **quando** ocorre reembolso por devolução ou extravio da entrega, **então** o pagamento pode transitar para `REFUNDED`.

---

### História de Usuário 4 - Envio e Rastreamento da Entrega (Prioridade: P2)

Como consumidor dos modelos de domínio, quero representar o envio de pedidos pagos com transportadora, código de rastreio e estados de entrega, para acompanhar a expedição até a conclusão do pedido ou tratar ocorrências logísticas.

**Por que esta prioridade**: O envio conclui o ciclo de vida do pedido após o pagamento aprovado, garantindo que nenhum despacho ocorra sem dados mínimos de rastreamento.

**Teste independente**: Pode ser testado isoladamente inicializando um envio em `PREPARING` para um pedido pago, tentando despachar sem transportadora ou código de rastreio (falha esperada), despachando com dados válidos e avançando para entrega concluída, falha de tentativa, devolução ou extravio.

**Cenários de Aceitação**:

1. **Dado** um pedido com pagamento aprovado (`PAID`), **quando** o registro de envio é inicializado, **então** ele começa no estado `PREPARING`.
2. **Dado** um envio no estado `PREPARING`, **quando** há tentativa de marcá-lo como `SHIPPED` sem transportadora (`carrier`) ou código de rastreio (`tracking_code`), **então** o domínio rejeita a transição.
3. **Dado** um envio em `PREPARING` com transportadora e código de rastreio válidos, **quando** o despacho é confirmado, **então** o envio transita para `SHIPPED` com registro de `shipped_at`.
4. **Dado** um envio em `SHIPPED` ou `DELIVERY_ATTEMPT_FAILED`, **quando** a entrega é confirmada, **então** o envio transita para `DELIVERED` com registro de `delivered_at`; **quando** ocorre falha na entrega, devolução ou extravio, **então** o envio transita respectivamente para `DELIVERY_ATTEMPT_FAILED`, `RETURNED` ou `LOST`.

---

### História de Usuário 5 - Isolamento e Conformidade da Camada de Domínio (Prioridade: P1)

Como equipe mantenedora da arquitetura, quero que todas as novas entidades, objetos de valor, erros, enumerações e contratos de repositório sejam implementados exclusivamente na camada de Domínio sem dependências externas, para preservar o desacoplamento da Arquitetura Limpa.

**Por que esta prioridade**: Garantir o isolamento arquitetural evita retrabalho nas camadas de aplicação, infraestrutura e apresentação, mantendo as regras de negócio puras e testáveis.

**Teste independente**: Pode ser verificado inspecionando as referências do projeto de domínio, os contratos públicos expostos e a execução da suíte de testes unitários de domínio sem banco de dados, filas ou provedores externos.

**Cenários de Aceitação**:

1. **Dado** a implementação das entidades ausentes na camada de Domínio, **quando** as dependências do projeto de domínio são inspecionadas, **então** não há referência a Application, Infra.Data, Infra.Messaging, Presentation ou bibliotecas de persistência/mensageria/autenticação.
2. **Dado** os novos agregados-raiz (`Customer`, `Order`, `Payment`, `Shipping`), **quando** os contratos de repositório são verificados, **então** apenas agregados-raiz possuem interfaces de repositório no domínio; entidades-filhas (`CustomerAddress`, `CustomerContact`, `OrderItem`) são gerenciadas exclusivamente pelos respectivos agregados-raiz.
3. **Dado** as demais camadas de produção da solução, **quando** esta feature é concluída, **então** nenhuma camada de produção além de `DeveloperStore.Domain` é alterada.

---

### Casos de Borda

- Tentativa de criar `Customer` com `keycloak_user_id` vazio ou dados obrigatórios de nome/e-mail ausentes ou inválidos.
- Tentativa de definir dois endereços ou dois contatos como `is_principal = true` simultaneamente no mesmo cliente.
- Tentativa de criar `Order` com `total_amount <= 0`, lista de itens vazia, quantidade de item `<= 0` ou preço unitário `<= 0`.
- Tentativa de transição inválida no ciclo de vida de `Order` (ex.: `OPEN` diretamente para `COMPLETED`, ou `CANCELED` para `PAID`).
- Tentativa de criar `Payment` com `amount <= 0` ou `idempotency_key` vazia/nula.
- Tentativa de registrar recusa de `Payment` sem informar o motivo da falha (`failure_reason`).
- Tentativa de despachar `Shipping` com `carrier` ou `tracking_code` vazios/nulos, ou marcar como `DELIVERED` antes de ter sido `SHIPPED`.

## Requisitos *(obrigatório)*

### Requisitos Funcionais

- **FR-001**: O sistema DEVE implementar na camada de Domínio o agregado-raiz `Customer` (reutilizando o Value Object `Name`) e suas entidades-filhas `CustomerAddress` (reutilizando o Value Object `Address`) e `CustomerContact`, garantindo que cada `keycloak_user_id` represente o vínculo de identidade derivado do Keycloak, sem armazenar credenciais ou aceitar identidade do ator via corpo de requisição.
- **FR-002**: O agregado `Customer` DEVE permitir múltiplos endereços e contatos, assegurando que no máximo um endereço ativo e um contato ativo possuam `is_principal = true`, desmarcando atomicamente o anterior quando um novo principal for promovido.
- **FR-003**: O agregado `Customer` DEVE impedir a exclusão lógica do único endereço ou contato principal ativo e impedir a exclusão lógica do cliente enquanto houver pedidos em estados ativos (`OPEN`, `PAYMENT_PROCESSING`, `AWAITING_PAYMENT`, `PAID`, `SHIPPING`), validando essa condição no domínio por meio de parâmetro explícito no agregado (complementado por Domain Service quando necessário, sem acoplar o agregado a repositórios).
- **FR-004**: O sistema DEVE implementar na camada de Domínio o agregado-raiz `Order`, sua entidade-filha `OrderItem` e o snapshot imutável do endereço de entrega utilizando o Value Object `Address`, vinculando o pedido ao `CustomerId` e ao `CartId` de origem.
- **FR-005**: O agregado `Order` DEVE validar que existe ao menos um item com quantidade e preço unitário positivos, congelar o `unit_price` nos itens e o endereço de entrega no momento da criação, e impedir mutação posterior dos itens ou do endereço.
- **FR-006**: O agregado `Order` DEVE controlar as transições do seu ciclo de vida (`OPEN`, `PAYMENT_PROCESSING`, `AWAITING_PAYMENT`, `PAID`, `SHIPPING`, `COMPLETED`, `CANCELED`), permitindo cancelamento apenas a partir de `OPEN` ou `AWAITING_PAYMENT`.
- **FR-007**: O sistema DEVE implementar na camada de Domínio a entidade/agregado `Payment` associada ao `OrderId`, exigindo `idempotency_key` única e não vazia, método de pagamento em enumeração fechada (`CreditCard`, `Pix`, `Boleto`), valor positivo e controle de estados (`PENDING`/`PROCESSING`, `AWAITING_PAYMENT`, `APPROVED`, `REFUSED`, `REFUNDED`), preservando histórico de tentativas recusadas com motivo da falha.
- **FR-008**: O sistema DEVE implementar na camada de Domínio a entidade/agregado `Shipping` associada ao `OrderId` (em relacionamento `1:N` para preservar histórico e permitir envio de reposição após `RETURNED` ou `LOST`), iniciando em `PREPARING` após pagamento aprovado e controlando transições para `SHIPPED` (exigindo `carrier` e `tracking_code` válidos e registrando `shipped_at`), `DELIVERY_ATTEMPT_FAILED`, `DELIVERED` (registrando `delivered_at`), `RETURNED` e `LOST`.
- **FR-009**: Todas as novas entidades DEVEM herdar os contratos e campos de auditoria do domínio (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `DeletedAt`, `DeletedBy`), sem atribuir automaticamente tais valores dentro da camada de Domínio.
- **FR-010**: Todas as novas entidades e objetos de valor DEVEM encapsular suas invariantes sem construtores públicos nem setters públicos, utilizando métodos de fábrica (`Create`) e métodos comportamentais que retornam `Result` / `Result<T>` com erros explícitos em `DomainErrors`.
- **FR-011**: O sistema DEVE definir na camada de Domínio apenas os contratos de repositório para os novos agregados-raiz (`ICustomerRepository`, `IOrderRepository`, `IPaymentRepository`, `IShippingRepository`), com métodos assíncronos terminados em `Async` aceitando `CancellationToken`.
- **FR-012**: Escopo de camadas (feature restrita à camada de Domínio):
  - **Camadas incluídas**: `DeveloperStore.Domain` (produção) e `DeveloperStore.Domain.Tests` (testes unitários).
  - **Camadas excluídas**: `DeveloperStore.Application`, `DeveloperStore.Infra.Data`, `DeveloperStore.Infra.Messaging`, `DeveloperStore.Presentation.Api` e `DeveloperStore.Presentation.Endpoints`.
  - **Infraestrutura / Testcontainers**: Não aplicável a esta feature por se tratar de implementação exclusiva de modelo de domínio puro; a integração com PostgreSQL, RabbitMQ, Redis e Testcontainers permanece sob responsabilidade de features futuras da camada de infraestrutura.
- **FR-013**: Regras de propriedade (Ownership) aplicáveis ao domínio: o modelo deve preservar os vínculos de propriedade (`keycloak_user_id` em `Customer` e `CustomerId` em `Order`) para que as camadas superiores apliquem a restrição de que usuários com papel `Customer` acessem e gerenciem apenas seus próprios perfis, endereços, contatos, pedidos e pagamentos.

### Entidades-Chave *(incluir se a funcionalidade envolver dados)*

- **Customer**: Agregado-raiz que representa o perfil do cliente vinculado a um `keycloak_user_id` único entre ativos, contendo nome completo, e-mail, telefone e coleções protegidas de endereços e contatos, além de metadados de auditoria.
- **CustomerAddress**: Entidade-filha pertencente a `Customer`, representando um endereço de entrega com indicador `is_principal` e auditoria.
- **CustomerContact**: Entidade-filha pertencente a `Customer`, representando um meio de contato do cliente com indicador `is_principal` e auditoria.
- **Order**: Agregado-raiz que representa a compra originada de um `CartId` para um `CustomerId`, contendo snapshot imutável do endereço de entrega, `total_amount`, `status` do ciclo de vida, coleção protegida de `OrderItem` e auditoria.
- **OrderItem**: Entidade-filha pertencente a `Order`, registrando `ProductId`, `quantity` e o `unit_price` congelado no momento da criação do pedido.
- **Payment**: Agregado-raiz vinculado a um `OrderId` (`1:N` com `Order`), registrando `idempotency_key`, método de pagamento, `amount`, `status`, `gateway_transaction_id`, `failure_reason` e auditoria.
- **Shipping**: Agregado-raiz vinculado a um `OrderId` (`1:N` com `Order` para suportar reenvios), registrando `carrier`, `tracking_code`, `status`, `shipped_at`, `delivered_at` e auditoria.

## Critérios de Sucesso *(obrigatório)*

### Resultados Mensuráveis

- **SC-001**: 100% das entidades ausentes descritas no modelo de dados da API (`Customer`, `CustomerAddress`, `CustomerContact`, `Order`, `OrderItem`, `Payment`, `Shipping`) possuem comportamento de criação, alteração e proteção de invariantes validados por testes unitários de domínio sem dependências externas.
- **SC-002**: 100% das invariantes e transições inválidas documentadas (como exclusão de único principal, cancelamento de pedido já pago/em envio, despacho sem transportadora/rastreio e pagamento sem idempotência) são rejeitadas de forma determinística sem corromper o estado prévio do agregado.
- **SC-003**: 0 dependências externas de persistência, mensageria, apresentação ou provedor de identidade são adicionadas ao projeto de Domínio, e 0 arquivos de produção fora da camada de Domínio são modificados.
- **SC-004**: 100% dos novos testes unitários na camada de Domínio executam e passam em tempo inferior a 5 segundos em execução local isolada.

## Premissas

- As entidades `Product`, `Cart` e `CartItem` já foram implementadas/refatoradas na feature anterior (`002-domain-only-refactor`) e permanecem inalteradas nesta feature, servindo como base existente na camada de Domínio.
- A identidade do usuário autenticado (`keycloak_user_id`) é fornecida externamente pelo Keycloak e repassada ao domínio pelas camadas consumidoras futuras; o domínio apenas referencia o identificador e valida sua obrigatoriedade.
- O controle de reserva de estoque em `Product` (`available_quantity` e `reserved_quantity`) e a persistência/mapeamento serão tratados em evolução posterior, fora do escopo desta feature.
- O preenchimento efetivo dos campos de auditoria (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `DeletedAt`, `DeletedBy`) ocorrerá na camada de Infraestrutura.
