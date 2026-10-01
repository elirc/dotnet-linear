using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Application.Common;

namespace NetLinear.Application.Issues;

public sealed record ChangeIssueStateCommand(Guid IssueId, Guid StateId, decimal? SortKey, uint Version) : IRequest<IssueDto>;

public sealed class ChangeIssueStateCommandValidator : AbstractValidator<ChangeIssueStateCommand>
{
    public ChangeIssueStateCommandValidator()
    {
        RuleFor(command => command.IssueId).NotEmpty();
        RuleFor(command => command.StateId).NotEmpty();
    }
}

public sealed class ChangeIssueStateCommandHandler(IAppDbContext db, ICurrentUser currentUser, INotificationFanOutQueue fanOutQueue)
    : IRequestHandler<ChangeIssueStateCommand, IssueDto>
{
    public async Task<IssueDto> Handle(ChangeIssueStateCommand request, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.SingleOrDefaultAsync(item => item.Id == request.IssueId, cancellationToken)
            ?? throw new NotFoundException("Issue", request.IssueId);

        if (issue.Version != request.Version)
        {
            throw new ConcurrencyConflictException("The issue was modified by another request. Refresh and retry.");
        }

        var states = await db.WorkflowStates
            .Where(state => state.TeamId == issue.TeamId)
            .ToListAsync(cancellationToken);

        var target = states.SingleOrDefault(state => state.Id == request.StateId)
            ?? throw new NotFoundException("WorkflowState", request.StateId);

        issue.MoveToState(request.StateId, states.Select(state => state.Id).ToHashSet(), currentUser.UserId, request.SortKey);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The issue was modified by another request. Refresh and retry.", exception);
        }

        foreach (var domainEvent in issue.DomainEvents)
        {
            await fanOutQueue.EnqueueAsync(domainEvent, cancellationToken);
        }
        issue.ClearDomainEvents();

        return new IssueDto(
            issue.Id,
            issue.Key,
            issue.Title,
            issue.Description,
            issue.Priority,
            issue.Estimate,
            issue.DueDate,
            issue.TeamId,
            issue.StateId,
            target.Name,
            target.Category,
            issue.AssigneeId,
            issue.ProjectId,
            issue.CycleId,
            issue.ParentIssueId,
            issue.SortKey,
            issue.Version);
    }
}
