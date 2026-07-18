using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class WorkflowState : AuditableEntity
{
    private WorkflowState() { }

    public WorkflowState(Guid teamId, string name, WorkflowCategory category, int position)
    {
        TeamId = teamId;
        Name = name.Trim();
        Category = category;
        Position = position;
    }

    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public WorkflowCategory Category { get; private set; }
    public int Position { get; private set; }
    public bool IsDefault { get; private set; }

    public void MarkDefault() => IsDefault = true;
}
