using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-contract")]
    public class CustomerContractController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerContractController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("zones")]
        public async Task<IActionResult> GetZoneDropdownQuery()
            => Ok(await _mediator.Send(new GetZoneDropdownQuery()));

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranchDropdownByZoneQuery(string zone)
            => Ok(await _mediator.Send(new GetBranchDropdownByZoneQuery { Zone = zone }));

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers(string branch)
            => Ok(await _mediator.Send(
                new GetCustomersByBranchQuery { Branch = branch }));

        [HttpPost("summary")]
        public async Task<IActionResult> Summary(
            [FromBody] GetContractSummaryQuery q)
            => Ok(await _mediator.Send(q));

        [HttpPost("detail")]
        public async Task<IActionResult> Detail(
            [FromBody] GetContractDetailQuery q)
            => Ok(await _mediator.Send(q));
    }
}
