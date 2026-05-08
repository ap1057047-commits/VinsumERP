using ERP.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/einvoice")]
    public class EInvoiceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EInvoiceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelEInvoiceCommand cmd)
        {
            var result = await _mediator.Send(cmd);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
