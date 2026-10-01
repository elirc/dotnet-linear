# 00 Fast Track

Goal: get one weekend win without pretending you understand the whole stack.

## Commands

| Command | Status | Notes |
| --- | --- | --- |
| `cd web && npm run build` | Verified pass | Real output is in [verification-log](08-reference/verification-log.md). |
| `dotnet test NetLinear.sln` | Not run | Blocked: `where.exe dotnet` found no executable. |
| `docker compose up -d` | Inferred | Compose exists, but was not run in this session. |
| `dotnet ef migrations add InitialCreate ...` | Inferred | Requires .NET SDK and EF tool. |

## Weekend Path

1. Read [Program](../../src/NetLinear.Api/Program.cs#L17-L66) to understand service registration: controllers, problem details, health checks, tracing, current user, application, infrastructure, CORS, rate limiter, auth.
2. Read [IssuesController.List](../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49) and [ListIssuesQueryHandler.Handle](../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57). This is the shortest API-to-EF trace.
3. Read [useIssues](../../web/src/api/issues.ts#L17-L27) and [App](../../web/src/ui/App.tsx#L11-L99). This shows how the UI converts URL query state into server state.
4. Read [Issue.MoveToState](../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109), [ChangeIssueStateCommandHandler.Handle](../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L23-L67), and [useMoveIssue](../../web/src/api/issues.ts#L84-L129). This is the optimistic kanban path.
5. Read [NotificationFanOutWorker.ExecuteAsync](../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28). This is the background side-effect boundary.

## First 10 Files

| Order | File | Why |
| --- | --- | --- |
| 1 | [NetLinear.sln](../../NetLinear.sln#L5-L13) | Project graph. |
| 2 | [Program](../../src/NetLinear.Api/Program.cs#L17-L123) | Runtime composition root. |
| 3 | [IssuesController](../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L97) | Public issue API. |
| 4 | [CreateIssueCommand](../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L10-L87) | Command validation and orchestration. |
| 5 | [Issue](../../src/NetLinear.Domain/Issues/Issue.cs#L13-L123) | Core aggregate behavior. |
| 6 | [AppDbContext](../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L25-L154) | EF mapping, indexes, soft deletes, concurrency. |
| 7 | [NotificationFanOutWorker](../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L10-L64) | Hosted service side effects. |
| 8 | [issues.ts](../../web/src/api/issues.ts#L1-L129) | TanStack Query server-state boundary. |
| 9 | [IssueBoard](../../web/src/ui/IssueBoard.tsx#L12-L60) | Drag/drop UI behavior. |
| 10 | [IssueDomainTests](../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32) | Current unit-test style. |

## Small Safe Change

Make the empty state in [App](../../web/src/ui/App.tsx#L71-L81) distinguish "no issues at all" from "filter returned no issues." Do it only in the frontend. Acceptance criteria:

- No API change.
- Preserve loading and error states.
- `npm run build` still passes.
- Explain whether the query key in [useIssues](../../web/src/api/issues.ts#L17-L27) needs to change. It should not.

## Teach-Back

In five minutes, explain:

1. Why controllers call MediatR instead of containing business logic.
2. Where the workflow transition invariant is enforced.
3. What happens if the optimistic board update fails.
4. Why notification fan-out is outside the request path.

## What This Skips

This path skips migrations, production auth, saved views, attachments, real email delivery, E2E tests, and tenant/resource authorization. Those omissions are intentional risk areas in this synthetic scaffold.
