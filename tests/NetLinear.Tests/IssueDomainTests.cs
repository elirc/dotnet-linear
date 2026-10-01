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
    public void UpdateDetails_rejects_out_of_range_estimate_before_mutating()
    {
        var issue = new Issue(Guid.NewGuid(), "ENG-42", "Write tests", "original", Guid.NewGuid(), null, null, null);
        Assert.Throws<DomainException>(() => issue.UpdateDetails("changed", IssuePriority.High, 101, null));
        Assert.Equal("original", issue.Description);
    }

    [Fact]
    public void UpdateDetails_rejects_invalid_priority_and_long_description()
    {
        var issue = new Issue(Guid.NewGuid(), "ENG-42", "Write tests", "original", Guid.NewGuid(), null, null, null);
        Assert.Throws<DomainException>(() => issue.UpdateDetails(new string('x', 20_001), (IssuePriority)999, null, null));
        Assert.Equal("original", issue.Description);
    }

    [Fact]
    public void Same_state_move_still_requires_a_valid_target()
    {
        var stateId = Guid.NewGuid();
        var issue = new Issue(Guid.NewGuid(), "ENG-42", "Write tests", null, stateId, null, null, null);
        Assert.Throws<DomainException>(() => issue.MoveToState(stateId, new HashSet<Guid>(), null));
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
