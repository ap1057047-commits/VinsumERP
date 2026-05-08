using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-mis")]
    public class CustomerMISReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerMISReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("search-customers")]
        public async Task<IActionResult> SearchCustomers(
            [FromQuery] string prefix,
            [FromQuery] string contextKey)
        {
            var data = await _mediator.Send(
                new SearchCustomersQuery(prefix, contextKey)
            );

            return Ok(data);
        }


        [HttpPost("report")]
        public async Task<IActionResult> GetReport([FromBody] GetCustomerMISDataQuery query)
        {
            var data = await _mediator.Send(query);

            return Ok(data);
        }
    }
}
