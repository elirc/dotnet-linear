# NetLinear

NetLinear is a Linear/Jira-style issue tracker scaffold built with .NET 8, EF Core, PostgreSQL, React, TypeScript, Vite, and TanStack Query.

## Architecture

- `src/NetLinear.Api`: REST API under `/api/v1`, JWT bearer auth, Swagger, RFC 7807 problem details, health checks, rate limiting, and Serilog request logging.
- `src/NetLinear.Application`: MediatR command/query handlers, FluentValidation, pagination, typed filter compilation, and notification fan-out contracts.
- `src/NetLinear.Domain`: issue/workflow domain model with state transition validation, optimistic concurrency fields, activity events, and notification domain events.
- `src/NetLinear.Infrastructure`: EF Core PostgreSQL persistence, seed data, `xmin` concurrency mapping, soft-delete filters, and hosted notification fan-out.
- `web`: React + TypeScript client with board/list views, URL-backed filtering, command palette, and optimistic mutations.

## Local Setup

```bash
docker compose up -d
dotnet restore NetLinear.sln
dotnet ef migrations add InitialCreate --project src/NetLinear.Infrastructure --startup-project src/NetLinear.Api
dotnet ef database update --project src/NetLinear.Infrastructure --startup-project src/NetLinear.Api
dotnet run --project src/NetLinear.Api
```

In another terminal:

```bash
cd web
npm install
npm run dev
```

The API defaults to `http://localhost:5000`. The Vite app runs on `http://localhost:5173` and automatically obtains a development JWT through `/api/v1/auth/dev-login`.

## Seed Data

The seeded demo team is Engineering (`ENG`) with the team id `3a0da2f0-7a3f-41df-b86a-830aa9b02f21`, five workflow states, and three initial issues.

## API Conventions

- JSON REST API under `/api/v1`.
- List endpoints support `page`, `pageSize`, `sort`, and composable query filters such as `q`, `stateId`, `assigneeId`, and `priority`.
- Errors are returned as `ProblemDetails`.
- Contended aggregates use PostgreSQL `xmin` through the `Version` field.

## Tests

```bash
dotnet test NetLinear.sln
```

The test project includes domain unit tests and a Testcontainers-backed API health smoke test.

## Next Implementation Targets

- Commit the generated `InitialCreate` migration after running the first local `dotnet ef migrations add`.
- Expand workflow transition configuration with a dedicated transition table.
- Implement saved views, notification inbox endpoints, file attachments, and project/cycle rollover jobs.
