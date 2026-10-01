using Microsoft.EntityFrameworkCore;
using NetLinear.Api.Services;
using NetLinear.Application.Common;
using NetLinear.Domain.Common;
using NetLinear.Domain.Issues;
using NetLinear.Domain.Organizations;

namespace NetLinear.Tests;

public sealed class ApiExceptionTests
{
    [Fact]
    public void Expected_conflicts_are_409_but_unexpected_failures_are_generic_500()
    {
        foreach (var error in new Exception[] { new ConcurrencyConflictException("stale"), new DbUpdateConcurrencyException("provider internals") })
        {
            var response = ApiExceptionMapper.Map(error, "trace");
            Assert.Equal(409, response.Status); Assert.DoesNotContain("provider", response.Detail);
        }
        var problem = ApiExceptionMapper.Map(new InvalidOperationException("private connection detail"), "trace");
        Assert.Equal(500, problem.Status); Assert.Equal("Internal server error", problem.Title);
        Assert.Equal("An unexpected error occurred.", problem.Detail); Assert.Equal("trace", problem.Instance);
    }

    [Fact]
    public void Counter_overflow_and_invalid_rename_leave_domain_state_unchanged()
    {
        var team = new Team("eng", "Engineering");
        typeof(Team).GetProperty(nameof(Team.NextIssueNumber))!.SetValue(team, int.MaxValue);
        Assert.Throws<DomainException>(() => team.ReserveIssueKey()); Assert.Equal(int.MaxValue, team.NextIssueNumber);
        var issue = new Issue(team.Id, "ENG-1", "Original", null, Guid.NewGuid(), null, null, null);
        Assert.Throws<DomainException>(() => issue.Rename(new string('x', 241))); Assert.Equal("Original", issue.Title);
    }
}
