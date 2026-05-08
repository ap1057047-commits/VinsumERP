using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/branch-requirement")]
    public class BranchRequirementsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchRequirementsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetTypes()
            => Ok(await _mediator.Send(new GetRequirementTypesQuery()));

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetBranchRequirementQuery()));

        [HttpPost]
        public async Task<IActionResult> Save(
            [FromBody] SaveBranchRequirementsCommand command)
        {
            var result = await _mediator.Send(command);
            return result == "Success"
                ? Ok(new { message = "Success" })
                : BadRequest(new { message = "Failed" });
        }
    }
}
