# Preflight, atomic persistence and version ownership

A rejected command should leave the observable aggregate unchanged. Before this change, construction could reject a title after the handler had already incremented the team's tracked next number. A later save through that context could persist the gap. Calling the same domain validation before ReserveIssueKey closes that path without relying on an HTTP validator to have executed. The constructor and mutators still validate because other callers can instantiate the domain directly.

Foreign references are another preflight boundary. A project ID that exists in another team is not an acceptable project for the new issue. The query must combine identity with TeamId. A missing assignee also rejects before number reservation. Domain value checks cover title length, description length, defined priority values and the estimate range. Team guards the integer counter's upper boundary before incrementing, so overflow cannot silently wrap it.

A request Version and a database concurrency token address different times. Version tells the handler whether the client is using an outdated representation. EF also keeps the original xmin read by its context; another connection may update the row after that read. PostgreSQL then causes the conditional save to affect no matching row, and EF throws DbUpdateConcurrencyException. Catching that exception at the handler preserves conflict semantics without treating unrelated persistence errors as ordinary contention.

After a failed save, discard the request's context. Its tracked objects may still contain attempted changes even though the database transaction failed. This implementation does not promise to rewind every tracked field. Likewise, enqueue after commit is not an outbox: a crash can lose a notification, and partial enqueue followed by retry can duplicate one. Those operational limits must remain visible in a design review.

## Source excerpt

From [src/NetLinear.Domain/Organizations/Team.cs](../src/NetLinear.Domain/Organizations/Team.cs).

```csharp
    public string ReserveIssueKey()
    {
        if (NextIssueNumber == int.MaxValue)
        {
            throw new DomainException("The team issue number limit has been reached.");
        }
        var key = $"{Key}-{NextIssueNumber}";
        NextIssueNumber++;
        return key;
    }
}
```

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
