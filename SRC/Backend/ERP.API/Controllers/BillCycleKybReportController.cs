using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/bill-cycle-kyb")]
    public class BillCycleKybReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillCycleKybReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] GenerateBillCycleKybRequest request)
        {
            if (request.FromDate == default || request.ToDate == default)
                return BadRequest(new { error = "FromDate and ToDate are required" });

            var cmd = new GenerateBillCycleKybReportCommand
            {
                FromDate = request.FromDate.Date,
                ToDate = request.ToDate.Date,
                Zone = request.Zone,
                UserBranch = request.UserBranch,
                ExportToExcel = request.ExportToExcel
            };

            var result = await _mediator.Send(cmd);

            if (!string.IsNullOrEmpty(result.Error))
                return BadRequest(new { error = result.Error });

            if (result.NoData)
                return Ok(new { noData = true });

            if (request.ExportToExcel && result.ExcelData != null)
            {
                return File(
                    result.ExcelData,
                    "application/vnd.ms-excel",
                    "BillCycleKYB.xls"
                );
            }

            return Ok(new { data = result.Data });
        }
        [HttpGet("zones")]
        public async Task<IActionResult> GetZones([FromQuery] string branch)
        {
            try
            {
                // Logic based on legacy reference:
                // If branch is "GGCO", we fetch all zones (CRPRT behavior).
                // Otherwise, we fetch zones specific to that branch.
                string type = (branch == "GGCO") ? "CRPRT" : "SUB";
                
                var query = new ERP.Application.Queries.GetDistinctZonesQuery(type, branch);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    public class GenerateBillCycleKybRequest
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string UserBranch { get; set; } = string.Empty;
        public bool ExportToExcel { get; set; }
    }
}
