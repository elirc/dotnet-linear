# Validate before allocating the issue number

Start with CreateIssueCommandHandler and the original source snapshot. The important ordering is validation, reference lookup, allocation, mutation, persistence and notification. Moving only the title check into an API endpoint would leave direct handler calls vulnerable. The implemented handler calls Issue.ValidateTitle and Issue.ValidateDetails first, using exactly the same rules as the aggregate. It checks related rows before Team.ReserveIssueKey is evaluated as a constructor argument.

The domain helpers reject blank or overlong trimmed titles, descriptions longer than twenty thousand characters, undefined priority enum values and estimates outside zero through one hundred. Rename performs its check before assignment. UpdateDetails performs all checks before assigning any of its properties, so a late invalid estimate does not leave an already changed description. Positive tests still create an issue, normalize its title and verify persisted assignment and activity.

The save boundary catches DbUpdateConcurrencyException and wraps it in the application's typed conflict exception. ChangeIssueStateCommandHandler uses that same type for a stale supplied Version. ApiExceptionMapper hides provider diagnostics in a generic conflict detail and supplies a generic detail for unexpected failures. Domain and validation errors retain useful user-facing explanations.

The first PostgreSQL regression run exposed a separate blocker in the existing EF mapping. Both public Issue collection views and explicit private field navigations were discovered. Ignoring only the duplicate public views keeps the original field navigation names and allows the production model to initialize. A subsequent real save exposed EF interpreting newly discovered child entities as existing rows because their GUIDs were already populated. The production model now declares domain-generated entity IDs with ValueGeneratedNever, so appended activity is inserted correctly. No portable SQLite substitute or test-only mapping switch is used. The tests therefore exercise the same xmin and JSON mapping as the API.

## Source excerpt

From [src/NetLinear.Application/Issues/CreateIssueCommand.cs](../src/NetLinear.Application/Issues/CreateIssueCommand.cs).

```csharp
        Issue.ValidateTitle(request.Title);
        Issue.ValidateDetails(request.Description, request.Priority, request.Estimate);

        var team = await db.Teams.SingleOrDefaultAsync(item => item.Id == request.TeamId, cancellationToken)
            ?? throw new NotFoundException("Team", request.TeamId);

        var defaultState = await db.WorkflowStates
            .Where(state => state.TeamId == request.TeamId)
            .OrderByDescending(state => state.IsDefault)
            .ThenBy(state => state.Position)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Default workflow state for team", request.TeamId);

        if (request.ProjectId.HasValue && !await db.Projects.AnyAsync(item => item.Id == request.ProjectId && item.TeamId == request.TeamId, cancellationToken))
            throw new NotFoundException("Project for team", request.ProjectId.Value);
        if (request.CycleId.HasValue && !await db.Cycles.AnyAsync(item => item.Id == request.CycleId && item.TeamId == request.TeamId, cancellationToken))
            throw new NotFoundException("Cycle for team", request.CycleId.Value);
        if (request.AssigneeId.HasValue && !await db.Users.AnyAsync(item => item.Id == request.AssigneeId.Value, cancellationToken))
            throw new NotFoundException("Assignee", request.AssigneeId.Value);

        var issue = new Issue(
            request.TeamId,
            team.ReserveIssueKey(),
            request.Title,
            request.Description,
            defaultState.Id,
            currentUser.UserId,
            request.ProjectId,
            request.CycleId);

        issue.UpdateDetails(request.Description, request.Priority, request.Estimate, request.DueDate);
        issue.Assign(request.AssigneeId, currentUser.UserId);

        db.Issues.Add(issue);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The team changed while allocating the issue key. Refresh and retry.", exception);
        }
```

## Course navigation

[README](README.md) / [01-CODEBASE-MAP](01-CODEBASE-MAP.md) / [02-CONCEPTS](02-CONCEPTS.md) / [03-WORKED-CHANGE](03-WORKED-CHANGE.md) / [04-TESTING-AND-DEBUGGING](04-TESTING-AND-DEBUGGING.md) / [05-PRACTICE](05-PRACTICE.md) / [06-SOLUTIONS-AND-REVIEW](06-SOLUTIONS-AND-REVIEW.md) / [07-TRACE-LAB](07-TRACE-LAB.md) / [VERIFICATION](VERIFICATION.md)
