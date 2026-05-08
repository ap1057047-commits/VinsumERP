using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/finance")]
    public class FinanceDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FinanceDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("bill-dashboard")]
        public async Task<IActionResult> GetBillDashboard()
        {
            var result = await _mediator.Send(new GetBillDashboardQuery());

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
