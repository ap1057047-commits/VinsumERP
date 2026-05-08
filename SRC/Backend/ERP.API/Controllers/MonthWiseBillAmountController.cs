using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthWiseBillAmountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MonthWiseBillAmountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("BillingReport")]
        public async Task<IActionResult> GetBillingReport([FromQuery] string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(month))
                    return BadRequest(new { error = "Month is required" });

                var result = await _mediator.Send(new GetMonthWiseBillingReportQuery(month));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("BookingReport")]
        public async Task<IActionResult> GetBookingReport([FromQuery] string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(month))
                    return BadRequest(new { error = "Month is required" });

                var result = await _mediator.Send(new GetBookingReportQuery(month));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("BookingDetailReport")]
        public async Task<IActionResult> GetBookingDetailReport([FromQuery] string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(month))
                    return BadRequest(new { error = "Month is required" });

                var result = await _mediator.Send(new GetBookingDetailReportQuery(month));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("UnbilledDeliveredReport")]
        public async Task<IActionResult> GetUnbilledDeliveredReport()
        {
            try
            {
                var result = await _mediator.Send(new GetUnbilledDeliveredReportQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("TotalUnbilledReport")]
        public async Task<IActionResult> GetTotalUnbilledReport([FromQuery] string month)
        {
            try
            {
                var result = await _mediator.Send(new GetTotalUnbilledReportQuery(month));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Export")]
        public async Task<IActionResult> Export([FromQuery] string reportType, [FromQuery] string month)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(reportType))
                    return BadRequest(new { error = "Report type is required" });

                var result = await _mediator.Send(new ExportMonthWiseReportCommand(reportType, month));
                return File(result.FileContent, "text/csv", result.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
