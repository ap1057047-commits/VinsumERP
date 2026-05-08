using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/zone-customer-performance")]
    public class ZoneBranchCustomerPerformanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ZoneBranchCustomerPerformanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] GetZoneBranchCustomerPerfQuery query)
        {
            var data = await _mediator.Send(query);
            return Ok(data);
        }
    }
}
