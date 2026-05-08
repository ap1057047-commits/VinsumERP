using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/reports/cmd-sir")]
    public class CmdSirReportsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CmdSirReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Show([FromQuery] string type)
        {
            var dt = await _mediator.Send(new GetCmdSirReportQuery(type));

            if (dt.Rows.Count == 0)
                return Ok(new { columns = Array.Empty<string>(), rows = Array.Empty<object>() });

            var columns = dt.Columns.Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .ToList();

            var rows = dt.AsEnumerable()
                .Select(r => columns.ToDictionary(c => c, c => r[c]?.ToString()))
                .ToList();

            return Ok(new { columns, rows });
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] string type)
        {
            var dt = await _mediator.Send(new GetCmdSirReportQuery(type));

            using var wb = new ClosedXML.Excel.XLWorkbook();
            var ws = wb.Worksheets.Add("Report");
            ws.Cell(1, 1).InsertTable(dt);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);

            return File(
                ms.ToArray(),
                "application/vnd.ms-excel",
                $"{type}_Report.xlsx"
            );
        }
    }
}
