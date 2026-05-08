using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/admin/roles")]
    public class RoleAssignController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleAssignController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
            => Ok(await _mediator.Send(new GetRolesQuery()));

        [HttpGet("{roleId}/menus")]
        public async Task<IActionResult> GetMenus(string roleId)
            => Ok(await _mediator.Send(new GetRoleMenusQuery(roleId)));

        [HttpPost("assign")]
        public async Task<IActionResult> Save([FromBody] SaveRoleAssignCommand cmd)
        {
            cmd.UserCode = User.FindFirst("UserCode")?.Value ?? "SYSTEM";

            var result = await _mediator.Send(cmd);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
