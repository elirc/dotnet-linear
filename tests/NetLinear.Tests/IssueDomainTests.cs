using NetLinear.Domain.Common;
using NetLinear.Domain.Issues;

namespace NetLinear.Tests;

public sealed class IssueDomainTests
{
    [Fact]
    public void MoveToState_rejects_target_outside_workflow()
    {
        var stateId = Guid.NewGuid();
        var issue = new Issue(Guid.NewGuid(), "ENG-42", "Write tests", null, stateId, null, null, null);

        var exception = Assert.Throws<DomainException>(() =>
            issue.MoveToState(Guid.NewGuid(), new HashSet<Guid> { stateId }, null));

        Assert.Equal("The requested workflow transition is not valid for this team.", exception.Message);
    }

    [Fact]
    public void Assign_records_activity_and_domain_event()
    {
        var issue = new Issue(Guid.NewGuid(), "ENG-43", "Notify assignee", null, Guid.NewGuid(), null, null, null);
        var assigneeId = Guid.NewGuid();

        issue.Assign(assigneeId, Guid.NewGuid());

        Assert.Equal(assigneeId, issue.AssigneeId);
        Assert.Contains(issue.DomainEvents, item => item is IssueAssignedDomainEvent);
        Assert.Contains(issue.ActivityEvents, item => item.Kind == ActivityEventKind.FieldChanged && item.Field == "assigneeId");
    }
}
