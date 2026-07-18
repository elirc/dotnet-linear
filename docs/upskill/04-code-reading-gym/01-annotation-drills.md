# Annotation Drills

Use this checklist for every drill: inputs, outputs, dependencies, invariants, side effects, failure modes, tests to add.

## Drill 1: `IssuesController.List`

**Anchor:** [IssuesController.List](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L15-L49)

Annotate:

- Inputs: route `teamId`, query `q`, `stateId`, `assigneeId`, `priority`, `sort`, `page`, `pageSize`.
- Output: `ActionResult<PagedResult<IssueDto>>`.
- Dependency: MediatR `ISender`.
- Invariant: controller does not query EF directly.
- Side effects: none expected.
- Failure modes: invalid GUID array binding, overly large page size handled later, missing per-resource authorization.

**Self-grade:** Basic: identifies inputs. Solid: sees controller-to-query boundary. Strong: proposes authorization test.

## Drill 2: `Issue.MoveToState`

**Anchor:** [Issue.MoveToState](../../../src/NetLinear.Domain/Issues/Issue.cs#L88-L109)

Annotate:

- Inputs: target state, valid target set, actor, optional sort key.
- Output: mutated aggregate and possible domain event.
- Invariant: new state must be in valid set.
- Side effects: in-memory activity event and domain event.
- Failure modes: valid set too permissive; sort key conflicts; duplicate events if called repeatedly with different states.

**Self-grade:** Basic: explains exception path. Solid: explains event emission. Strong: challenges meaning of "valid target state."

## Drill 3: `IssueFilterEngine.ApplyTerm`

**Anchor:** [IssueFilterEngine.ApplyTerm](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L23-L44)

Annotate:

- Inputs: `IQueryable<Issue>`, field/operator/values.
- Output: composed `IQueryable<Issue>`.
- Dependency: EF Core translation downstream.
- Invariant: only whitelisted fields affect query.
- Failure modes: unknown fields silently ignored; text search unindexed; invalid GUID values make term no-op.

**Self-grade:** Basic: maps field names. Solid: explains `IQueryable` deferred execution. Strong: predicts generated SQL risks.

## Drill 4: `useMoveIssue`

**Anchor:** [useMoveIssue](../../../web/src/api/issues.ts#L84-L129)

Annotate:

- Inputs: issue, target workflow state, sort key.
- Output: mutation result and cache update.
- Dependencies: QueryClient, API adapter, issue query key.
- Invariant: rollback restores previous cache on error.
- Side effects: HTTP PATCH, cache invalidation.
- Failure modes: stale version conflict, missing issue in cache, optimistic state out of sync until refetch.

**Self-grade:** Basic: finds optimistic update. Solid: explains rollback. Strong: explains why invalidation still matters.

## Drill 5: `NotificationFanOutWorker.HandleAsync`

**Anchor:** [NotificationFanOutWorker.HandleAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L30-L44)

Annotate:

- Inputs: domain event object.
- Output: notification rows for known event types.
- Dependencies: `IServiceScopeFactory`, `AppDbContext`.
- Invariant: DbContext resolved inside a scope.
- Side effects: writes to database.
- Failure modes: unhandled event types no-op; duplicate events create duplicate notifications; process crash loses channel events.

**Self-grade:** Basic: names event cases. Solid: explains scope creation. Strong: proposes idempotent outbox.
