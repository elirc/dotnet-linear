using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Project : AuditableEntity
{
    private Project() { }

    public Project(Guid teamId, string name, DateOnly? targetDate)
    {
        TeamId = teamId;
        Name = name.Trim();
        TargetDate = targetDate;
    }

    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateOnly? TargetDate { get; private set; }
}
