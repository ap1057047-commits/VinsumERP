using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrsChallanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DrsChallanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateDrsChallan([FromBody] CreateDrsChallanCommand command)
        {
            try
            {
                // TODO: In a production API, UserCode and UserBranch should be populated from 
                // the authenticated user's context (e.g., from a JWT claim or API token) 
                // instead of relying on the client to send them.

                // Example of populating context data (replace with actual auth logic)
                if (string.IsNullOrWhiteSpace(command.UserBranch)) command.UserBranch = "MUM";
                if (string.IsNullOrWhiteSpace(command.UserCode)) command.UserCode = "USER123";

                var response = await _mediator.Send(command);

                if (response.IsSuccess)
                {
                    return Ok(new
                    {
                        ChallanNo = response.ChallanNo,
                        Message = response.Message
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Error = response.Message,
                        ChallanNo = response.ChallanNo // May be empty
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
