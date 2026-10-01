using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Abstractions;
using NetLinear.Application.Common;
using NetLinear.Domain.Issues;

namespace NetLinear.Application.Issues;

public sealed record CreateIssueCommand(
    Guid TeamId,
    string Title,
    string? Description,
    IssuePriority Priority,
    Guid? AssigneeId,
    Guid? ProjectId,
    Guid? CycleId,
    DateOnly? DueDate,
    int? Estimate) : IRequest<IssueDto>;

public sealed class CreateIssueCommandValidator : AbstractValidator<CreateIssueCommand>
{
    public CreateIssueCommandValidator()
    {
        RuleFor(command => command.TeamId).NotEmpty();
        RuleFor(command => command.Title).NotEmpty().MaximumLength(240);
        RuleFor(command => command.Description).MaximumLength(20_000);
        RuleFor(command => command.Estimate).InclusiveBetween(0, 100).When(command => command.Estimate.HasValue);
    }
}

public sealed class CreateIssueCommandHandler(IAppDbContext db, ICurrentUser currentUser, INotificationFanOutQueue fanOutQueue)
    : IRequestHandler<CreateIssueCommand, IssueDto>
{
    public async Task<IssueDto> Handle(CreateIssueCommand request, CancellationToken cancellationToken)
    {
        var team = await db.Teams.SingleOrDefaultAsync(item => item.Id == request.TeamId, cancellationToken)
            ?? throw new NotFoundException("Team", request.TeamId);

        var defaultState = await db.WorkflowStates
            .Where(state => state.TeamId == request.TeamId)
            .OrderByDescending(state => state.IsDefault)
            .ThenBy(state => state.Position)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Default workflow state for team", request.TeamId);

        var issue = new Issue(
            request.TeamId,
            team.ReserveIssueKey(),
            request.Title,
            request.Description,
            defaultState.Id,
            currentUser.UserId,
            request.ProjectId,
            request.CycleId);

        issue.UpdateDetails(request.Description, request.Priority, request.Estimate, request.DueDate);
        issue.Assign(request.AssigneeId, currentUser.UserId);

        db.Issues.Add(issue);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in issue.DomainEvents)
        {
            await fanOutQueue.EnqueueAsync(domainEvent, cancellationToken);
        }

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
            defaultState.Name,
            defaultState.Category,
            issue.AssigneeId,
            issue.ProjectId,
            issue.CycleId,
            issue.ParentIssueId,
            issue.SortKey,
            issue.Version);
    }
}
