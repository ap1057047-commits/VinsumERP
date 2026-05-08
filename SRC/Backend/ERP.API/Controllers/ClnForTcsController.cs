using ERP.Application.Commands;
using ERP.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClnForTcsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClnForTcsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] ClnForTcsSubmitRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req?.ChallanNumbers))
                    return BadRequest(new { error = "Challan Number is required" });

                if (string.IsNullOrWhiteSpace(req?.Type))
                    return BadRequest(new { error = "Type is required" });

                if (req.Type != "TCS" && req.Type != "DRS")
                    return BadRequest(new { error = "Invalid Type. Must be TCS or DRS" });

                var result = await _mediator.Send(new SubmitClnForTcsCommand(req));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
