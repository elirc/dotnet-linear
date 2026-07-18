using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;

namespace NetLinear.Application.Issues;

public sealed record ListWorkflowStatesQuery(Guid TeamId) : IRequest<IReadOnlyList<WorkflowStateDto>>;

public sealed class ListWorkflowStatesQueryHandler(IAppDbContext db)
    : IRequestHandler<ListWorkflowStatesQuery, IReadOnlyList<WorkflowStateDto>>
{
    public async Task<IReadOnlyList<WorkflowStateDto>> Handle(ListWorkflowStatesQuery request, CancellationToken cancellationToken)
    {
        return await db.WorkflowStates.AsNoTracking()
            .Where(state => state.TeamId == request.TeamId)
            .OrderBy(state => state.Category)
            .ThenBy(state => state.Position)
            .Select(state => new WorkflowStateDto(state.Id, state.TeamId, state.Name, state.Category, state.Position, state.IsDefault))
            .ToListAsync(cancellationToken);
    }
}
