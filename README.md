# AuthTemplate

Um template de autenticação e autorização pronto para produção, construído com **.NET 10** e **C#**, seguindo **Clean Architecture** e um padrão **CQRS implementado manualmente**.

A solução foi projetada para ser reutilizada como ponto de partida de projetos futuros nos quais a autenticação e a autorização já estejam resolvidas.

---

## Visão geral

O AuthTemplate combina quatro ideias centrais:

- **Clean Architecture** — o código é dividido em camadas concêntricas. As camadas internas (Domain, Application) contêm as regras de negócio e as abstrações e nunca dependem das camadas externas (Infrastructure, CrossCutting, Api). As dependências sempre apontam para dentro, o que mantém o núcleo testável e independente de frameworks.
- **CQRS manual** — comandos (alterações de estado) e queries (leituras) são despachados por dispatchers próprios e por um pipeline configurável de behaviors. Nenhuma biblioteca de mediator de terceiros é utilizada.
- **Permissões dinâmicas** — as permissões são armazenadas no banco de dados e podem ser criadas, atribuídas a perfis (roles) ou concedidas diretamente a usuários sem alterar código. Os endpoints são protegidos com `RequirePermission("Resource.Action")`.
- **Autenticação JWT** — construída sobre o ASP.NET Core Identity, com access tokens e refresh tokens rotativos.

---

## Arquitetura

| Camada | Projeto | Responsabilidade |
|--------|---------|------------------|
| Domain | `AuthTemplate.Domain` | Entidades, value objects, enums, eventos de domínio e exceções de domínio. Núcleo de negócio puro, sem dependência de outros projetos. |
| Application | `AuthTemplate.Application` | Casos de uso como comandos/queries, handlers, validators, behaviors de pipeline, DTOs, responses e **todas as interfaces de repositórios/serviços**. Não conhece EF Core, Identity, JWT ou HttpContext. |
| Infrastructure | `AuthTemplate.Infrastructure` | Implementa as interfaces da camada Application: `DbContext` do EF Core, ASP.NET Core Identity, geração de JWT, repositórios, UnitOfWork e seed. |
| CrossCutting | `AuthTemplate.CrossCutting` | Camada de composição. Configura a injeção de dependência, os dispatchers de CQRS e os behaviors de pipeline, a configuração de JWT, o Swagger e o FluentValidation. Hospeda os serviços de contexto de requisição ligados ao HttpContext. |
| Api | `AuthTemplate.Api` | Endpoints de Minimal API agrupados por módulo, middlewares, endpoint filters e `Program`. Não contém regras de negócio. |
| Testes de Integração | `AuthTemplate.Integration` | Testes ponta a ponta sobre o pipeline real usando `WebApplicationFactory` e um banco SQLite isolado. |

---

## Fluxo de dependências

```
Domain
  ↑
Application
  ↑
Infrastructure
  ↑
CrossCutting
  ↑
Api
```

Referências entre projetos:

```
Application     → Domain
Infrastructure  → Application (+ Domain transitivamente)
CrossCutting    → Infrastructure (+ Application, Domain transitivamente)
Api             → CrossCutting (+ todos transitivamente)
Integration     → Api
```

As camadas internas definem interfaces; as camadas externas as implementam e são conectadas em tempo de execução via injeção de dependência (Princípio da Inversão de Dependência).

---

## Árvore de diretórios completa

