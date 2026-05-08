using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/zonewise-customer")]
    public class ZoneWiseCustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ZoneWiseCustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("performance")]
        public async Task<IActionResult> GetReport([FromQuery] string fromDate, [FromQuery] string toDate)
        {
            var data = await _mediator.Send(
                new GetZoneWiseCustomerPerformanceQuery(fromDate, toDate)
            );

            return Ok(data);
        }
    }

}
