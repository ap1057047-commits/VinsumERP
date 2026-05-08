using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillingDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("dashboard-data")]
        public async Task<IActionResult> GetDashboardData()
        {
            var summary = await _mediator.Send(new GetBillingDashboardSummaryQuery());
            return Ok(summary);
        }

        [HttpGet("ccp-unbilled-shipments")]
        public async Task<IActionResult> GetCcpUnbilledShipments([FromQuery] string empCode)
        {
            var result = await _mediator.Send(new GetCcpUnbilledShipmentsQuery(empCode));
            return Ok(new
            {
                resultSetA = result.ResultSetA,
                resultSetB = result.ResultSetB,
                resultSetC = result.ResultSetC
            });
        }
    }
}