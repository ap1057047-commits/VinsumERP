using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ERP.Application.Commands;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]
    public class AWBDocketReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AWBDocketReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Returns a list of branches available for the AWB Docket report.
        /// </summary>
        /// <param name="userType">User type (e.g., CRPRT). Defaults to CRPRT.</param>
        /// <param name="userBranch">Optional user branch code to scope results.</param>
        /// <returns>List of branch DTOs.</returns>
        [HttpGet("branches")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBranches([FromQuery] string userType = "CRPRT", [FromQuery] string userBranch = "")
        {
            try
            {
                var query = new GetBranchesForBookingQuery
                {
                    UserType = Enum.TryParse<ERP.Application.DTOs.BookingUserType>(userType, out var ut) ? ut : ERP.Application.DTOs.BookingUserType.CRPRT,
                    UserBranch = userBranch
                };

                var branches = await _mediator.Send(query);
                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Generate the AWB wise docket report between the specified dates.
        /// When <c>ExportToExcel</c> is true the endpoint returns an Excel file; otherwise a JSON payload is returned.
        /// </summary>
        /// <param name="request">Report request containing FromDate, ToDate and optional Branch and ExportToExcel flag.</param>
        /// <returns>Report rows or an Excel file.</returns>
        [HttpPost("generate")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<AwbDocketReportItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileContentResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Generate([FromBody] GenerateAwbRequest request)
        {
            try
            {
                if (request.FromDate == default || request.ToDate == default)
                    return BadRequest(new { error = "Validation: Enter From Date and To Date!" });

                var cmd = new GenerateAwbDocketReportCommand
                {
                    FromDate = request.FromDate.Date,
                    ToDate = request.ToDate.Date,
                    Branch = request.Branch ?? string.Empty,
                    ExportToExcel = request.ExportToExcel
                };

                var result = await _mediator.Send(cmd);


                if (!string.IsNullOrEmpty(result.Error))
                    return BadRequest(new { error = result.Error });

                if (result.NoData)
                    return Ok(new { noData = true, error = result.Error });

                if (request.ExportToExcel && result.ExcelData != null)
                    return File(result.ExcelData, "application/vnd.ms-excel", "AWBwiseDocketReport.xls");

                return Ok(new { data = result.Data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public class GenerateAwbRequest
        {
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string? Branch { get; set; }
            public bool ExportToExcel { get; set; }
        }
    }
}
