using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Application.Common;
using NetLinear.Application.Issues.Filtering;

namespace NetLinear.Application.Issues;

public sealed record ListIssuesQuery(
    Guid TeamId,
    FilterDefinition? Filter,
    string? Sort,
    int Page = 1,
    int PageSize = 50) : IRequest<PagedResult<IssueDto>>;

public sealed class ListIssuesQueryHandler(IAppDbContext db) : IRequestHandler<ListIssuesQuery, PagedResult<IssueDto>>
{
    public async Task<PagedResult<IssueDto>> Handle(ListIssuesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var query = IssueFilterEngine.Apply(db.Issues.AsNoTracking().Where(issue => issue.TeamId == request.TeamId), request.Filter);

        query = request.Sort?.ToLowerInvariant() switch
        {
            "priority" => query.OrderByDescending(issue => issue.Priority).ThenBy(issue => issue.SortKey),
            "due" => query.OrderBy(issue => issue.DueDate == null).ThenBy(issue => issue.DueDate),
            "created" => query.OrderByDescending(issue => issue.CreatedAt),
            _ => query.OrderBy(issue => issue.SortKey)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(issue => new IssueDto(
                issue.Id,
                issue.Key,
                issue.Title,
                issue.Description,
                issue.Priority,
                issue.Estimate,
                issue.DueDate,
                issue.TeamId,
                issue.StateId,
                db.WorkflowStates.Where(state => state.Id == issue.StateId).Select(state => state.Name).First(),
                db.WorkflowStates.Where(state => state.Id == issue.StateId).Select(state => state.Category).First(),
                issue.AssigneeId,
                issue.ProjectId,
                issue.CycleId,
                issue.ParentIssueId,
                issue.SortKey,
                issue.Version))
            .ToListAsync(cancellationToken);

        return new PagedResult<IssueDto>(items, page, pageSize, total);
    }
}