```
AuthTemplate/
├── AuthTemplate.slnx
├── README.md
├── DECISIONS.md
├── .gitignore
├── .env.example
├── Dockerfile
├── docker-compose.yml
├── src/
│   ├── AuthTemplate.Domain/
│   │   ├── Common/                 (Entity, ValueObject, IAuditableEntity)
│   │   ├── Entities/               (User, Role, Permission, RolePermission, UserPermission, RefreshToken)
│   │   ├── Enums/                  (TokenType, PermissionAssignmentType)
│   │   ├── Events/                 (IDomainEvent, UserRegisteredDomainEvent, ...)
│   │   ├── Exceptions/             (DomainException, InvalidEmailException, ...)
│   │   └── ValueObjects/           (Email, PermissionName)
│   │
│   ├── AuthTemplate.Application/
│   │   ├── Common/
│   │   │   ├── Behaviors/          (ValidationBehavior, LoggingBehavior, TransactionBehavior)
│   │   │   ├── Cqrs/               (ICommand, IQuery, handlers, dispatchers, IPipelineBehavior, Unit)
│   │   │   ├── Dtos/               (UserDto, RoleDto, PermissionDto)
│   │   │   ├── Exceptions/         (ValidationException, NotFoundException, ConflictException, ...)
│   │   │   ├── Interfaces/         (contratos de repositórios + serviços)
│   │   │   ├── Mappings/           (extensões de mapeamento)
│   │   │   ├── Models/             (Result, AccessTokenResult, RefreshTokenResult)
│   │   │   └── Responses/          (SuccessResponse, ErrorResponse, ValidationErrorResponse, PagedResult)
│   │   └── Features/
│   │       ├── Authentication/     (Register, Login, RefreshToken, Logout, ChangePassword,
│   │       │                        ForgotPassword, ResetPassword, ChangeEmail, ConfirmEmail, RevokeToken)
│   │       ├── Users/              (GetUsers, GetUserById, GetCurrentUser, AssignRoleToUser, GrantPermissionToUser)
│   │       ├── Roles/              (CreateRole, GetRoles, AssignPermissionToRole)
│   │       └── Permissions/        (CreatePermission, GetPermissions)
│   │
│   ├── AuthTemplate.Infrastructure/
│   │   ├── Identity/               (IdentityService, JwtTokenService, JwtSettings, ApplicationPermissions)
│   │   ├── Persistence/            (AppDbContext, UnitOfWork, Configurations/, Migrations/, Seed/)
│   │   ├── Repositories/           (repositórios de User/Role/Permission/RefreshToken)
│   │   ├── Services/               (DateTimeProvider, PermissionService)
│   │   └── DependencyInjection.cs
│   │
│   ├── AuthTemplate.CrossCutting/
│   │   ├── Configurations/         (RequestConstants)
│   │   ├── Cqrs/                   (CommandDispatcher, QueryDispatcher, registro)
│   │   ├── Extensions/             (registro de Jwt, Swagger, FluentValidation)
│   │   ├── Services/               (CurrentUserService, RequestContextService)
│   │   └── DependencyInjection.cs
│   │
│   └── AuthTemplate.Api/
│       ├── Endpoints/              (AuthEndpoints, UserEndpoints, RoleEndpoints, PermissionEndpoints)
│       ├── Extensions/             (RequirePermission, pipeline + inicialização do banco)
│       ├── Filters/               (PermissionEndpointFilter)
│       ├── Middlewares/           (GlobalException, ResponseStandardization, CorrelationId, Logging)
│       ├── appsettings.json
│       └── Program.cs
│
└── tests/
    └── AuthTemplate.Integration/   (CustomWebApplicationFactory + testes de autenticação/autorização)
```

---

## Fluxo de uma requisição

```
Endpoint de Minimal API
    ↓  monta um Command ou Query
ICommandDispatcher / IQueryDispatcher
    ↓  reflection resolve o handler e os behaviors do pipeline
ValidationBehavior → LoggingBehavior → TransactionBehavior
    ↓
Handler do Command / Query
    ↓
Interfaces de repositórios e serviços
    ↓
Implementações da Infrastructure (Identity, JWT, EF Core)
    ↓
Entity Framework Core
    ↓
Banco de dados (SQL Server)
```

- O **ValidationBehavior** executa os validators do FluentValidation e lança uma `ValidationException` (traduzida para HTTP 400) em caso de falha.
- O **LoggingBehavior** registra o nome da requisição, o tempo decorrido e o correlation id.
- O **TransactionBehavior** envolve **somente os comandos** em uma transação de banco de dados e faz commit em caso de sucesso.

---

## Executando localmente

