# Trace two contexts and an interrupted notification

Begin with issue I in Todo, SortKey ten and database version V. Context A reads I and retains V as its original concurrency token. Context B independently reads the same row. The browser request to B also supplies V, so the request-level comparison passes. B looks up a Done state in I's team, mutates the aggregate, adds a state-change activity and saves. PostgreSQL accepts its original token and advances the stored xmin.

Now resume A with a request that still supplies V. A's tracked entity still has V, so its manual request comparison can pass even though another connection has already saved. A attempts a same-state reorder using its stale tracked token. EF's conditional update cannot match the current row version and throws DbUpdateConcurrencyException. The handler translates that error into ConcurrencyConflictException. No notification is enqueued, the HTTP layer returns 409, and a fresh read retains B's winning state and SortKey.

Compare a second schedule: A starts after B commits but the browser still sends V. A reads the new token and rejects at the explicit Version comparison, before a domain mutation or database save. Both schedules produce a conflict response, but only the first relies on the provider's concurrency check. Explain why testing only the second schedule would leave the actual xmin mapping unverified.

Finally, trace a successful creation with an assignee. The issue and activity commit; then the queue throws. The database row remains present. The aggregate retains its domain events because ClearDomainEvents follows the enqueue loop. A process crash at this point loses that in-memory recovery information. Retention on a live object is useful evidence about ordering, not durable recovery. The course's queue test demonstrates precisely this limit so a future outbox change has a concrete scenario to improve.

## Source excerpt

From [src/NetLinear.Application/Issues/CreateIssueCommand.cs](../src/NetLinear.Application/Issues/CreateIssueCommand.cs).

```csharp
        foreach (var domainEvent in issue.DomainEvents)
        {
            await fanOutQueue.EnqueueAsync(domainEvent, cancellationToken);
        }
        issue.ClearDomainEvents();
```

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
