# Task Tracker API

.NET Web API for tracking tasks. The goal is to demonstrate **code structure, clarity, and test
coverage**, not feature breadth.

- **.NET 10 LTS**, Minimal API
- **EF Core 10 + SQLite**
- **FluentValidation** at the API edge
- **layered architecture** (Api → Application → Domain ← Infrastructure)
- **`Result<T>` over exceptions** for expected failure paths
- **xUnit + Moq + FluentAssertions**
- **Serilog**, **ProblemDetails** (RFC 7807), correlation IDs, `/health`, **Swagger**
- **Docker** (multi-stage, non-root) and **`./run.ps1`** convenience runner

---

## Quick start

### Prerequisites
- .NET 10 SDK (10.0.203 or later)
- Optional: Docker (for the container path), `pwsh` (cross-platform PowerShell)

### Run locally
```pwsh
./run.ps1 local                    # or: dotnet run --project src/TaskTracker.Api
```
- API: `http://localhost:5080`
- Swagger UI: `http://localhost:5080/swagger`
- Health: `http://localhost:5080/health`
- SQLite file: `src/TaskTracker.Api/tasktracker.db` (auto-created via migration on first run)

### Run in Docker
```pwsh
./run.ps1 docker                   # docker compose up --build
```
- API: `http://localhost:8080`
- SQLite persisted in a Docker named volume (`tasktracker-data`)
- Container runs as a non-root user, has a `HEALTHCHECK`

### Run tests
```pwsh
./run.ps1 test                     # 54 unit + 13 integration tests
./run.ps1 coverage                 # produces cobertura coverage report
```

### Try the API end-to-end
The repo includes a [VS Code REST Client / JetBrains-compatible
`.http` file](src/TaskTracker.Api/TaskTracker.http) covering both happy and
sad paths for every endpoint. With the API running locally, open it and click
"Send Request" above each block.

```bash
# curl quickstart
curl -X POST http://localhost:5080/tasks \
     -H "Content-Type: application/json" \
     -d '{"title":"Ship release","description":"v1","dueDate":"2026-06-01T17:00:00Z"}'

curl http://localhost:5080/tasks
```

---

## Endpoints

| Method | Route                                | Returns          | Errors                  |
|--------|--------------------------------------|------------------|-------------------------|
| POST   | `/tasks`                             | 201 + Location   | 400                     |
| GET    | `/tasks?status=&page=&pageSize=`     | 200 (paged)      | —                       |
| GET    | `/tasks/{id}`                        | 200              | 404                     |
| PUT    | `/tasks/{id}`                        | 200              | 400, 404, **422**       |
| DELETE | `/tasks/{id}`                        | 204              | 404                     |
| GET    | `/health`                            | 200 `Healthy`    | —                       |

`TaskItem` shape: `Id`, `Title` (≤ 100), `Description?`, `Status`
(`Todo`/`InProgress`/`Done`), `DueDate?`, `CreatedAt`, `UpdatedAt`.

### Headline business rule

> A task cannot be marked `Done` if its `Title` is empty or whitespace.

The shape rule is enforced at the API edge by FluentValidation (returns `400`).
The state-transition rule is enforced inside the `TaskItem` aggregate and
surfaces as **HTTP 422 Unprocessable Entity** with a `ProblemDetails` body
including a stable `code` (`Task.CannotCompleteWithBlankTitle`).

---

## Architecture

```
src/
├── TaskTracker.Domain/            # pure C#, zero NuGet deps
│   ├── Common/                    # Result<T>, Error, IAuditable
│   └── Tasks/                     # TaskItem (rich entity), TaskItemStatus, TaskErrors
├── TaskTracker.Application/       # use-case handlers, DTOs (records), validators
│   ├── Abstractions/              # ITaskRepository, IUnitOfWork
│   ├── Pagination/                # PageRequest, PagedResult<T>
│   └── Tasks/
│       ├── Commands/  Create / Update / Delete handlers
│       ├── Queries/   GetTaskById / GetTasks handlers
│       ├── Dtos/      CreateTaskRequest, UpdateTaskRequest, TaskItemDto
│       └── Validators/ FluentValidation rules
├── TaskTracker.Infrastructure/    # EF Core + SQLite
│   ├── Persistence/               # AppDbContext, configuration, audit interceptor, migrations
│   └── Repositories/              # TaskRepository : ITaskRepository
└── TaskTracker.Api/               # Minimal API, Serilog, Swagger, ProblemDetails
tests/
├── TaskTracker.UnitTests/          # 39 tests, no I/O, sub-second
└── TaskTracker.IntegrationTests/   # 13 tests, real SQLite via WebApplicationFactory
```

