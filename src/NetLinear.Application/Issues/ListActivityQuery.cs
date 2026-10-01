using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;

namespace NetLinear.Application.Issues;

public sealed record ListActivityQuery(Guid IssueId) : IRequest<IReadOnlyList<ActivityEventDto>>;

public sealed class ListActivityQueryHandler(IAppDbContext db) : IRequestHandler<ListActivityQuery, IReadOnlyList<ActivityEventDto>>
{
    public async Task<IReadOnlyList<ActivityEventDto>> Handle(ListActivityQuery request, CancellationToken cancellationToken)
    {
        return await db.ActivityEvents.AsNoTracking()
            .Where(item => item.IssueId == request.IssueId)
            .OrderByDescending(item => item.OccurredAt)
            .Select(item => new ActivityEventDto(item.Id, item.Kind, item.ActorId, item.Field, item.OldValue, item.NewValue, item.OccurredAt))
            .ToListAsync(cancellationToken);
    }
}
