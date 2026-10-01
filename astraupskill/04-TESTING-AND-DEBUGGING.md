# Use a real provider and inspect the failure boundary

IssueDomainTests exercises domain state transitions and invalid values without a database. ApiExceptionTests checks the distinction between a known conflict and an unexpected exception, as well as counter overflow and rejected rename behavior. IssueHandlerRegressionTests uses the production AppDbContext with PostgreSQL. Its fixture creates a unique database on an explicitly selected loopback test server, or starts its own Testcontainers PostgreSQL instance when no server override is supplied.

The handler success test uses real team, project, cycle and assignee rows and rereads the saved issue through another context. Negative input tests check both the tracked team counter and its persisted value. Foreign references must fail before any issue or notification appears. These assertions make a test stronger than simply expecting an exception from a path that might also reject every valid command.

The xmin test keeps two independent contexts alive. The losing context reads first; the winning context saves a state change; then the loser attempts a save using its stale tracked token. The test verifies the winner's stored state and sort key, a single accepted state-change event and no losing notification. This is a real provider concurrency result, not a mock that returns zero on demand.

The health smoke test starts the ASP.NET application through WebApplicationFactory and calls /healthz with the fixture connection. It validates application startup and database health, but it is not a complete authenticated browser workflow. The queue-failure test intentionally throws after persistence and verifies that the issue remains committed and its undelivered events remain on the tracked aggregate. That result documents a delivery gap; it does not establish an automatic retry mechanism.

## Source excerpt

From [tests/NetLinear.Tests/IssueHandlerRegressionTests.cs](../tests/NetLinear.Tests/IssueHandlerRegressionTests.cs).

```csharp
    public async Task Actual_xmin_save_conflict_preserves_winner_and_does_not_enqueue_loser_events()
    {
        await using var setup = database.CreateContext(); var (team, initial, done) = await Seed(setup);
        var created = await new CreateIssueCommandHandler(setup, new TestUser(), new TestQueue()).Handle(Request(team), default);
        await using var winner = database.CreateContext(); await using var loser = database.CreateContext();
        var stale = await loser.Issues.SingleAsync(x => x.Id == created.Id);
        var winnerQueue = new TestQueue(); var loserQueue = new TestQueue();
        await new ChangeIssueStateCommandHandler(winner, new TestUser(), winnerQueue).Handle(new(created.Id, done.Id, 20, created.Version), default);
        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => new ChangeIssueStateCommandHandler(loser, new TestUser(), loserQueue)
            .Handle(new(created.Id, initial.Id, 30, stale.Version), default));
        Assert.Single(winnerQueue.Events); Assert.Empty(loserQueue.Events);
        await using var check = database.CreateContext(); var stored = await check.Issues.SingleAsync(x => x.Id == created.Id);
        Assert.Equal(done.Id, stored.StateId); Assert.Equal(20, stored.SortKey);
        Assert.Equal(2, await check.ActivityEvents.CountAsync(x => x.IssueId == created.Id));
    }
```

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