Dependency direction is enforced by project references: **Domain has no
dependencies**, Application depends only on Domain, Infrastructure implements
Application abstractions, Api is the composition root.

---

## Design decisions & trade-offs

These are the non-obvious choices you should know about.

| Decision | Why |
|---|---|
| **`Result<T>` over exceptions** | Expected failure paths are explicit in handler signatures; exceptions become a 500-only safety net. The custom 30-line type keeps Domain dependency-free (no FluentResults / ErrorOr). |
| **Repository + UoW over `DbContext`** | `DbSet<T>` is already a repository; we wrap it deliberately so handlers don't see EF and Moq stays clean for unit tests. The trade-off is real (extra ceremony) and acknowledged. |
| **Domain entity guards invariants; FluentValidation guards shape** | Construction and state transitions live in `TaskItem` itself. FluentValidation only handles request-shape concerns. This is the difference between a real domain model and an anemic one. |
| **Audit timestamps via `SaveChangesInterceptor`** | Domain stays free of any `IClock` dependency. Wall-clock time only enters via the persistence boundary (uses `TimeProvider`). |
| **Status stored as `string`** | `HasConversion<string>` so renaming an enum value never silently shifts existing rows. |
| **`DateTimeOffset` mapped to ticks (long) for SQLite** | SQLite cannot ORDER BY / WHERE a `DateTimeOffset` column. A value converter to UTC ticks keeps the domain type pure and lets queries translate. |
| **HTTP status mapping** | 400 validation, 404 not-found, 409 conflict, **422 domain-rule** (RFC 4918), 500 unhandled. 422 is the precise semantic for a well-formed request that violates a business rule. |
| **DTOs are `record`s, IDs server-generated `Guid`s** | Immutability + value-equality in tests; clients can't supply IDs. |
| **`CancellationToken` on every async signature** | Threaded from `HttpContext.RequestAborted`. |
| **Production hygiene shipped, not faked** | Pagination + filtering, `ProblemDetails`, correlation ID middleware, Serilog console, `/health` with EF check. The bar for what a senior would ship to a real team day one. |

### Explicit non-goals

- No auth (out of scope).
- No API versioning prefix — the spec dictates literal `/tasks`.
- No soft-delete, optimistic concurrency, or domain events.
- No CI workflow committed (deliberate scope cut).

### Known follow-up improvements

- **`SaveChanges` ergonomics.** Each command handler currently injects both
  `ITaskRepository` and `IUnitOfWork`. Past 5–6 handlers I'd add a
  transactional pipeline behaviour.
- **API versioning.** Move to `/api/v1/tasks` once a v2 is on the horizon.
- **`Result<T>` ergonomics.** A `Match`/`Map`/`Bind` set would clean up the
  handler bodies; left out to keep the type small.
- **Serilog file/Seq sinks.** Console-only is fine for this scope.

---

## Tests & coverage

```
unit         54 ✓   (Domain invariants + transitions, Result<T>, validators, handlers with Moq, ResultExtensions, audit interceptor)
integration  13 ✓   (every endpoint × happy + critical-sad paths via WebApplicationFactory + SQLite :memory:)
total        67 ✓
```

Merged coverage: **100% line / 98% branch / 100% method** across Domain,
Application, Infrastructure, and Api (Program.cs, EF migrations, EF
configurations, design-time factory, and DTOs are excluded — see
`coverlet.runsettings`).

```pwsh
./run.ps1 coverage
```

---

## Project structure at a glance

```
.
├── docker/
│   ├── Dockerfile               # multi-stage, non-root, HEALTHCHECK
│   └── docker-compose.yml       # named volume for SQLite persistence
├── docs/plans/                  # design document
├── src/...                      # see Architecture above
├── tests/...
├── coverlet.runsettings
├── run.ps1                      # local | docker | test | coverage | ef-add
├── Directory.Build.props        # net10.0, nullable, warnings-as-errors
├── global.json
└── TaskTracker.slnx             # .NET 10 XML solution format
```
