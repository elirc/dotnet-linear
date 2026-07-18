using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed record IssueAssignedDomainEvent(Guid IssueId, Guid AssigneeId, DateTimeOffset OccurredAt) : IDomainEvent;
public sealed record IssueStateChangedDomainEvent(Guid IssueId, Guid OldStateId, Guid NewStateId, DateTimeOffset OccurredAt) : IDomainEvent;
public sealed record IssueMentionedDomainEvent(Guid IssueId, Guid MentionedUserId, DateTimeOffset OccurredAt) : IDomainEvent;
