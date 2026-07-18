using Microsoft.EntityFrameworkCore;
using NetLinear.Domain.Issues;
using NetLinear.Domain.Organizations;

namespace NetLinear.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Team> Teams { get; }
    DbSet<Project> Projects { get; }
    DbSet<Cycle> Cycles { get; }
    DbSet<Issue> Issues { get; }
    DbSet<WorkflowState> WorkflowStates { get; }
    DbSet<Label> Labels { get; }
    DbSet<IssueRelation> IssueRelations { get; }
    DbSet<Comment> Comments { get; }
    DbSet<ActivityEvent> ActivityEvents { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<SavedView> SavedViews { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
