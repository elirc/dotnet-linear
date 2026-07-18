using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetLinear.Application.Common;
using NetLinear.Application.Issues;
using NetLinear.Application.Issues.Filtering;

namespace NetLinear.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class IssuesController(ISender sender) : ControllerBase
{
    [HttpGet("teams/{teamId:guid}/issues")]
    public async Task<ActionResult<PagedResult<IssueDto>>> List(
        Guid teamId,
        [FromQuery] string? q,
        [FromQuery] Guid[]? stateId,
        [FromQuery] Guid[]? assigneeId,
        [FromQuery] string[]? priority,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var terms = new List<FilterTerm>();
        if (!string.IsNullOrWhiteSpace(q))
        {
            terms.Add(new FilterTerm("text", FilterOperator.Contains, [q]));
        }

        if (stateId?.Length > 0)
        {
            terms.Add(new FilterTerm("stateId", FilterOperator.In, stateId.Select(id => id.ToString()).ToArray()));
        }

        if (assigneeId?.Length > 0)
        {
            terms.Add(new FilterTerm("assigneeId", FilterOperator.In, assigneeId.Select(id => id.ToString()).ToArray()));
        }

        if (priority?.Length > 0)
        {
            terms.Add(new FilterTerm("priority", FilterOperator.In, priority));
        }

        return Ok(await sender.Send(new ListIssuesQuery(teamId, new FilterDefinition(terms), sort, page, pageSize), cancellationToken));
    }

    [HttpGet("issues/{issueId:guid}")]
    public async Task<ActionResult<IssueDto>> Get(Guid issueId, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new GetIssueQuery(issueId), cancellationToken));
    }

    [HttpPost("teams/{teamId:guid}/issues")]
    public async Task<ActionResult<IssueDto>> Create(Guid teamId, CreateIssueRequest request, CancellationToken cancellationToken)
    {
        var issue = await sender.Send(new CreateIssueCommand(
            teamId,
            request.Title,
            request.Description,
            request.Priority,
            request.AssigneeId,
            request.ProjectId,
            request.CycleId,
            request.DueDate,
            request.Estimate), cancellationToken);

        return CreatedAtAction(nameof(Get), new { issueId = issue.Id }, issue);
    }

    [HttpPatch("issues/{issueId:guid}/state")]
    public async Task<ActionResult<IssueDto>> ChangeState(Guid issueId, ChangeIssueStateRequest request, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new ChangeIssueStateCommand(issueId, request.StateId, request.SortKey, request.Version), cancellationToken));
    }

    [HttpGet("issues/{issueId:guid}/activity")]
    public async Task<ActionResult<IReadOnlyList<ActivityEventDto>>> Activity(Guid issueId, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new ListActivityQuery(issueId), cancellationToken));
    }
}

public sealed record CreateIssueRequest(
    string Title,
    string? Description,
    NetLinear.Domain.Issues.IssuePriority Priority,
    Guid? AssigneeId,
    Guid? ProjectId,
    Guid? CycleId,
    DateOnly? DueDate,
    int? Estimate);

public sealed record ChangeIssueStateRequest(Guid StateId, decimal? SortKey, uint Version);
