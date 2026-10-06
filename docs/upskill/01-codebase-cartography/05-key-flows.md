# Key Flows

## Flow: List Issues With Filters

**Why it matters:** This is the main read path: React query string state becomes HTTP query parameters, then typed EF query composition.

**Open first:** [useIssues](../../../web/src/api/issues.ts#L17-L27) - shows client cache identity and request construction.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | UI | [App](../../../web/src/ui/App.tsx#L20-L28) | Syncs text filter to URL. | `q: string` | History mutation on every keystroke; acceptable here, but debounce may be needed later. |
| 2 | Client API | [useIssues](../../../web/src/api/issues.ts#L17-L27) | Builds URL params and query key. | `["issues", teamId, q]` | Missing filters in key would cause stale cache. |
| 3 | API | [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49) | Converts query values into filter terms. | `FilterDefinition` | Controller only supports a subset of filter engine fields. |
| 4 | Application | [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L57) | Applies filters, sorting, paging, projection. | `PagedResult<IssueDto>` | Projection uses workflow-state subqueries; inspect generated SQL before scaling. |
| 5 | Filtering | [IssueFilterEngine.Apply](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L8-L21) | ANDs terms across fields. | `IQueryable<Issue>` | Unknown fields are silently ignored. |
| 6 | Persistence | [AppDbContext issue indexes](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L73-L88) | Indexes support team/key and board-column sort. | PostgreSQL rows | No explicit full-text index for `q`. |

**Validation & authorization:** `[Authorize]` is present on [IssuesController](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13). Per-team membership checks are not visible in this flow.

**Persistence & side effects:** Read-only query uses `AsNoTracking` in [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L23).

**Tests:** No direct list endpoint test found. Existing API smoke test only hits health in [ApiSmokeTests](../../../tests/NetLinear.Tests/ApiSmokeTests.cs#L21-L40).

**Juniors miss:** cache keys are part of correctness.

**Seniors notice:** filter safety is good, but authorization and SQL shape need proof.

**Drill:** Add a `priority=Urgent` request trace table. Identify every file that must change if the UI adds a priority filter control.

**Check:** No backend change is needed: [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L43-L46) already turns `priority` into a filter term, and [ApplyPriority](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L69-L82) parses it case-insensitively. The UI change touches `App.tsx` and `web/src/api/issues.ts`. In `issues.ts`, `issuesKey(teamId, q)` is shared by `useIssues`, `useCreateIssue` and `useMoveIssue`, so all three must take the new filter. Otherwise the mutations snapshot and invalidate a different cache entry than the one on screen.

**Self-grade:** Basic: trace files. Solid: explain cache key. Strong: propose SQL/index verification.

## Flow: Create Issue

**Why it matters:** This is the write path that crosses validation, domain construction, persistence, and notification side effects.

**Open first:** [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L35-L87) - the application orchestration point.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | UI | [App create modal](../../../web/src/ui/App.tsx#L84-L94) | Submits modal input to mutation. | `CreateIssueInput` | Form validation is client-side convenience, not authority. |
| 2 | Client cache | [useCreateIssue](../../../web/src/api/issues.ts#L29-L82) | Optimistically inserts a `NEW` issue into cache. | Temporary `Issue` | If workflow states are absent, no optimistic insert occurs. |
| 3 | API | [IssuesController.Create](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L57-L72) | Binds request and sends command. | `CreateIssueRequest` | No visible per-team authorization. |
| 4 | Validation | [CreateIssueCommandValidator](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L21-L30) | Validates title, description, estimate. | FluentValidation rules | Validator is synchronous; fine here. |
| 5 | Domain | [Issue constructor](../../../src/NetLinear.Domain/Issues/Issue.cs#L13-L33) | Creates aggregate, reserves key, records created activity. | `Issue` entity | Key reservation relies on team counter and DB transaction behavior. |
| 6 | Persistence | [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L57-L66) | Saves issue, then enqueues domain events. | DB row plus in-process event | Event can be lost if process dies after save and before enqueue. |

**Validation & authorization:** FluentValidation runs through [ValidationBehavior](../../../src/NetLinear.Application/Common/ValidationBehavior.cs#L10-L30). Authentication is required by controller attribute; resource authorization is not shown.

**Persistence & side effects:** [AppDbContext.SaveChangesAsync](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L131-L147) stamps audit timestamps. Notification fan-out is queued after save in [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L60-L66).

**Tests:** Domain tests cover assignment event behavior in [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L20-L31); no create API test found.

**Juniors miss:** server validation and domain invariants are different layers.

**Seniors notice:** post-commit in-memory events need an outbox if notification reliability matters.

**Drill:** Write the acceptance criteria for an integration test that proves invalid estimates return ProblemDetails.

**Check:** `estimate: 101` fails `InclusiveBetween(0, 100)` at [CreateIssueCommand.cs:28](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L28). [ValidationBehavior](../../../src/NetLinear.Application/Common/ValidationBehavior.cs#L24-L27) throws `ValidationException` before the handler runs, so no issue row and no team-counter increment happen. [Program.cs](../../../src/NetLinear.Api/Program.cs#L75-L92) returns 400 with `title: "ValidationException"` and the message in `detail`. Your criteria should assert all three: status, no row, title.

## Flow: Drag Issue Between States

**Why it matters:** This is the signature workflow-state path and the clearest optimistic UI example.

**Open first:** [IssueBoard](../../../web/src/ui/IssueBoard.tsx#L12-L60) - where drag/drop becomes a mutation.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | UI | [IssueBoard drop](../../../web/src/ui/IssueBoard.tsx#L21-L31) | Finds dragged issue and calls mutation. | `issue`, `state`, `sortKey` | HTML drag/drop has accessibility gaps. |
| 2 | Client cache | [useMoveIssue optimistic update](../../../web/src/api/issues.ts#L97-L119) | Updates state fields immediately. | Cached `PagedResult<Issue>` | Does not update `version`; invalidation must refresh. |
| 3 | API | [IssuesController.ChangeState](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L74-L78) | Sends command with client version. | `ChangeIssueStateRequest` | Version mismatch returns conflict through exception handler. |
| 4 | Application | [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L23-L67) | Loads issue, checks version, loads team states, calls domain. | `IssueDto` | Loads all states; okay for small teams, measure later. |
| 5 | Domain | [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109) | Validates target state, updates sort key, records event. | Mutated aggregate | Current valid set allows any state in same team; no transition graph. |
| 6 | Worker | [NotificationFanOutWorker.CreateStateChangeAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L53-L63) | Writes notification for assignee. | `Notification` row | No idempotency key. |

**Validation & authorization:** Command validates non-empty IDs in [ChangeIssueStateCommandValidator](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L11-L18). Per-resource authorization is not shown.

**Persistence & side effects:** Version is mapped to PostgreSQL `xmin` in [ConfigureAuditable](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L149-L154).

**Tests:** Domain rejection is covered in [IssueDomainTests](../../../tests/NetLinear.Tests/IssueDomainTests.cs#L8-L18).

**Juniors miss:** the UI update is not proof the server accepted the move.

**Seniors notice:** the transition rule is "state belongs to team", not a configurable transition matrix.

**Drill:** Sketch the failure path when two browsers move the same issue concurrently.

**Check:** Compare your sketch with Kata 1 in [review katas](../04-code-reading-gym/04-review-katas.md). The loser gets 409 if its stale version is caught at line 28, and 500 if both pass the check and `xmin` rejects the second save. Either way the browser rolls back via `onError` and refetches via `onSettled`.

## Flow: Development Login

**Why it matters:** It teaches authn vs authz. A token proves identity; it does not prove permission to a team.

**Open first:** [AuthController.DevLogin](../../../src/NetLinear.Api/Controllers/AuthController.cs#L13-L36).

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | Client | [getToken](../../../web/src/api/http.ts#L3-L17) | Calls dev-login and stores access token. | JWT string | localStorage token is vulnerable to XSS exfiltration. |
| 2 | API | [AuthController.DevLogin](../../../src/NetLinear.Api/Controllers/AuthController.cs#L13-L36) | Issues hard-coded demo claims. | JWT claims | Development-only endpoint must not ship as production auth. |
| 3 | Middleware | [JWT setup](../../../src/NetLinear.Api/Program.cs#L51-L66) | Validates issuer, audience, signing key, lifetime. | ClaimsPrincipal | Signing key is config-driven but default local secret is in appsettings. |
| 4 | Current user | [CurrentUser](../../../src/NetLinear.Api/Services/CurrentUser.cs#L6-L19) | Extracts user ID and email from claims. | `Guid?`, `string?` | Claims are only as trustworthy as token validation and issuer. |

**Validation & authorization:** Controller-level `[Authorize]` protects issue endpoints in [IssuesController](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13), but team membership checks are not shown.

**Tests:** No auth tests found.

**Drill:** Write a failing test description for "user with valid JWT cannot list another team's issues."

**Check:** Your test must seed a second team the demo user does not belong to. Then notice it cannot be written yet: `src/` has no team-membership model (`grep -ri member src` finds nothing), so "belongs to" is undefined. The honest first step is the membership model, then the test.
