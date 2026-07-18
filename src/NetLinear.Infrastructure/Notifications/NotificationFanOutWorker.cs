using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetLinear.Domain.Issues;
using NetLinear.Infrastructure.Persistence;

namespace NetLinear.Infrastructure.Notifications;

public sealed class NotificationFanOutWorker(
    NotificationFanOutChannel channel,
    IServiceScopeFactory scopeFactory,
    ILogger<NotificationFanOutWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var domainEvent in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await HandleAsync(domainEvent, stoppingToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Notification fan-out failed for {EventType}", domainEvent.GetType().Name);
            }
        }
    }

    private async Task HandleAsync(object domainEvent, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        switch (domainEvent)
        {
            case IssueAssignedDomainEvent assigned:
                await CreateAssignmentAsync(db, assigned, cancellationToken);
                break;
            case IssueStateChangedDomainEvent changed:
                await CreateStateChangeAsync(db, changed, cancellationToken);
                break;
        }
    }

    private static async Task CreateAssignmentAsync(AppDbContext db, IssueAssignedDomainEvent assigned, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.AsNoTracking().SingleAsync(item => item.Id == assigned.IssueId, cancellationToken);
        db.Notifications.Add(new Notification(assigned.AssigneeId, issue.Id, NotificationKind.Assignment, $"{issue.Key} assigned to you", issue.Title));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task CreateStateChangeAsync(AppDbContext db, IssueStateChangedDomainEvent changed, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.AsNoTracking().SingleAsync(item => item.Id == changed.IssueId, cancellationToken);
        if (!issue.AssigneeId.HasValue)
        {
            return;
        }

        db.Notifications.Add(new Notification(issue.AssigneeId.Value, issue.Id, NotificationKind.StateChange, $"{issue.Key} changed state", issue.Title));
        await db.SaveChangesAsync(cancellationToken);
    }
}
