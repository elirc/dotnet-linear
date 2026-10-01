# System Map

## Project Graph

| Project | Evidence | Owns | Must not own |
| --- | --- | --- | --- |
| API | [NetLinear.sln](../../../NetLinear.sln#L5-L6), [NetLinear.Api.csproj](../../../src/NetLinear.Api/NetLinear.Api.csproj#L1-L26) | HTTP endpoints, auth middleware, ProblemDetails, composition root. | Domain invariants, EF mapping details, UI cache behavior. |
| Application | [NetLinear.sln](../../../NetLinear.sln#L7-L8) | Commands, queries, validation, orchestration, DTO projection. | HTTP concerns and React state. |
| Domain | [NetLinear.sln](../../../NetLinear.sln#L9-L10) | Entities, invariants, domain events. | EF schema configuration and transport DTOs. |
| Infrastructure | [NetLinear.sln](../../../NetLinear.sln#L11-L12) | EF Core context, PostgreSQL wiring, hosted notification fan-out. | Controller routing and React rendering. |
| Tests | [NetLinear.sln](../../../NetLinear.sln#L13-L14) | Domain tests and API smoke tests. | Runtime production behavior. |
| Web | [package.json](../../../web/package.json#L1-L28) | React UI, TanStack Query cache, optimistic mutations. | Server authorization and persistence. |

## Runtime Ownership

| Boundary | Entry point | Data/control flow |
| --- | --- | --- |
| Browser | [App](../../../web/src/ui/App.tsx#L11-L99) | Local UI state chooses board/list, modal, query string, and renders async states. |
| Client API adapter | [api](../../../web/src/api/http.ts#L19-L36) | Adds bearer token and converts failed ProblemDetails responses to thrown errors. |
| ASP.NET Core | [Program](../../../src/NetLinear.Api/Program.cs#L68-L123) | Exception handling, logging, correlation ID, CORS, rate limiting, auth, endpoints. |
| Controller | [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49) | Binds route/query values and delegates to MediatR. |
| Application | [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57) | Applies filtering, sorting, paging, projection. |
| Domain | [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109) | Enforces transition validity and emits state-change domain event. |
| Persistence | [AppDbContext.OnModelCreating](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L25-L129) | Maps entities, indexes, relationships, seed data. |
| Worker | [NotificationFanOutWorker.ExecuteAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28) | Reads in-process domain events and writes notifications. |

## Public Interfaces

- `/api/v1/teams/{teamId}/issues` is exposed by [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49) and used by [useIssues](../../../web/src/api/issues.ts#L17-L27).
- `/api/v1/issues/{issueId}/state` is exposed by [IssuesController.ChangeState](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L74-L78) and used by [useMoveIssue](../../../web/src/api/issues.ts#L84-L129).
- `/api/v1/auth/dev-login` is exposed by [AuthController.DevLogin](../../../src/NetLinear.Api/Controllers/AuthController.cs#L13-L36) and called by [getToken](../../../web/src/api/http.ts#L3-L17).

## Provenance-Aware Reading

Because this is synthetic, do not assume clean layering means complete behavior. Hunt for missing authorization, persistence edge cases, migration gaps, and untested error paths.
