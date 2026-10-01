using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Application.Issues;
using NetLinear.Application.Common;
using NetLinear.Domain.Common;
using NetLinear.Domain.Issues;
using NetLinear.Domain.Organizations;
using NetLinear.Infrastructure.Persistence;

namespace NetLinear.Tests;

[Collection("Postgres")]
public sealed class IssueHandlerRegressionTests(PostgresFixture database)
{
    private static async Task<(Team Team, WorkflowState State, WorkflowState Done)> Seed(AppDbContext db)
    {
        var team = new Team("R" + Guid.NewGuid().ToString("N")[..6], "Regression");
        var state = new WorkflowState(team.Id, "Todo", WorkflowCategory.Todo, 0); state.MarkDefault();
        var done = new WorkflowState(team.Id, "Done", WorkflowCategory.Done, 1);
        db.Teams.Add(team); db.WorkflowStates.AddRange(state, done); await db.SaveChangesAsync();
        return (team, state, done);
    }
    private static CreateIssueCommand Request(Team team) => new(team.Id, "Valid issue", "Before", IssuePriority.Medium, null, null, null, null, 3);

    [Fact]
    public async Task Create_valid_references_persists_normalized_issue_and_clears_delivered_events()
    {
        await using var db = database.CreateContext(); var (team, _, _) = await Seed(db);
        var user = new User(Guid.NewGuid() + "@example.test", "Assigned");
        var project = new Project(team.Id, "Project", null);
        var cycle = new Cycle(team.Id, "Cycle", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        db.Users.Add(user); db.Projects.Add(project); db.Cycles.Add(cycle); await db.SaveChangesAsync();
        var queue = new TestQueue();
        var result = await new CreateIssueCommandHandler(db, new TestUser(user.Id), queue).Handle(
            Request(team) with { Title = "  Valid issue  ", AssigneeId = user.Id, ProjectId = project.Id, CycleId = cycle.Id }, default);
        Assert.Equal(team.Key + "-1", result.Key); Assert.Equal(2, team.NextIssueNumber); Assert.Equal("Valid issue", result.Title);
        var stored = await db.Issues.SingleAsync(x => x.Id == result.Id);
        Assert.Empty(stored.DomainEvents); Assert.Single(queue.Events);
        await using var check = database.CreateContext();
        Assert.Equal(user.Id, (await check.Issues.SingleAsync(x => x.Id == result.Id)).AssigneeId);
        Assert.Equal(2, await check.ActivityEvents.CountAsync(x => x.IssueId == result.Id));
    }

    [Fact]
    public async Task Invalid_values_preserve_tracked_and_persisted_counter_without_issue_activity_or_events()
    {
        await using var db = database.CreateContext(); var (team, _, _) = await Seed(db); var queue = new TestQueue();
        var handler = new CreateIssueCommandHandler(db, new TestUser(), queue);
        foreach (var request in new[] {
            Request(team) with { Title = " " }, Request(team) with { Title = new string('x', 241) },
            Request(team) with { Description = new string('x', 20001) }, Request(team) with { Priority = (IssuePriority)999 },
            Request(team) with { Estimate = -1 }, Request(team) with { Estimate = 101 } })
        {
            await Assert.ThrowsAsync<DomainException>(() => handler.Handle(request, default));
            Assert.Equal(1, team.NextIssueNumber);
        }
        await using var check = database.CreateContext();
        Assert.Equal(1, (await check.Teams.SingleAsync(x => x.Id == team.Id)).NextIssueNumber);
        Assert.False(await check.Issues.AnyAsync(x => x.TeamId == team.Id)); Assert.Empty(queue.Events);
        Assert.DoesNotContain(db.ChangeTracker.Entries<ActivityEvent>(), x => x.State == EntityState.Added);
    }

    [Fact]
    public async Task Foreign_and_missing_references_fail_before_number_reservation()
    {
        await using var db = database.CreateContext(); var (team, _, _) = await Seed(db); var (other, _, _) = await Seed(db);
        var project = new Project(other.Id, "Other", null); var cycle = new Cycle(other.Id, "Other", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2));
        db.Projects.Add(project); db.Cycles.Add(cycle); await db.SaveChangesAsync(); var queue = new TestQueue();
        var handler = new CreateIssueCommandHandler(db, new TestUser(), queue);
        foreach (var request in new[] { Request(team) with { ProjectId = project.Id }, Request(team) with { CycleId = cycle.Id }, Request(team) with { AssigneeId = Guid.NewGuid() } })
            await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(request, default));
        Assert.Equal(1, team.NextIssueNumber); Assert.Empty(queue.Events);
        Assert.False(await db.Issues.AnyAsync(x => x.TeamId == team.Id));
    }

    [Fact]
    public async Task State_version_and_foreign_target_reject_without_mutation()
    {
        await using var db = database.CreateContext(); var (team, initial, _) = await Seed(db); var (_, foreign, _) = await Seed(db);
        var queue = new TestQueue(); var user = new TestUser();
        var created = await new CreateIssueCommandHandler(db, user, queue).Handle(Request(team), default);
        var handler = new ChangeIssueStateCommandHandler(db, user, queue);
        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => handler.Handle(new(created.Id, initial.Id, 1, created.Version + 1), default));
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new(created.Id, foreign.Id, 1, created.Version), default));
        Assert.Equal(initial.Id, (await db.Issues.SingleAsync(x => x.Id == created.Id)).StateId); Assert.Empty(queue.Events);
    }

    [Fact]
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

    [Fact]
    public async Task Queue_failure_occurs_after_commit_and_retains_events_for_explicit_recovery()
    {
        await using var db = database.CreateContext(); var (team, _, _) = await Seed(db);
        var user = new User(Guid.NewGuid() + "@example.test", "Assigned"); db.Users.Add(user); await db.SaveChangesAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => new CreateIssueCommandHandler(db, new TestUser(), new FailingQueue())
            .Handle(Request(team) with { AssigneeId = user.Id }, default));
        var tracked = await db.Issues.SingleAsync(x => x.TeamId == team.Id); Assert.Single(tracked.DomainEvents);
        await using var check = database.CreateContext(); Assert.True(await check.Issues.AnyAsync(x => x.Id == tracked.Id));
    }

    private sealed class TestUser(Guid? id = null) : ICurrentUser { public Guid? UserId => id; public string? Email => "test@example.test"; public bool IsAuthenticated => true; }
    private sealed class TestQueue : INotificationFanOutQueue { public List<IDomainEvent> Events { get; } = []; public ValueTask EnqueueAsync(IDomainEvent item, CancellationToken _) { Events.Add(item); return ValueTask.CompletedTask; } }
    private sealed class FailingQueue : INotificationFanOutQueue { public ValueTask EnqueueAsync(IDomainEvent item, CancellationToken _) => throw new InvalidOperationException("queue unavailable"); }
}
