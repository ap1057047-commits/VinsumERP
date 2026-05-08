using ClosedXML.Excel;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserConveyanceReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserConveyanceReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("get-report-export")]
      
        public async Task<IActionResult> ExportUserConveyanceReport([FromBody] UserConveyanceReportExportRequst request)
        {
            try
            {
                if (request.FromDate == null)
                { 
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("From date is required"));
                }
                if (request.ToDate == null)
                {
                    return BadRequest(ApiResponseNew<object>
                        .ErrorResponse("To date is required"));
                }
               

                var result = await _mediator.Send(new GetUserConveyanceReportEportQuery(request));

                if (!result.Success)
                {
                    return BadRequest(ApiResponseNew<object>
                        .ErrorResponse(result.ErrorMessage));
                }

               

                if (!request.isExportToExcel)
                {
                    List<Dictionary<string, object?>> dicData = DataTableToDictionary(result.Data);

                    return Ok(ApiResponseNew<object>.SuccessResponse(dicData));
                }
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Report");

                worksheet.Cell(1, 1).InsertTable(result.Data);

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                stream.Position = 0;

                return File(
                    stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "User_Conveyance_Report.xlsx"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    ApiResponseNew<string>.ErrorResponse(
                        "An unexpected error occurred.",
                        ex.Message,
                        500));
            }
        }

        public static List<Dictionary<string, object?>> DataTableToDictionary(
    DataTable? table)
        {
            var result = new List<Dictionary<string, object?>>();

            // ✔ Null DataTable
            if (table == null)
                return result;

            // ✔ No columns
            if (table.Columns == null || table.Columns.Count == 0)
                return result;

            // ✔ No rows
            if (table.Rows == null || table.Rows.Count == 0)
                return result;

            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object?>();

                foreach (DataColumn col in table.Columns)
                {
                    if (row == null || col == null)
                    {
                        dict[col?.ColumnName ?? string.Empty] = null;
                        continue;
                    }

                    var value = row[col];

                    dict[col.ColumnName] =
                        value == null || value == DBNull.Value
                            ? null
                            : value;
                }

                result.Add(dict);
            }

            return result;
        }


    }
}
