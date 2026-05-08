using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customers/yearly")]
    public class CustomersYearlyPerformanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersYearlyPerformanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("zones")]
        public async Task<IActionResult> GetZones(
            string branchType, string branch)
        {
            var data = await _mediator.Send(
                new GetYearlyZonesQuery
                {
                    BranchType = branchType,
                    BranchCode = branch
                });

            return Ok(data);
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches(string zone)
        {
            return Ok(await _mediator.Send(
                new GetBranchByZoneQuery(zone)));
        }

        [HttpGet("financialyear-dates")]
        public async Task<IActionResult> GetYearDates([FromQuery] int? year)
        {
            return Ok(await _mediator.Send(
                new GetFinancialYearDatesQuery
                {
                    FinancialYear = year
                }
            ));
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search(
            GetYearlyBusinessPerformanceQuery query)
        {
            return Ok(await _mediator.Send(query));
        }
    }
}
