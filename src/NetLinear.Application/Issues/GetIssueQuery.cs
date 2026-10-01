using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Application.Common;

namespace NetLinear.Application.Issues;

public sealed record GetIssueQuery(Guid IssueId) : IRequest<IssueDto>;

public sealed class GetIssueQueryHandler(IAppDbContext db) : IRequestHandler<GetIssueQuery, IssueDto>
{
    public async Task<IssueDto> Handle(GetIssueQuery request, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.AsNoTracking()
            .Where(item => item.Id == request.IssueId)
            .Select(item => new IssueDto(
                item.Id,
                item.Key,
                item.Title,
                item.Description,
                item.Priority,
                item.Estimate,
                item.DueDate,
                item.TeamId,
                item.StateId,
                db.WorkflowStates.Where(state => state.Id == item.StateId).Select(state => state.Name).First(),
                db.WorkflowStates.Where(state => state.Id == item.StateId).Select(state => state.Category).First(),
                item.AssigneeId,
                item.ProjectId,
                item.CycleId,
                item.ParentIssueId,
                item.SortKey,
                item.Version))
            .SingleOrDefaultAsync(cancellationToken);

        return issue ?? throw new NotFoundException("Issue", request.IssueId);
    }
}
