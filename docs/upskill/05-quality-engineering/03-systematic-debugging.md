# Systematic Debugging

Method: reproduce, narrow, hypothesize, test cheaply, fix root cause, add regression coverage.

## Scenario: Board Move Snaps Back

**Reproduction:** Drag an issue to another column; UI moves it, then it returns.

**First question:** client cache issue or server rejection?

**Narrowing path:**

1. Inspect Network tab for `PATCH /api/v1/issues/{id}/state`; request is created in [useMoveIssue](../../../web/src/api/issues.ts#L87-L96).
2. If response is 409, inspect stale `version` sent from [useMoveIssue](../../../web/src/api/issues.ts#L91-L95).
3. Server conflict originates from [ChangeIssueStateCommandHandler.Handle](../../../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs#L28-L31).
4. Rollback happens in [useMoveIssue](../../../web/src/api/issues.ts#L120-L124).

**Useful probes:** browser Network response, server logs, breakpoint in change-state handler.

**Likely root causes:** stale cached issue, concurrent edit, version not refreshed after prior mutation.

**Regression test to add:** integration test for stale version returns 409 ProblemDetails; UI test that rollback displays previous state.

**Senior lesson:** Optimistic UI shifts latency out of the interaction but increases reconciliation complexity.

## Scenario: Valid User Can See Another Team's Issues

**Reproduction:** Call list endpoint with a valid JWT and a different `teamId`.

**First question:** authn or authz?

**Narrowing path:**

1. Authentication is enforced by [IssuesController attributes](../../../src/NetLinear.Api/Controllers/IssuesController.cs#L10-L13).
2. Current user reads claims in [CurrentUser](../../../src/NetLinear.Api/Services/CurrentUser.cs#L6-L19).
3. Query filters only by request `TeamId` in [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L18-L23).
4. No membership guard appears in opened code.

**Useful probes:** add test with two seeded teams and two users; log current user ID inside handler.

**Likely root causes:** missing membership model and authorization behavior.

**Regression test to add:** non-member receives 403 for list/create/change-state.

**Senior lesson:** `[Authorize]` means "has an identity", not "may access this resource."

## Scenario: Notifications Are Missing After Deploy Restart

**Reproduction:** Create issue with assignee while app restarts around save/enqueue boundary.

**First question:** did the issue save and did fan-out persist?

**Narrowing path:**

1. Issue is saved in [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L60-L61).
2. Domain events are enqueued afterward in [CreateIssueCommandHandler.Handle](../../../src/NetLinear.Application/Issues/CreateIssueCommand.cs#L63-L66).
3. Worker reads only in-process channel in [NotificationFanOutWorker.ExecuteAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L15-L28).
4. Assignment notification is written in [CreateAssignmentAsync](../../../src/NetLinear.Infrastructure/Notifications/NotificationFanOutWorker.cs#L46-L51).

**Useful probes:** logs around "Notification fan-out failed", database query for issue row and notification row.

**Likely root causes:** in-memory channel lost event; exception swallowed after logging.

**Regression test to add:** outbox persistence test after introducing outbox.

**Senior lesson:** Reliable side effects need durable intent, not only domain events in memory.

## Scenario: List Endpoint Gets Slow

**Reproduction:** Seed thousands of issues and filter by text.

**First question:** query generation or network/rendering?

**Narrowing path:**

1. Inspect query composition in [ListIssuesQueryHandler.Handle](../../../src/NetLinear.Application/Issues/ListIssuesQuery.cs#L20-L36).
2. Inspect text filter in [IssueFilterEngine.ApplyText](../../../src/NetLinear.Application/Issues/Filtering/IssueFilterEngine.cs#L123-L130).
3. Compare indexes in [AppDbContext issue mapping](../../../src/NetLinear.Infrastructure/Persistence/AppDbContext.cs#L73-L88).
4. Check frontend render path in [App](../../../web/src/ui/App.tsx#L71-L81) and [IssueBoard](../../../web/src/ui/IssueBoard.tsx#L18-L20).

**Useful probes:** EF SQL logging, `EXPLAIN ANALYZE`, browser performance profile.

**Likely root causes:** unindexed lower/contains, correlated state subqueries, client rendering too many cards.

**Regression test to add:** performance budget or query-plan check for common filters.

**Senior lesson:** "It uses pagination" is not the same as "the query is cheap."
