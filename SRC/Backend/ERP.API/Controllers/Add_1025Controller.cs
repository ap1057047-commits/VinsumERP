using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Add_1025Controller : ControllerBase
    {
        private readonly IMediator _mediator;

        public Add_1025Controller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("unreceived")]
        public async Task<ActionResult<List<UnreceivedChallanDto>>> GetUnreceivedChallans(
            [FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("BranchCode is required.");
                }

                var query = new GetUnreceivedChallansQuery
                {
                    BranchCode = branchCode
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<SearchChallanResponseDto>> SearchChallan(
            [FromQuery] string challanNo,
            [FromQuery] string branchCode,
            [FromQuery] string userCode)
        {
            var query = new SearchChallanQuery
            {
                ChallanNo = challanNo,
                BranchCode = branchCode,
                UserCode = userCode
            };

            var response = await _mediator.Send(query);
            return Ok(response);
        }

        [HttpPost("receive")]
        public async Task<IActionResult> ReceiveChallan([FromBody] ReceiveChallanRequest request)
        {
            var command = new ReceiveChallan
            {
                Request = request
            };

            var result = await _mediator.Send(command);
            return Ok(new { success = result });
        }
    }
}
