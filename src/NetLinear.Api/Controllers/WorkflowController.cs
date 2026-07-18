using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetLinear.Application.Issues;

namespace NetLinear.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/teams/{teamId:guid}/workflow-states")]
public sealed class WorkflowController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkflowStateDto>>> List(Guid teamId, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new ListWorkflowStatesQuery(teamId), cancellationToken));
    }
}