Pré-requisitos: **.NET 10 SDK** e uma instância de **SQL Server** acessível (atualize a connection string antes — veja [Configuração do banco de dados](#configuração-do-banco-de-dados)).

```bash
dotnet restore
dotnet build
dotnet run --project src/AuthTemplate.Api
```

Na inicialização, a API aplica as migrations do EF Core e faz o seed das permissões padrão, do perfil `Administrator` e de um usuário administrador padrão.

O Swagger UI fica disponível no ambiente `Development` em `https://localhost:<porta>/swagger`.

Para executar os testes:

```bash
dotnet test
```

---

## Executando com Docker

O `docker-compose.yml` fornecido sobe a API e um container de SQL Server. A configuração é fornecida por variáveis de ambiente (veja `.env.example`).

```bash
docker compose up
```

A API é exposta em `http://localhost:8080` (Swagger em `http://localhost:8080/swagger`). O SQL Server é exposto em `localhost:1433`.

---

## Configuração do banco de dados

### Alterando a connection string

A connection string fica em `ConnectionStrings:Default`:

- Localmente: edite `src/AuthTemplate.Api/appsettings.json`.
- No Docker: defina a variável de ambiente `ConnectionStrings__Default` (já configurada no `docker-compose.yml`).

### Trocando de SQL Server para PostgreSQL

O registro da camada de persistência está isolado no método `AddPersistence`, em `src/AuthTemplate.Infrastructure/DependencyInjection.cs`. Para trocar de provider:

1. Adicione o pacote do provider ao `AuthTemplate.Infrastructure`:
   ```bash
   dotnet add src/AuthTemplate.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
   ```
2. Substitua `options.UseSqlServer(connectionString)` por `options.UseNpgsql(connectionString)` em `AddPersistence` (e atualize a factory de design-time `AppDbContextFactory`).
3. Atualize a connection string e gere novamente as migrations:
   ```bash
   dotnet ef migrations add InitialPostgres --project src/AuthTemplate.Infrastructure --startup-project src/AuthTemplate.Infrastructure --output-dir Persistence/Migrations
   ```

Nenhuma regra de negócio depende de um provider específico — apenas as duas linhas acima mudam.

---

## Autenticação

A autenticação é construída sobre o **ASP.NET Core Identity** e tokens **JWT Bearer**.

- **Access token JWT** — de curta duração, assinado com a chave simétrica de `Jwt:Secret`. Carrega o id do usuário, e-mail, nome de usuário, claims de perfil (roles) e claims de permissão.
- **Refresh token** — de longa duração, aleatório e armazenado no banco de dados (tabela `RefreshTokens`). O refresh rotaciona o token: o antigo é revogado e vinculado ao seu substituto.
- **Identity** — gerencia o hashing de senhas, lockout e os tokens seguros usados para confirmação de e-mail, redefinição de senha e troca de e-mail.
- **Roles** — perfis padrão do Identity (`Role : IdentityRole<Guid>`), estendidos com uma descrição e uma coleção de permissões.
- **Permissões** — veja a próxima seção.

Endpoints disponíveis (`/api/auth`): `register`, `login`, `refresh-token`, `logout`, `revoke-token`, `change-password`, `forgot-password`, `reset-password`, `change-email`, `confirm-email`.

> Como o template é distribuído sem um provedor de e-mail, o `forgot-password` retorna o token de redefinição gerado na própria resposta, para que o fluxo possa ser exercitado de ponta a ponta. Substitua isso por uma integração de envio de e-mail em um projeto real.

---

## Permissões dinâmicas

A autorização é baseada em permissões e totalmente orientada a dados. O modelo é:

- **Permission** — uma capacidade nomeada, como `Users.Create`, armazenada na tabela `Permissions`.
- **RolePermission** — vincula uma permissão a um perfil. Todo usuário no perfil herda a permissão.
- **UserPermission** — concede uma permissão diretamente a um único usuário, independentemente de perfis.

Um usuário está autorizado para uma permissão se ela for concedida por **qualquer** um de seus perfis **ou** diretamente. A verificação é feita contra o banco de dados em `PermissionRepository.UserHasPermissionAsync`.

### Criando novas permissões

As permissões não exigem alteração de código. Crie-as pela API:

```
POST /api/permissions
{
  "name": "Products.Create",
  "description": "Create products.",
  "group": "Products"
}
```

Em seguida, atribua-as:

```
POST /api/roles/{roleId}/permissions      { "permissionName": "Products.Create" }
POST /api/users/{userId}/permissions       { "permissionName": "Products.Create" }
```

Você também pode inserir registros diretamente nas tabelas `Permissions`, `RolePermissions` e `UserPermissions`.

### Protegendo endpoints futuros

Proteja qualquer endpoint com o nome da permissão — mesmo uma que ainda não exista:

```csharp
group.MapPost("/", async (CreateProductCommand command, ICommandDispatcher dispatcher, CancellationToken ct) =>
        Results.Ok(await dispatcher.Dispatch(command, ct)))
    .RequirePermission("Products.Create");
```

O `RequirePermission` retorna `401` quando a requisição não está autenticada e `403` quando o usuário autenticado não possui a permissão.

---

## Adicionando novas funcionalidades

Uma funcionalidade é uma fatia vertical: um command/query, seu handler e seu validator.

**1. Command**

```csharp
public sealed record CreateProductCommand(string Name, decimal Price) : ICommand<ProductDto>;
```

**2. Validator** (executado automaticamente pelo `ValidationBehavior`)

```csharp
public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(128);
        RuleFor(command => command.Price).GreaterThan(0);
    }
}
```

**3. Handler**

```csharp
public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _products;

    public CreateProductCommandHandler(IProductRepository products) => _products = products;

    public async Task<ProductDto> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(command.Name, command.Price);
        await _products.AddAsync(product, cancellationToken);
        return product.ToDto();
    }
}
```

**4. Query**

```csharp
public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductDto>;
```

**5. Grupo de endpoints**

```csharp
public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapPost("/", async (CreateProductCommand command, ICommandDispatcher dispatcher, CancellationToken ct) =>
                Results.Ok(await dispatcher.Dispatch(command, ct)))
            .RequirePermission("Products.Create")
            .WithSummary("Create a product.");

        return app;
    }
}
```

Registre o grupo em `EndpointRouteBuilderExtensions.MapApiEndpoints`. Handlers e validators são descobertos automaticamente por varredura de assembly (assembly scanning) — nenhum registro manual é necessário.

---

## Respostas padronizadas

Toda resposta JSON em `/api` é padronizada:

- Corpos de sucesso (2xx) são encapsulados pelo `ResponseStandardizationMiddleware` em `SuccessResponse<T>`:
  ```json
  { "success": true, "data": { }, "correlationId": "…", "timestampUtc": "…" }
  ```
- Erros são produzidos pelo `GlobalExceptionMiddleware` como `ErrorResponse`, e falhas de validação como `ValidationErrorResponse`:
  ```json
  { "success": false, "status": 400, "title": "Validation failed.", "errors": { "email": ["…"] }, "correlationId": "…" }
  ```

Outros middlewares: `CorrelationIdMiddleware` (atribui/propaga o `X-Correlation-ID`) e `LoggingMiddleware` (log estruturado das requisições).

---

## Renomeando o template

Para transformar o `AuthTemplate` em outro projeto (por exemplo `MyCompany`), renomeie a solução, os projetos, os namespaces, os assembly names, os root namespaces e as referências no Docker/appsettings.

```
AuthTemplate.Domain          →  MyCompany.Domain
AuthTemplate.Application      →  MyCompany.Application
AuthTemplate.Infrastructure   →  MyCompany.Infrastructure
AuthTemplate.CrossCutting     →  MyCompany.CrossCutting
AuthTemplate.Api              →  MyCompany.Api
AuthTemplate.Integration      →  MyCompany.Integration
```

### Usando o Visual Studio

1. Renomeie cada projeto no **Solution Explorer** (isso atualiza o nome do arquivo de projeto).
2. Para cada projeto, abra **Properties → Application** (ou edite o `.csproj`) e atualize **Assembly name** e **Default namespace / Root namespace** caso você os tenha fixado (este template usa os valores padrão, então renomear o projeto é suficiente).
3. Selecione o namespace raiz `AuthTemplate` e use **Rename** (Ctrl+R, Ctrl+R) com *Apply to all* para atualizar com segurança todas as referências de namespace.
4. Renomeie o arquivo de solução no Solution Explorer.

### Usando o JetBrains Rider

1. Clique com o botão direito na solução → **Rename** para alterar o nome da solução.
2. Clique com o botão direito em cada projeto → **Rename**; habilite *Rename namespace* para que o Rider atualize pastas e namespaces juntos.
3. Selecione o namespace de nível superior `AuthTemplate` e use **Refactor → Rename** para propagar o novo namespace raiz por toda a solução.

### Renomeação manual / por script

1. Substitua a string `AuthTemplate` por `MyCompany` em todos os arquivos (`.cs`, `.csproj`, `.slnx`, `Dockerfile`, `docker-compose.yml`, `appsettings.json`).
2. Renomeie as pastas dos projetos e os arquivos `.csproj`, depois atualize os caminhos dos projetos dentro do `AuthTemplate.slnx`.
3. Renomeie o próprio arquivo `.slnx`.
4. Atualize `AssemblyName` / `RootNamespace` apenas se você adicionar valores explícitos (os padrões seguem o nome do projeto).
5. Execute `dotnet build` e `dotnet test` para confirmar que tudo é resolvido corretamente.

---

## Credenciais padrão

O seeder cria uma conta de administrador (sobrescreva pelas configurações `Seed:*` ou por variáveis de ambiente):

```
E-mail:  admin@authtemplate.local
Senha:   Admin#12345
```

Altere essas credenciais antes de usar o template em qualquer ambiente compartilhado ou de produção.
