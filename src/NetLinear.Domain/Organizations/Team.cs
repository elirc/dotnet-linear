using NetLinear.Domain.Common;
using NetLinear.Domain.Issues;

namespace NetLinear.Domain.Organizations;

public sealed class Team : AuditableEntity
{
    private readonly List<WorkflowState> _workflowStates = [];

    private Team() { }

    public Team(string key, string name)
    {
        Key = key.Trim().ToUpperInvariant();
        Name = name.Trim();
    }

    public string Key { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int NextIssueNumber { get; private set; } = 1;
    public IReadOnlyCollection<WorkflowState> WorkflowStates => _workflowStates.AsReadOnly();

    public string ReserveIssueKey()
    {
        if (NextIssueNumber == int.MaxValue)
        {
            throw new DomainException("The team issue number limit has been reached.");
        }
        var key = $"{Key}-{NextIssueNumber}";
        NextIssueNumber++;
        return key;
    }
}
