# Pattern Catalog

## Pattern: Thin Controller With MediatR Command/Query

**Problem:** HTTP controllers should bind transport details, not contain business rules.

**General shape:** Controller binds route/query/body, creates command/query, sends it through MediatR, returns HTTP result.

**Real example:** [IssuesController.Create](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L57-L72)

**Second:** [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L35-L87)

**Why it works:** The API layer stays small; validation and orchestration are testable without HTTP.

**Failure modes:** Too many tiny request types for trivial CRUD; controller still leaks authorization decisions if handlers lack resource checks.

**Use when:** Cross-layer command/query behavior is meaningful.

**Avoid when:** Endpoint is pure static content or simple health check.

**Drill:** Add a comment endpoint design on paper. List which layer owns markdown validation, mention extraction, and notification enqueueing.

## Pattern: Domain Entity Enforces Invariant

**Problem:** Business rules should not depend on a controller being careful.

**General shape:** Entity exposes behavior methods; setters stay private; invalid state throws domain exception.

**Real example:** [Issue.Rename](../../../src/NetLinear.Domain/Issues/Issue.cs#L53-L61)

**Second:** [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109)

**Why it works:** Any caller moving an issue gets the same transition check and activity event.

**Failure modes:** Entity method can become too infrastructure-aware if it starts querying or sending email.

**Use when:** The rule is intrinsic to the aggregate.

**Avoid when:** The rule depends on cross-aggregate policy or external services; use application service/policy instead.

**Drill:** Decide whether "assignee must be team member" belongs in `Issue.Assign` or the application layer. Defend the answer.

## Pattern: FluentValidation Pipeline

**Problem:** Hand-written validation in each handler duplicates code and produces inconsistent errors.

**General shape:** Register validators and a MediatR pipeline behavior that runs before handlers.

**Real example:** [AddApplication](../../../src/NetLinear.Application/DependencyInjection.cs#L8-L15)

**Second:** [ValidationBehavior.Handle](../../../src/NetLinear.Application/Common/ValidationBehavior.cs#L10-L30)

**Why it works:** Commands declare their structural contract separately from orchestration.

**Failure modes:** Domain invariants can be duplicated or weakened if teams treat validators as the only validation layer.

**Use when:** Inputs need request-level constraints, formats, lengths, required fields.

**Avoid when:** Rule requires persisted state unless the validator is explicitly designed for async DB checks.

**Drill:** Explain why [CreateIssueCommandValidator](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L21-L30) does not replace [Issue.Rename](../../../src/NetLinear.Domain/Issues/Issue.cs#L53-L61).

## Pattern: Safe Filter Whitelist

**Problem:** Dynamic filtering can accidentally become SQL injection or unbounded query logic.

**General shape:** Parse filter terms into typed expression-tree branches for known fields only.

**Real example:** [IssueFilterEngine.ApplyTerm](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L23-L44)

**Second:** [IssueFilterEngine.In](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L132-L139)

**Why it works:** The engine composes `IQueryable` expressions instead of string-concatenated SQL.

**Failure modes:** Unknown fields silently no-op; text filtering lowercases columns and may miss indexes.

**Use when:** Product needs composable filters but the field set is controlled.

**Avoid when:** Users need arbitrary search syntax; use a dedicated search layer.

**Drill:** Add `label` support on paper. What schema/query change is needed beyond the filter switch?

## Pattern: Optimistic Client Mutation With Rollback

**Problem:** Board drag/drop should feel immediate even when the network is slow.

**General shape:** Cancel query, snapshot previous data, update cache, rollback on error, invalidate on settle.

**Real example:** [useMoveIssue](../../../web/src/api/issues.ts#L84-L129)

**Second:** [IssueBoard drop](../../../web/src/ui/IssueBoard.tsx#L21-L31)

**Why it works:** UI responsiveness is decoupled from request latency while still reconciling with server truth.

**Failure modes:** Rollback can surprise users; stale versions can make server reject a visually successful move.

**Use when:** Mutation is reversible and server is authoritative.

**Avoid when:** Side effect is irreversible or user must confirm before state changes.

**Drill:** Trace what happens if `PATCH /state` returns 409.

## Pattern: Scoped DbContext From Hosted Service

**Problem:** Hosted services are singletons; EF DbContext is scoped. Injecting DbContext directly would create lifetime bugs.

**General shape:** Worker receives `IServiceScopeFactory`, creates a scope per message, resolves DbContext inside.

**Real example:** [NotificationFanOutWorker.HandleAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L30-L44)

**Second:** [AddInfrastructure](../../../src/NetLinear.Infrastructure/DependencyInjection.cs#L18-L20)

**Why it works:** Each event gets a short-lived DbContext aligned with EF Core unit-of-work expectations.

**Failure modes:** In-process channel is not durable; exceptions are logged but events are not retried.

**Use when:** Local development or low-stakes side effects can tolerate process-loss.

**Avoid when:** Notifications are part of a contractual workflow; use outbox and durable queue.

**Drill:** Draw the lifetime graph: singleton worker, singleton channel, scoped DbContext.

## Pattern: ProblemDetails Exception Boundary

**Problem:** API clients need consistent error envelopes.

**General shape:** Central exception handler maps known exception types to status codes and writes ProblemDetails JSON.

**Real example:** [UseExceptionHandler](../../../src/NetLinear.Api/Program.cs#L70-L94)

**Second:** [api error handling](../../../web/src/api/http.ts#L30-L36)

**Why it works:** Controllers and handlers can throw meaningful exceptions without each endpoint formatting errors.

**Failure modes:** Validation details are flattened to message only; clients may need structured field errors.

**Use when:** You want one consistent API error boundary.

**Avoid when:** Domain uses explicit result types everywhere and exceptions are only catastrophic.

**Drill:** Write a sample 409 ProblemDetails response for stale issue version.
