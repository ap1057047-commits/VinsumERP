using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillCycleReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillCycleReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] GenerateBillCycleRequest request)
        {
            if (request.FromDate == default || request.ToDate == default)
                return BadRequest(new { error = "FromDate and ToDate are required" });

            var cmd = new GenerateBillCycleReportCommand
            {
                FromDate = request.FromDate.Date,
                ToDate = request.ToDate.Date,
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
                    "BillCycleReport.xls"
                );
            }

            return Ok(new { data = result.Data });
        }
    }

    public class GenerateBillCycleRequest
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool ExportToExcel { get; set; }
    }
}
