using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpShipmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpShipmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Pending")]
        public async Task<IActionResult> GetPending()
        {
            var result = await _mediator.Send(new GetCcpShipmentPendingQuery());
            return Ok(result);
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] CcpShipmentRequest req)
        {
            var result = await _mediator.Send(new SubmitCcpShipmentCommand { Request = req });
            return Ok(result);
        }
    }
}

