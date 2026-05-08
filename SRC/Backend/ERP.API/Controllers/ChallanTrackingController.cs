using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChallanTrackingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChallanTrackingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Report")]
        public async Task<IActionResult> Report(string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                    return BadRequest(new { error = "From Date and To Date are required" });

                var result = await _mediator.Send(new GetChallanTrackingReportQuery(fromDate, toDate));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Export")]
        public async Task<IActionResult> Export(string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                    return BadRequest(new { error = "From Date and To Date are required" });

                var result = await _mediator.Send(new ExportChallanTrackingCommand(fromDate, toDate));
                return File(result.FileContent, "text/csv", result.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
