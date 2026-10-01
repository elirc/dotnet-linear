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
        Issue.ValidateTitle(request.Title);
        Issue.ValidateDetails(request.Description, request.Priority, request.Estimate);

        var team = await db.Teams.SingleOrDefaultAsync(item => item.Id == request.TeamId, cancellationToken)
            ?? throw new NotFoundException("Team", request.TeamId);

        var defaultState = await db.WorkflowStates
            .Where(state => state.TeamId == request.TeamId)
            .OrderByDescending(state => state.IsDefault)
            .ThenBy(state => state.Position)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Default workflow state for team", request.TeamId);

        if (request.ProjectId.HasValue && !await db.Projects.AnyAsync(item => item.Id == request.ProjectId && item.TeamId == request.TeamId, cancellationToken))
            throw new NotFoundException("Project for team", request.ProjectId.Value);
        if (request.CycleId.HasValue && !await db.Cycles.AnyAsync(item => item.Id == request.CycleId && item.TeamId == request.TeamId, cancellationToken))
            throw new NotFoundException("Cycle for team", request.CycleId.Value);
        if (request.AssigneeId.HasValue && !await db.Users.AnyAsync(item => item.Id == request.AssigneeId.Value, cancellationToken))
            throw new NotFoundException("Assignee", request.AssigneeId.Value);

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
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The team changed while allocating the issue key. Refresh and retry.", exception);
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
