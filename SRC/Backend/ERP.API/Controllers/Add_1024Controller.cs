using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Add_1024Controller : ControllerBase
    {
        private readonly IMediator _mediator;

        public Add_1024Controller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("pending")]
        public async Task<ActionResult<List<PendingSupplementaryChallanDto>>> GetPendingSupplementaryChallans(
            [FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("BranchCode is required.");
                }

                var query = new GetPendingSupplementaryChallansQuery
                {
                    BranchCode = branchCode
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }
    }
}
