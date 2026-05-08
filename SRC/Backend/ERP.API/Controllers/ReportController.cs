using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Fetches the Pickup or Delivery Manifest Report data.
        /// </summary>
        /// <param name="fromDate">Start date for the report (ManifestDate).</param>
        /// <param name="toDate">End date for the report (ManifestDate).</param>
        /// <param name="reportType">The type of report: 'P' for Pickup ('PC' manifest) or 'D' for Delivery ('DC' manifest).</param>
        /// <param name="branchCodes">List of selected Branch Codes to filter by.</param>
        [HttpPost("manifest-summary")]
        [ProducesResponseType(typeof(IEnumerable<ManifestReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetManifestSummary([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate,
            [FromQuery] string reportType, [FromBody] List<string> branchCodes)
        {
            try
            {
                if (fromDate == default(DateTime))
                {
                    return BadRequest("Validation: Enter From Date!");
                }
                if (toDate == default(DateTime))
                {
                    return BadRequest("Validation: Enter To Date!");
                }
                if (branchCodes == null || !branchCodes.Any())
                {
                    return BadRequest("Validation: Please Check Data For Branch!");
                }
                if (reportType != "P" && reportType != "D")
                {
                    return BadRequest("Validation: Invalid Report Type!");
                }

                fromDate = fromDate.Date;
                toDate = toDate.Date;

                var query = new GetManifestReportQuery(fromDate, toDate, branchCodes, reportType);
                var result = await _mediator.Send(query);

                if (!result.Any())
                {
                    return NotFound("Error: No data found!");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Fetches customer report
        /// </summary>
        /// <param name="reportType">The type of report: "Transfer" OR "Issue" </param>
        /// <param name="fromDate">Start date for the report.</param>
        /// <param name="toDate">End date for the report.</param>
        [HttpGet("customer-portal")]
        public async Task<IActionResult> GetReport([FromQuery] string reportType, [FromQuery] string fromDate, [FromQuery] string toDate)
        {
            try
            {
                if (string.Equals(reportType, "Transfer", StringComparison.OrdinalIgnoreCase))
                {
                    var query = new GetTransferReportQuery { FromDate = fromDate, ToDate = toDate };
                    var result = await _mediator.Send(query);
                    return Ok(result);
                }
                else if (string.Equals(reportType, "Issue", StringComparison.OrdinalIgnoreCase))
                {
                    var query = new GetIssueReportQuery { FromDate = fromDate, ToDate = toDate };
                    var result = await _mediator.Send(query);
                    return Ok(result);
                }
                else
                {
                    return BadRequest("Invalid report type specified.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Fetches the Customer Packaging Review report based on date range and customer selection.
        /// This replaces the legacy btnSearch_Click event.
        /// </summary>
        /// <param name="query">The report parameters including date range and customer PAN.</param>
        /// <returns>A list of report data matching the specified criteria.</returns>
        [HttpGet("packaging-review")]
        public async Task<IActionResult> GetPackagingReview([FromQuery] GetCustomerPackagingReportQuery query)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(query.FromDate))
                {
                    return BadRequest("Validation: Please Select From Date Required!");
                }
                if (string.IsNullOrWhiteSpace(query.ToDate))
                {
                    return BadRequest("Validation: Please Select To date Required!");
                }
                if (query.IsCodeWise)
                {
                    if (query.CustomerCode==null || query.CustomerCode == 0)
                    {
                        return BadRequest("Validation: Please Select Customer!");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(query.PanNumber))
                    {
                        return BadRequest("Validation: Please Select Customer!");
                    }
                }

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("existing-vs-lost")]
        public async Task<IActionResult> GetReport(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] string reportType)
        {
            if (string.IsNullOrEmpty(reportType))
                return BadRequest("ReportType is required");

            var result = await _mediator.Send(
                new GetExistingVsLostCustomerReportQuery(fromDate, toDate, reportType)
            );

            return Ok(result);
        }

        [HttpGet("docket-drs-vehicle")]
        public async Task<IActionResult> GetData(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
        {
            var result = await _mediator.Send(
                new GetDocketDrsVehicleQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate
                });

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("purchase-register")]
        public async Task<IActionResult> GetPurchaseRegister([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            var result = await _mediator.Send(
                new GetPurchaseRegisterQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate
                });

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
