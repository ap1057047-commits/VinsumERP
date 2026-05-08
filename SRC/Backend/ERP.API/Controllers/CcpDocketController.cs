using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpDocketController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpDocketController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Dwb")]
        public async Task<IActionResult> GetDwb(string dwbNo)
        {
            var result = await _mediator.Send(new GetCcpDwbQuery { DwbNo = dwbNo });
            return Ok(result);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] CcpDocketUpdatePayload p)
        {
            if (string.IsNullOrEmpty(p?.DwbNo))
                return BadRequest(new { error = "DwbNo required" });

            var result = await _mediator.Send(new UpdateCcpDocketCommand { Payload = p });
            return Ok(result);
        }
    }
}
