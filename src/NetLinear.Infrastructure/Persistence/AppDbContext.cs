using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Domain.Common;
using NetLinear.Domain.Issues;
using NetLinear.Domain.Organizations;

namespace NetLinear.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Cycle> Cycles => Set<Cycle>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<WorkflowState> WorkflowStates => Set<WorkflowState>();
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<IssueRelation> IssueRelations => Set<IssueRelation>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<ActivityEvent> ActivityEvents => Set<ActivityEvent>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SavedView> SavedViews => Set<SavedView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("netlinear");

        modelBuilder.Entity<User>(builder =>
        {
            builder.HasIndex(user => user.Email).IsUnique();
            builder.Property(user => user.Email).HasMaxLength(320);
            builder.Property(user => user.DisplayName).HasMaxLength(160);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Team>(builder =>
        {
            builder.HasIndex(team => team.Key).IsUnique();
            builder.Property(team => team.Key).HasMaxLength(12);
            builder.Property(team => team.Name).HasMaxLength(160);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<WorkflowState>(builder =>
        {
            builder.HasIndex(state => new { state.TeamId, state.Name }).IsUnique();
            builder.Property(state => state.Name).HasMaxLength(80);
            builder.Property(state => state.Category).HasConversion<string>().HasMaxLength(40);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Project>(builder =>
        {
            builder.Property(project => project.Name).HasMaxLength(180);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Cycle>(builder =>
        {
            builder.Property(cycle => cycle.Name).HasMaxLength(120);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Label>(builder =>
        {
            builder.HasIndex(label => new { label.TeamId, label.Name }).IsUnique();
            builder.Property(label => label.Name).HasMaxLength(80);
            builder.Property(label => label.Color).HasMaxLength(20);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Issue>(builder =>
        {
            builder.HasIndex(issue => new { issue.TeamId, issue.Key }).IsUnique();
            builder.HasIndex(issue => new { issue.TeamId, issue.StateId, issue.SortKey });
            builder.Property(issue => issue.Key).HasMaxLength(32);
            builder.Property(issue => issue.Title).HasMaxLength(240);
            builder.Property(issue => issue.Description).HasMaxLength(20_000);
            builder.Property(issue => issue.Priority).HasConversion<string>().HasMaxLength(40);
            // These public read-only views share the explicitly mapped backing fields.
            // Ignore convention-discovered views to avoid duplicate EF navigations.
            builder.Ignore(issue => issue.Labels);
            builder.Ignore(issue => issue.Comments);
            builder.Ignore(issue => issue.ActivityEvents);
            builder.HasMany(typeof(Label), "_labels").WithMany();
            builder.HasMany(typeof(Comment), "_comments").WithOne().HasForeignKey(nameof(Comment.IssueId));
            builder.HasMany(typeof(ActivityEvent), "_activityEvents").WithOne().HasForeignKey(nameof(ActivityEvent.IssueId));
            builder.Navigation("_labels").UsePropertyAccessMode(PropertyAccessMode.Field);
            builder.Navigation("_comments").UsePropertyAccessMode(PropertyAccessMode.Field);
            builder.Navigation("_activityEvents").UsePropertyAccessMode(PropertyAccessMode.Field);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Comment>(builder =>
        {
            builder.Property(comment => comment.Body).HasMaxLength(20_000);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<ActivityEvent>(builder =>
        {
            builder.Property(item => item.Kind).HasConversion<string>().HasMaxLength(40);
            builder.Property(item => item.Field).HasMaxLength(80);
            builder.Property(item => item.OldValue).HasMaxLength(1_000);
            builder.Property(item => item.NewValue).HasMaxLength(1_000);
        });

        modelBuilder.Entity<IssueRelation>(builder =>
        {
            builder.HasIndex(relation => new { relation.SourceIssueId, relation.TargetIssueId, relation.Type }).IsUnique();
            builder.Property(relation => relation.Type).HasConversion<string>().HasMaxLength(40);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<Notification>(builder =>
        {
            builder.HasIndex(notification => new { notification.UserId, notification.ReadAt });
            builder.Property(notification => notification.Kind).HasConversion<string>().HasMaxLength(40);
            builder.Property(notification => notification.Title).HasMaxLength(240);
            builder.Property(notification => notification.Body).HasMaxLength(1_000);
            ConfigureAuditable(builder);
        });

        modelBuilder.Entity<SavedView>(builder =>
        {
            builder.HasIndex(view => new { view.OwnerId, view.TeamId, view.Name }).IsUnique();
            builder.Property(view => view.Name).HasMaxLength(120);
            builder.Property(view => view.Filter).HasColumnType("jsonb");
            ConfigureAuditable(builder);
        });

        // Domain entities allocate their own GUIDs. A new activity/comment discovered
        // through a tracked aggregate must be inserted, not mistaken for an existing row.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (typeof(Entity).IsAssignableFrom(entityType.ClrType))
                modelBuilder.Entity(entityType.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
        }

        Seed(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    private static void ConfigureAuditable<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> builder)
        where TEntity : AuditableEntity
    {
        builder.Property(entity => entity.Version).IsRowVersion().HasColumnName("xmin");
        builder.HasQueryFilter(entity => entity.DeletedAt == null);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var teamId = Guid.Parse("3a0da2f0-7a3f-41df-b86a-830aa9b02f21");
        var userId = Guid.Parse("88cbf42e-8ac9-4733-908b-bf7df5240fbd");
        var backlogId = Guid.Parse("870e7a04-1698-4a61-af69-c14d79b51d3d");
        var todoId = Guid.Parse("b831cf45-2099-489d-87a3-3eec249ce785");
        var progressId = Guid.Parse("341502dc-d76a-426d-b6d4-aef508fb322c");
        var doneId = Guid.Parse("95782319-282f-4bc1-bbcf-8e801fc99b6b");
        var canceledId = Guid.Parse("9f0adfbd-3544-48ce-8b8c-fdfb0ceab750");

        modelBuilder.Entity<User>().HasData(new
        {
            Id = userId,
            Email = "demo@netlinear.local",
            DisplayName = "Demo User",
            EmailNotificationsEnabled = true,
            InAppNotificationsEnabled = true,
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            Version = 0u
        });

        modelBuilder.Entity<Team>().HasData(new
        {
            Id = teamId,
            Key = "ENG",
            Name = "Engineering",
            NextIssueNumber = 4,
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            Version = 0u
        });

        modelBuilder.Entity<WorkflowState>().HasData(
            State(backlogId, teamId, "Backlog", WorkflowCategory.Backlog, 0, true),
            State(todoId, teamId, "Todo", WorkflowCategory.Todo, 1, false),
            State(progressId, teamId, "In Progress", WorkflowCategory.InProgress, 2, false),
            State(doneId, teamId, "Done", WorkflowCategory.Done, 3, false),
            State(canceledId, teamId, "Canceled", WorkflowCategory.Canceled, 4, false));

        modelBuilder.Entity<Issue>().HasData(
            IssueSeed(Guid.Parse("56c13f66-7c5c-4bff-b540-032a53a37c92"), teamId, "ENG-1", "Design workflow transition rules", progressId, userId, 1000m, IssuePriority.High),
            IssueSeed(Guid.Parse("fb209088-8632-4bcb-a7e8-b8acfc98ea5d"), teamId, "ENG-2", "Ship optimistic kanban drag updates", todoId, userId, 2000m, IssuePriority.Urgent),
            IssueSeed(Guid.Parse("7d060a5c-bf3a-4908-9315-c926425daebb"), teamId, "ENG-3", "Add notification inbox empty state", backlogId, null, 3000m, IssuePriority.Medium));

        static object State(Guid id, Guid teamId, string name, WorkflowCategory category, int position, bool isDefault) => new
        {
            Id = id,
            TeamId = teamId,
            Name = name,
            Category = category,
            Position = position,
            IsDefault = isDefault,
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            Version = 0u
        };

        static object IssueSeed(Guid id, Guid teamId, string key, string title, Guid stateId, Guid? assigneeId, decimal sortKey, IssuePriority priority) => new
        {
            Id = id,
            TeamId = teamId,
            Key = key,
            Title = title,
            Description = "Seeded issue for local development.",
            Priority = priority,
            StateId = stateId,
            AssigneeId = assigneeId,
            CreatorId = assigneeId,
            SortKey = sortKey,
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            Version = 0u
        };
    }
}
