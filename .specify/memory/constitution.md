<!--
Sync Impact Report
- Version change: 1.0.0 -> 1.1.0
- Modified principles: Testing and Implementation Verification
- Added sections: isolated refactoring exception; layer-specific test projects;
  Testcontainers for infrastructure verification
- Removed sections: none
- Templates requiring updates:
  - ✅ .specify/templates/plan-template.md
  - ✅ .specify/templates/spec-template.md
  - ✅ .specify/templates/tasks-template.md
- Runtime guidance: ✅ AGENTS.md updated
- Command templates: no command template files exist under .specify/templates/commands
- Follow-up TODOs: none
-->

# DeveloperStore Constitution

## Core Principles

### I. Clean Architecture and Layer Dependencies

DeveloperStore MUST remain a .NET 10 Clean Architecture solution with Domain, Application,
Infrastructure Data, Infrastructure Messaging, Presentation API and Presentation Endpoints
as separate concerns. Domain MUST NOT reference another project or external framework.
Application MUST depend only on Domain and lightweight abstractions. Infrastructure MUST
implement Application and Domain contracts. Presentation API MUST be the startup/composition
root and MUST NOT expose Domain aggregates or EF entities directly.

Rationale: explicit dependency boundaries keep business rules independent and make persistence,
identity and messaging replaceable.

### II. DDD Aggregates and Protected Domain Rules

Entities and aggregate roots MUST be instantiated through `Create` factories returning `Result`
or `Result<T>`. They MUST use private constructors, private property setters and domain-validated
behaviors. Aggregate collections MUST be private and exposed only as read-only collections.
Value objects MUST be immutable records with private constructors and factory validation.
Repositories MUST exist only for aggregate roots. Child entities MUST be persisted through their
aggregate root.

Rationale: invariants remain authoritative inside Domain and cannot be bypassed by Application
or Presentation code.

### III. CQRS with Protected Handlers

Commands and queries MUST use the public `IApplicationSender` abstraction without MediatR.
Concrete command types, query types and handlers MUST remain `internal sealed` inside
DeveloperStore.Application. External layers MUST execute use cases through `IApplicationSender`
and MUST NOT resolve or instantiate handlers directly.

Rationale: protected handlers establish a single typed execution boundary and prevent
Presentation from bypassing Application orchestration.

### IV. Atomic Persistence and Read Separation

Commands MUST use `IUnitOfWork.SaveChangesAsync` for every transaction commit.
Repositories MUST NOT call `SaveChangesAsync`. Queries MUST bypass repositories and aggregate
graphs, using `IApplicationDbContext`, `AsNoTracking` and direct response projections.
Paginated queries MUST return `Result<PaginatedResult<TResponse>>`.

Rationale: one write transaction preserves cross-aggregate consistency, while no-tracking
projections keep read-heavy operations efficient and predictable.

### V. Identity, Authorization and Ownership

Keycloak MUST be the sole authentication provider. The API MUST validate issuer, audience,
signature and client roles. User identity MUST come exclusively from the `sub` claim converted
to UUID. The domain MUST NOT receive or store local credentials or raw authentication profiles.
Customer role access MUST be restricted to the authenticated owner's profile, cart and orders.
Employee/Admin roles MUST receive only the operational permissions documented for them.

Rationale: stable identity and server-derived ownership prevent request forgery and cross-user
data access.

### VI. Auditability, Soft Deletion and Immutability

Mutable business records MUST preserve `created_at`, `created_by`, `updated_at`, `updated_by`,
`deleted_at` and `deleted_by` values. Auditing MUST be supplied by infrastructure from the
authenticated actor and UTC time provider. Operational queries MUST exclude logically deleted
rows unless an administrative history query explicitly includes them.
Order snapshots, cart history and completed transitions MUST remain immutable or preserved
after subsequent updates.

Rationale: auditability and soft deletion preserve evidence and prevent destructive legacy
data loss.

### VII. Event-Driven Side Effects and Structured Observability

Integration events MUST be immutable contracts in Application and published through `IEventBus`.
RabbitMQ MUST use durable topic exchanges, persistent messages and explicit event metadata.
Events MUST be published only after `IUnitOfWork.SaveChangesAsync` succeeds.
Every command and query handler MUST use `ILogger<T>` and structured message templates.
Tokens, credentials and sensitive PII MUST NOT be logged.

