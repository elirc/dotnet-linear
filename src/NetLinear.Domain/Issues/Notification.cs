using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Notification : AuditableEntity
{
    private Notification() { }

    public Notification(Guid userId, Guid issueId, NotificationKind kind, string title, string body)
    {
        UserId = userId;
        IssueId = issueId;
        Kind = kind;
        Title = title.Trim();
        Body = body.Trim();
    }

    public Guid UserId { get; private set; }
    public Guid IssueId { get; private set; }
    public NotificationKind Kind { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public DateTimeOffset? ReadAt { get; private set; }
    public DateTimeOffset? SnoozedUntil { get; private set; }

    public void MarkRead() => ReadAt = DateTimeOffset.UtcNow;
    public void SnoozeUntil(DateTimeOffset until) => SnoozedUntil = until;
}
