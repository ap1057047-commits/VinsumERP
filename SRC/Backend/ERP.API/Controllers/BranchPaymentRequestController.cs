using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchPaymentRequestController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchPaymentRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetBranchPaymentRequestBranchesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("account-suggestions")]
        public async Task<IActionResult> SearchAccounts([FromQuery] string prefix = "")
        {
            try
            {
                var result = await _mediator.Send(new GetAccountSuggestionsQuery(prefix));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("vendor-suggestions")]
        public async Task<IActionResult> SearchVendors([FromQuery] string prefix = "")
        {
            try
            {
                var result = await _mediator.Send(new GetVendorSuggestionsQuery(prefix));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] BranchPaymentSaveRequest model)
        {
            if (model == null) return BadRequest("payload required");
            try
            {
                var result = await _mediator.Send(new SaveBranchPaymentRequestCommand(model));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