Rationale: external side effects must reflect confirmed local state, and structured logs must
remain searchable without exposing sensitive data.

### VIII. Testing and Implementation Verification

Every feature MUST include tests for domain invariants, application orchestration, ownership,
concurrency and persistence behavior. New HTTP contracts MUST have contract/endpoint coverage.
EF migrations MUST be generated only under `DeveloperStore.Infra.Data/Migrations` and validated
against PostgreSQL with the API startup project.
Implementation MUST be complete only after the smallest relevant build/test suite passes.

Rationale: verified behavior, rather than compilation alone, protects state transitions,
security rules and migration safety.

#### Refactoring isolation exception

When a feature explicitly refactors only one architectural layer, that feature MUST NOT require
changes or test coverage in other production layers. Verification MUST cover the refactored
layer and preserve the public behavior expected by its consumers. The specification MUST state
which other layers are excluded, and the plan MUST record known integration compatibility risks.
Cross-layer integration coverage becomes mandatory only in a subsequent feature that changes or
integrates those consumers.

#### Test project placement

Every architectural layer that has no test project MUST receive a dedicated test project under
`tests/`, named `DeveloperStore.{Layer}.Tests`, when that layer is refactored or verified.
Examples include `tests/DeveloperStore.Domain.Tests`, `tests/DeveloperStore.Application.Tests`,
`tests/DeveloperStore.Infra.Data.Tests`, `tests/DeveloperStore.Infra.Messaging.Tests` and
`tests/DeveloperStore.Presentation.Tests`. A dedicated project MUST reference only the target
layer and the dependencies needed to test it directly.

#### Infrastructure test isolation

Infrastructure features and infrastructure integration tests MUST use Testcontainers for external
systems such as PostgreSQL, RabbitMQ and Redis. Handwritten mocks MAY supplement container tests
but MUST NOT replace container behavior for database mappings, migrations, brokers or external
service contracts.

## Additional Constraints

### Business Lifecycle and Data Integrity

- Cart lifecycle MUST use `ACTIVE` and `CLOSED` states and MUST preserve historical records.
- Checkout MUST atomically validate stock/address data, reserve quantities, create the order
  and close the cart.
- Product stock MUST keep available and reserved quantities non-negative and MUST protect
  concurrent updates.
- Payment approval MUST be idempotent and MUST permanently confirm reserved stock exactly once.
- Shipment dispatch MUST require carrier and tracking code; delivered shipment MUST complete
  the parent order exactly once.
- PostgreSQL constraints MUST complement domain validation for uniqueness and concurrent writes.

### API and Migration Compatibility

- HTTP requests and responses MUST be immutable `sealed record` types in Presentation.
- Request DTOs MUST validate only required fields/formats and map to Application contracts.
- Response DTOs MUST perform output mapping only and MUST NOT contain domain validation.
- API routes MUST preserve `/api/v1` unless a separately approved versioning change is defined.
- EF migrations MUST be additive and data-preserving unless the feature explicitly approves a
  destructive migration.
- Legacy data MUST be preflighted and must not be inferred or silently associated with Keycloak
  identities.

## Development Workflow

- Plans MUST pass a Constitution Check before research and after design.
- Specifications MUST contain prioritized, independently testable user stories, acceptance
  scenarios, functional requirements and measurable success criteria.
- Tasks MUST be grouped by user story and MUST include setup, blocking foundations, tests,
  implementation, integration and polish phases.
- Architecture violations discovered during analysis MUST be resolved in artifacts before
  implementation.
- Implementation agents MUST follow existing project patterns, run targeted validation and
  surface failures explicitly.

## Governance

This constitution supersedes feature-level conventions. Amendments require a documented
motivation, a semantic-version bump, updated templates that depend on the changed principle,
and revalidation of active specification artifacts.

- MAJOR: remove or redefine an existing mandatory principle or governance rule.
- MINOR: add a principle/section or materially expand enforceable guidance.
- PATCH: clarify wording, fix inconsistencies or add non-semantic examples.

Compliance reviews MUST verify Domain/Application/Infrastructure boundaries, DDD invariants,
CQRS encapsulation, authorization, auditability, transaction atomicity and test evidence.
Any unjustified complexity or constitutional exception MUST be recorded in the plan's
Complexity Tracking table.

**Version**: 1.1.0 | **Ratified**: 2026-12-08 | **Last Amended**: 2026-12-08
