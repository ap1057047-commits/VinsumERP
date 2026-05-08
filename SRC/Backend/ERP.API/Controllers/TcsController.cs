using ERP.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/tcs")]
    public class TcsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TcsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-challan")]
        public async Task<IActionResult> AddChallan([FromBody] AddChallanToTcsCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
