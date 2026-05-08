using ClosedXML.Excel;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/hrms")]
    public class HRMSReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HRMSReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("appraisal-report/export")]
        public async Task<IActionResult> ExportAppraisalReport()
        {
            var result = await _mediator.Send(new ExportAppraisalReportQuery());

            if (!result.Success)
                return BadRequest(result);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Report_Hr_Details");
            ws.Cell(1, 1).InsertTable(result.Data);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;

            return File(
                ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Report_Hr_Details.xlsx"
            );
        }

        [HttpGet("appraisal-report-new/export")]
        public async Task<IActionResult> ExportAppraisalReportNew([FromQuery] string reportType, [FromQuery] DateTime joinDate)
        {
            var result = await _mediator.Send(
                new ExportAppraisalReportNewQuery
                {
                    ReportType = reportType,
                    JoinDate = joinDate
                });

            if (!result.Success)
                return BadRequest(result);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Report");
            ws.Cell(1, 1).InsertTable(result.Data);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;

            var fileName = reportType == "P"
                ? "Pending_Appraisal_Report.xlsx"
                : "Final_Appraisal_Report.xlsx";

            return File(
                ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
    }
}
