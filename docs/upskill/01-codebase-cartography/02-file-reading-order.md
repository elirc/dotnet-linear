# File Reading Order

## Junior Path

| Order | Anchor | What to look for |
| --- | --- | --- |
| 1 | [NetLinear.sln](../../../NetLinear.sln#L5-L13) | The five backend projects and their rough responsibilities. |
| 2 | [package.json](../../../web/package.json#L6-L27) | Frontend scripts and dependencies. |
| 3 | [Program service setup](../../../src/NetLinear.Api/Program.cs#L21-L66) | How ASP.NET Core apps are composed. |
| 4 | [Program pipeline](../../../src/NetLinear.Api/Program.cs#L70-L123) | Middleware order: errors, logging, CORS, rate limiting, auth, endpoints. |
| 5 | [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49) | Model binding and thin controller style. |
| 6 | [CreateIssueCommandValidator](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L21-L30) | Request validation before handler logic. |
| 7 | [Issue.Rename](../../../src/NetLinear.Domain/Issues/Issue.cs#L53-L61) | Domain invariant in entity method. |
| 8 | [useIssues](../../../web/src/api/issues.ts#L17-L27) | Query key and server call. |
| 9 | [App async states](../../../web/src/ui/App.tsx#L71-L81) | Loading/error/empty branching. |
| 10 | [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L6-L32) | What current unit tests prove. |

## Mid-Level Path

| Order | Anchor | What to evaluate |
| --- | --- | --- |
| 1 | [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57) | Query composition, paging, projection, possible correlated subquery shape. |
| 2 | [IssueFilterEngine.ApplyTerm](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L23-L44) | Whitelisted filter fields instead of string-built SQL. |
| 3 | [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L23-L67) | Concurrency check, workflow state loading, domain delegation. |
| 4 | [AppDbContext issue mapping](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L73-L88) | Indexes, relationships, field-backed collections. |
| 5 | [ConfigureAuditable](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L149-L154) | Soft-delete filter and PostgreSQL `xmin` mapping. |
| 6 | [useCreateIssue](../../../web/src/api/issues.ts#L29-L82) | Optimistic insert and rollback. |
| 7 | [IssueBoard](../../../web/src/ui/IssueBoard.tsx#L12-L60) | Drag/drop behavior and mutation trigger. |
| 8 | [ApiSmokeTests](../../../tests/NetLinear.Tests/ApiSmokeTests.cs#L8-L42) | Integration-test fixture design. |

## Senior Path

| Order | Anchor | What to critique |
| --- | --- | --- |
| 1 | [AuthController.DevLogin](../../../src/NetLinear.Api/Controllers/AuthController.cs#L13-L36) | Dev auth boundary and production migration risk. |
| 2 | [CurrentUser](../../../src/NetLinear.Api/Services/CurrentUser.cs#L6-L19) | Trust model for claims. |
| 3 | [IssuesController attributes](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13) | Authentication exists; per-resource authorization is not visible here. |
| 4 | [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L35-L66) | Transaction and side-effect timing. |
| 5 | [NotificationFanOutWorker.HandleAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L30-L44) | In-process event dispatch vs durable outbox. |
| 6 | [NotificationFanOutWorker.CreateAssignmentAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L46-L51) | Idempotency and missing subscriber preference checks. |
| 7 | [CI backend job](../../../.github/workflows/ci.yml#L10-L19) | CI intent vs local inability to verify backend in this session. |
| 8 | [CI frontend job](../../../.github/workflows/ci.yml#L21-L34) | Deterministic npm install and build. |
