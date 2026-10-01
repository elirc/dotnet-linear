# Follow a command through the actual layers

The API in src/NetLinear.Api/Program.cs receives requests and routes them through MediatR. FluentValidation provides transport-level checks. CreateIssueCommandHandler adds an independent service boundary by calling the Issue validation helpers directly. This matters because the test suite and future internal callers may invoke the handler without passing through the HTTP pipeline.

The handler looks up the team and default workflow state. It then validates that any referenced project and cycle belong to that same team and that an assignee exists. Only after those checks does Team.ReserveIssueKey increment the next number. The new Issue is assigned its detail values, attached to the EF context and saved. A save conflict is translated narrowly to ConcurrencyConflictException. Notification events are enqueued after that save, and the aggregate's event list is cleared only after enqueue succeeds.

The infrastructure mapping uses PostgreSQL xmin for auditable entities and retains the unique TeamId/Key index. Issue has private collection fields and public read-only collection views. The mapping explicitly uses the fields; ignoring the public views prevents EF conventions from discovering the same navigation twice. The activity table therefore remains part of the aggregate save rather than becoming an unrelated test-only representation.

ChangeIssueStateCommandHandler checks the caller's Version before looking up the destination workflow state. Its destination query binds both state ID and issue team. The domain method independently requires a valid target even when the request only reorders an issue inside its current state. The API mapper converts known validation, missing-resource, authorization and concurrency errors into appropriate status codes. Unexpected errors retain HTTP 500 with a generic public description.

## Source excerpt

From [src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs](../src/NetLinear.Application/Issues/ChangeIssueStateCommand.cs).

```csharp
    public async Task<IssueDto> Handle(ChangeIssueStateCommand request, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.SingleOrDefaultAsync(item => item.Id == request.IssueId, cancellationToken)
            ?? throw new NotFoundException("Issue", request.IssueId);

        if (issue.Version != request.Version)
        {
            throw new ConcurrencyConflictException("The issue was modified by another request. Refresh and retry.");
        }

        var states = await db.WorkflowStates
            .Where(state => state.TeamId == issue.TeamId)
            .ToListAsync(cancellationToken);

        var target = states.SingleOrDefault(state => state.Id == request.StateId)
            ?? throw new NotFoundException("WorkflowState", request.StateId);

        issue.MoveToState(request.StateId, states.Select(state => state.Id).ToHashSet(), currentUser.UserId, request.SortKey);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The issue was modified by another request. Refresh and retry.", exception);
        }
```

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
