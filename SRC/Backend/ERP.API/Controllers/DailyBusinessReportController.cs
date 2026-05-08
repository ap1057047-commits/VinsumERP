using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DailyBusinessReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DailyBusinessReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Report")]
        public async Task<IActionResult> GetReport(string fromDate, string toDate, string finYear, string category, string branch, string zone)
        {
            try
            {
                var query = new GetDailyBusinessReportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    FinYear = finYear,
                    Category = category,
                    Branch = branch,
                    Zone = zone
                };

                var result = await _mediator.Send(query);
                return Ok(new { html = result.Html });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Export")]
        public async Task<IActionResult> Export(string fromDate, string toDate, string finYear, string category, string branch, string zone)
        {
            try
            {
                var query = new GetDailyBusinessReportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    FinYear = finYear,
                    Category = category,
                    Branch = branch,
                    Zone = zone
                };

                var result = await _mediator.Send(query);
                var bytes = Encoding.UTF8.GetBytes(result.Html);
                var fileName = $"Monthly Business Report_{DateTime.Now:yyyyMMddHHmmss}.xls";
                return File(bytes, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetReportBranchesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("FinYears")]
        public async Task<IActionResult> GetFinYears()
        {
            try
            {
                var result = await _mediator.Send(new GetReportFinYearsQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Zones")]
        public async Task<IActionResult> GetZones()
        {
            try
            {
                var result = await _mediator.Send(new GetReportZonesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
