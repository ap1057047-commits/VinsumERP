using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Menu")]
        public async Task<IActionResult> GetMenu()
        {
            try
            {
                var result = await _mediator.Send(new GetCcpDashboardMenuQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetCcpDashboardBranchesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MonthlyReport")]
        public async Task<IActionResult> MonthlyReport(string month, string year, string branch)
        {
            try
            {
                var result = await _mediator.Send(new GetCcpMonthlyReportQuery
                {
                    Month = month,
                    Year = year,
                    Branch = branch
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("DayReport")]
        public async Task<IActionResult> DayReport(string branch)
        {
            try
            {
                var result = await _mediator.Send(new GetCcpDayReportQuery { Branch = branch });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
