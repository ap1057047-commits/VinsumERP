using ERP.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/HRMS/[controller]")]
    [Tags("HRMS")]
    public class HrPolicyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HrPolicyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadHrPolicyCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.StartsWith("Success"))
            {
                return Ok(new { success = true, message = result });
            }
            else
            {
                return BadRequest(new { success = false, message = result });
            }
        }
    }
}
