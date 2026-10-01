using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class IssueRelation : AuditableEntity
{
    private IssueRelation() { }

    public IssueRelation(Guid sourceIssueId, Guid targetIssueId, IssueRelationType type)
    {
        if (sourceIssueId == targetIssueId)
        {
            throw new DomainException("An issue cannot relate to itself.");
        }

        SourceIssueId = sourceIssueId;
        TargetIssueId = targetIssueId;
        Type = type;
    }

    public Guid SourceIssueId { get; private set; }
    public Guid TargetIssueId { get; private set; }
    public IssueRelationType Type { get; private set; }
}
