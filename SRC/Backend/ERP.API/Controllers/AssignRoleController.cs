using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignRoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AssignRoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("users")]
        public async Task<IActionResult> SearchUsers([FromQuery] string prefix = "")
        {
            try
            {
                var result = await _mediator.Send(new SearchUsersQuery { SearchTerm = prefix });
                var list = result.Select(u => $"{u.EmplId} > {u.UserName}");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("user-entries")]
        public async Task<IActionResult> GetUserEntries([FromQuery] string userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode)) return BadRequest("userCode required");
            try
            {
                var result = await _mediator.Send(new GetUserEntriesQuery { UserName = userCode });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetBranchesForRoleQuery());
                var list = result.Select(b => new
                {
                    VAL = b.BranchId,
                    TEXT = $"{b.BranchId} > {b.BranchName}"
                });
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("branch-entries")]
        public async Task<IActionResult> GetBranchEntries([FromQuery] string branch)
        {
            if (string.IsNullOrWhiteSpace(branch)) return BadRequest("branch required");
            try
            {
                var result = await _mediator.Send(new GetBranchEntriesForRoleQuery { BranchId = branch });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class SavePayload
        {
            public string Mode { get; set; } // USER or BRANCH
            public string? UserCode { get; set; }
            public string? Branch { get; set; }
            public string? Limit { get; set; }
            public List<SaveItem>? Items { get; set; }
        }

        public class SaveItem
        {
            public string UserCode { get; set; }
            public bool Checked { get; set; }
            public string ApprovalLevel { get; set; }
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SavePayload model)
        {
            if (model == null) return BadRequest("payload required");
            try
            {
                var command = new SaveRoleCommand
                {
                    Mode = model.Mode,
                    Identifier = model.Mode == "USER" ? model.UserCode : model.Branch,
                    Items = model.Items?.Select(i => new ERP.Application.Commands.SaveItem
                    {
                        Value = i.UserCode,
                        IsChecked = i.Checked,
                        MenuId = i.ApprovalLevel
                    }).ToList()
                };

                var result = await _mediator.Send(command);
                return Ok(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
