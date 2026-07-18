using NetLinear.Domain.Issues;

namespace NetLinear.Application.Issues;

public sealed record IssueDto(
    Guid Id,
    string Key,
    string Title,
    string? Description,
    IssuePriority Priority,
    int? Estimate,
    DateOnly? DueDate,
    Guid TeamId,
    Guid StateId,
    string StateName,
    WorkflowCategory StateCategory,
    Guid? AssigneeId,
    Guid? ProjectId,
    Guid? CycleId,
    Guid? ParentIssueId,
    decimal SortKey,
    uint Version);

public sealed record WorkflowStateDto(Guid Id, Guid TeamId, string Name, WorkflowCategory Category, int Position, bool IsDefault);

public sealed record ActivityEventDto(
    Guid Id,
    ActivityEventKind Kind,
    Guid? ActorId,
    string? Field,
    string? OldValue,
    string? NewValue,
    DateTimeOffset OccurredAt);
