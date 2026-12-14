# DeveloperStore API

API REST desenvolvida em .NET 10 para gerenciamento de uma loja virtual.

## Observação
Este projeto foi criado e está sendo mantido com auxílio de IA.

## 🚀 Tecnologias

- .NET 10
- PostgreSQL
- Docker
- Entity Framework Core
- Keycloak
- Serilog e Seq

## 📋 Pré-requisitos

- [Docker](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (opcional, apenas para desenvolvimento)

## 🏃 Como Executar

1. Clone o repositório:

```bash
cd DeveloperStore
```

2. Execute os containers com Docker Compose:

```bash
docker-compose up -d
```

3. Aplique a migração:

```bash
dotnet ef database update --project src/DeveloperStore.Infra.Data/DeveloperStore.Infra.Data.csproj --startup-project src/DeveloperStore.Presentation.Api/DeveloperStore.Presentation.Api.csproj
```

4. Inicie a API:

```bash
dotnet run --project src/DeveloperStore.Presentation.Api/DeveloperStore.Presentation.Api.csproj --launch-profile http
```

5. Acesse os serviços:
- API: http://localhost:5000/swagger
- pgAdmin: http://localhost:5050
  - Email: admin@admin.com
  - Senha: admin
- Keycloak: http://localhost:8080
  - Usuário: admin
  - Senha: admin
- Seq: http://localhost:8081

## Configuração do Keycloak

Antes de autenticar pela API ou pelo Swagger, crie o realm e o cliente no console administrativo do Keycloak.

### 1. Acessar o console administrativo

1. Acesse http://localhost:8080/admin.
2. Entre com:
   - Usuário: `admin`
   - Senha: `admin`

### 2. Criar o realm

1. Abra o seletor de realm no canto superior esquerdo.
2. Selecione **Create realm**.
3. Defina o nome como `developerstore-realm`.
4. Salve o realm.

O nome deve corresponder ao segmento da URL configurado em [appsettings.json](src/DeveloperStore.Presentation.Api/appsettings.json):

```text
http://localhost:8080/realms/developerstore-realm
```

### 3. Criar um usuário de teste

1. Dentro de `developerstore-realm`, acesse **Users**.
2. Clique em **Add user**.
3. Informe o username e demais campos desejados.
4. Clique em **Create**.
5. Na aba **Credentials**, clique em **Set password**.
6. Informe uma senha e desative **Temporary**.
7. Confirme a alteração.

### 4. Criar o cliente OAuth

1. Acesse **Clients** e clique em **Create client**.
2. Configure:
   - Client type: `OpenID Connect`
   - Client ID: `developerstore-client`
3. Na tela de configuração, habilite:
   - **Standard flow**
   - **Client authentication**
4. Desabilite flows não necessários, como o **Direct access grants**.
5. Em **Valid redirect URIs**, adicione:

```text
http://localhost:5000/swagger/oauth2-redirect.html
```

6. Em **Web origins**, adicione:

```text
http://localhost:5000
```

7. Salve as alterações.
8. Na aba **Credentials**, copie o valor de **Client secret**.

### 5. Configurar o appsettings

O projeto já contém a configuração usada pelo Swagger e pela validação dos tokens em [appsettings.json](src/DeveloperStore.Presentation.Api/appsettings.json):

```json
"Keycloak": {
  "AuthorizationUrl": "http://localhost:8080/realms/developerstore-realm/protocol/openid-connect/auth",
  "TokenUrl": "http://localhost:8080/realms/developerstore-realm/protocol/openid-connect/token",
  "ClientId": "developerstore-client",
  "ClientSecret": ""
},
"Authentication": {
  "MetadataAddress": "http://localhost:8080/realms/developerstore-realm/.well-known/openid-configuration",
  "ValidIssuer": "http://localhost:8080/realms/developerstore-realm",
  "Audience": "account"
}
```

Quando executar a API em outras URLs ou portas:

- Atualize `Valid redirect URIs` no cliente do Keycloak.
- Atualize `Web origins`.
- Atualize `AuthorizationUrl`, `TokenUrl`, `MetadataAddress` e `ValidIssuer`.
- Mantenha `ClientId` igual ao ID configurado no Keycloak.
- Configure `ClientSecret` com o segredo do cliente confidencial criado no Keycloak.
- Não versionar o segredo real em `appsettings.json`.
- Para ambientes locais, utilize `appsettings.Development.json`.
- Para ambientes de execução, configure a variável de ambiente:

```bash
set Keycloak__ClientSecret=<client-secret-copiado-do-keycloak>
```

Em PowerShell:

```powershell
$env:Keycloak__ClientSecret = "<client-secret-copiado-do-keycloak>"
```

### 6. Autenticar pelo Swagger

1. Acesse http://localhost:5000/swagger.
2. Clique em **Authorize**.
3. Selecione os scopes `openid` e `profile`.
4. Clique em **Authorize** e faça login no Keycloak.
5. Retorne ao Swagger e execute um endpoint protegido.

O Swagger envia o `ClientSecret` configurado ao solicitar o token. O cliente no Keycloak deve estar configurado como confidencial.

### 7. Validar o token

Confirme que o token recebido apresenta:

- `iss` igual a `http://localhost:8080/realms/developerstore-realm`.
- `aud` compatível com `account` ou com a audience configurada para a API.
- `sub` associado ao usuário criado no Keycloak.
- Requisições sem token retornam `401`.

## 🛠️ Configuração do pgAdmin

1. Acesse http://localhost:5050
2. Login com as credenciais acima
3. Clique em "Add New Server"
4. Na aba "General":
   - Name: DeveloperStore
5. Na aba "Connection":
   - Host: postgres
   - Port: 5432
   - Database: developerstore
   - Username: postgres
   - Password: postgres

## 🛑 Para Parar a Aplicação

bash

docker-compose down

## 📝 Licença

Este projeto está sob a licença MIT.
