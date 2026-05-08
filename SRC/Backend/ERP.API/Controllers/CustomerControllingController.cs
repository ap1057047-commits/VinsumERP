using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-controlling")]
    public class CustomerControllingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerControllingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
            => Ok(await _mediator.Send(new GetBranchQuery()));

        [HttpGet("customers-dropdown")]
        public async Task<IActionResult> GetCustomers([FromQuery] string branchCode)
            => Ok(await _mediator.Send(new GetCustomersByBranchCodeQuery(branchCode)));

        [HttpGet("list")]
        public async Task<IActionResult> GetList(
            [FromQuery] string branch,
            [FromQuery] string customerCode)
            => Ok(await _mediator.Send(new GetCustomerControllingListQuery(branch, customerCode)));

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] List<CustomerControllingUpdateItem> items)
        {
            var success = await _mediator.Send(new UpdateCustomerControllingCommand(items));
            if (!success)
                return BadRequest("No rows selected");

            return Ok(new { Message = "Saved Successfully !!" });
        }

        [HttpGet("controlling-options")]
        public async Task<IActionResult> GetControllingOptions()
            => Ok(await _mediator.Send(new GetControllingBranchOptionsQuery()));
    }
}
