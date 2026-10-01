using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class ActivityEvent : Entity
{
    private ActivityEvent() { }

    public ActivityEvent(Guid issueId, Guid? actorId, ActivityEventKind kind, string? field, string? oldValue, string? newValue)
    {
        IssueId = issueId;
        ActorId = actorId;
        Kind = kind;
        Field = field;
        OldValue = oldValue;
        NewValue = newValue;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid IssueId { get; private set; }
    public Guid? ActorId { get; private set; }
    public ActivityEventKind Kind { get; private set; }
    public string? Field { get; private set; }
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
}
