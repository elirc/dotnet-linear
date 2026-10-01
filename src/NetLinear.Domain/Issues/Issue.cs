using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Issue : AuditableEntity
{
    private readonly List<Label> _labels = [];
    private readonly List<Comment> _comments = [];
    private readonly List<ActivityEvent> _activityEvents = [];

    private Issue() { }

    public Issue(
        Guid teamId,
        string key,
        string title,
        string? description,
        Guid stateId,
        Guid? creatorId,
        Guid? projectId,
        Guid? cycleId)
    {
        ValidateTitle(title);
        ValidateDetails(description, IssuePriority.Medium, null);
        TeamId = teamId;
        Key = key;
        Rename(title);
        Description = description;
        StateId = stateId;
        CreatorId = creatorId;
        ProjectId = projectId;
        CycleId = cycleId;
        SortKey = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        AddActivity(ActivityEventKind.Created, creatorId, null, null, title);
    }

    public Guid TeamId { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public IssuePriority Priority { get; private set; } = IssuePriority.Medium;
    public int? Estimate { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public Guid StateId { get; private set; }
    public Guid? AssigneeId { get; private set; }
    public Guid? CreatorId { get; private set; }
    public Guid? ProjectId { get; private set; }
    public Guid? CycleId { get; private set; }
    public Guid? ParentIssueId { get; private set; }
    public decimal SortKey { get; private set; }
    public IReadOnlyCollection<Label> Labels => _labels.AsReadOnly();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<ActivityEvent> ActivityEvents => _activityEvents.AsReadOnly();

    public void Rename(string title)
    {
        ValidateTitle(title);

        Title = title.Trim();
    }

    public static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 240)
            throw new DomainException("Issue title must contain 1 to 240 characters.");
    }

    public static void ValidateDetails(string? description, IssuePriority priority, int? estimate)
    {
        if (!Enum.IsDefined(priority)) throw new DomainException("Issue priority is invalid.");
        if (estimate is < 0 or > 100) throw new DomainException("Issue estimate must be between 0 and 100.");
        if (description is { Length: > 20_000 }) throw new DomainException("Issue description is too long.");
    }

    public void UpdateDetails(string? description, IssuePriority priority, int? estimate, DateOnly? dueDate)
    {
        ValidateDetails(description, priority, estimate);
        Description = description;
        Priority = priority;
        Estimate = estimate;
        DueDate = dueDate;
    }

    public void Assign(Guid? assigneeId, Guid? actorId)
    {
        if (AssigneeId == assigneeId)
        {
            return;
        }

        var oldValue = AssigneeId?.ToString();
        AssigneeId = assigneeId;
        AddActivity(ActivityEventKind.FieldChanged, actorId, "assigneeId", oldValue, assigneeId?.ToString());

        if (assigneeId.HasValue)
        {
            AddDomainEvent(new IssueAssignedDomainEvent(Id, assigneeId.Value, DateTimeOffset.UtcNow));
        }
    }

    public void MoveToState(Guid newStateId, IReadOnlySet<Guid> validTargetStateIds, Guid? actorId, decimal? sortKey = null)
    {
        if (!validTargetStateIds.Contains(newStateId))
        {
            throw new DomainException("The requested workflow transition is not valid for this team.");
        }
        if (StateId == newStateId)
        {
            if (sortKey.HasValue)
            {
                SortKey = sortKey.Value;
            }
            return;
        }

        var oldStateId = StateId;
        StateId = newStateId;
        SortKey = sortKey ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        AddActivity(ActivityEventKind.StateChanged, actorId, "stateId", oldStateId.ToString(), newStateId.ToString());
        AddDomainEvent(new IssueStateChangedDomainEvent(Id, oldStateId, newStateId, DateTimeOffset.UtcNow));
    }

    public Comment AddComment(string body, Guid? authorId)
    {
        var comment = new Comment(Id, authorId, body);
        _comments.Add(comment);
        AddActivity(ActivityEventKind.Commented, authorId, null, null, body);
        return comment;
    }

    private void AddActivity(ActivityEventKind kind, Guid? actorId, string? field, string? oldValue, string? newValue)
    {
        _activityEvents.Add(new ActivityEvent(Id, actorId, kind, field, oldValue, newValue));
    }
}
