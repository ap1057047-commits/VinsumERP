using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.Handlers;
using System.Data;
using System.Text;
using ClosedXML.Excel;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class rptFleetReportController : ControllerBase
    {
        private readonly GetActiveBranchesQueryHandler _getActiveBranchesHandler;
        private readonly GetFleetReportQueryHandler _getFleetReportHandler;
        private readonly GetFleetReportForExportQueryHandler _getFleetForExportHandler;
        private readonly UpdateFleetReceivedStatusCommandHandler _updateFleetStatusHandler;

        public rptFleetReportController(
            GetActiveBranchesQueryHandler getActiveBranchesHandler,
            GetFleetReportQueryHandler getFleetReportHandler,
            GetFleetReportForExportQueryHandler getFleetForExportHandler,
            UpdateFleetReceivedStatusCommandHandler updateFleetStatusHandler)
        {
            _getActiveBranchesHandler = getActiveBranchesHandler;
            _getFleetReportHandler = getFleetReportHandler;
            _getFleetForExportHandler = getFleetForExportHandler;
            _updateFleetStatusHandler = updateFleetStatusHandler;
        }

        /// <summary>
        /// Initialize - Update fleet received status (Maps to: Page_Load initialization)
        /// </summary>
        [HttpPost("initialize")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Initialize()
        {
            var command = new UpdateFleetReceivedStatusCommand();
            var result = await _updateFleetStatusHandler.Handle(command);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get active branches for dropdowns (Maps to: GetBranch())
        /// </summary>
        [HttpGet("branches")]
        [ProducesResponseType(typeof(ApiResponseDto<List<BranchDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveBranches()
        {
            var query = new GetActiveBranchesQuery();
            var result = await _getActiveBranchesHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get fleet report data (Maps to: btnShow_Click)
        /// </summary>
        [HttpGet("report")]
        [ProducesResponseType(typeof(ApiResponseDto<List<FleetReportDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetFleetReport(
            [FromQuery] DateTime fromDate, 
            [FromQuery] DateTime toDate,
            [FromQuery] string origin = "",
            [FromQuery] string destination = "")
        {
            var query = new GetFleetReportQuery
            {
                FromDate = fromDate,
                ToDate = toDate,
                Origin = origin,
                Destination = destination
            };

            var result = await _getFleetReportHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Export fleet report to Excel (Maps to: btnExcel_Click)
        /// </summary>
        [HttpGet("export-excel")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExportToExcel(
            [FromQuery] DateTime fromDate, 
            [FromQuery] DateTime toDate,
            [FromQuery] string origin = "",
            [FromQuery] string destination = "")
        {
            try
            {
                var query = new GetFleetReportForExportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    Origin = origin,
                    Destination = destination
                };

                var result = await _getFleetForExportHandler.Handle(query);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                if (result.Data == null || result.Data.Rows.Count == 0)
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: No Data Found To Export! Please Search Data First!"
                    });
                }

                // Create Excel file using ClosedXML
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("FleetReport");

                    // Load DataTable into worksheet
                    worksheet.Cell(1, 1).InsertTable(result.Data);

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Format header row
                    var headerRow = worksheet.Row(1);
                    headerRow.Style.Font.Bold = true;
                    headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                    // Save to memory stream
                    using (var memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        var fileBytes = memoryStream.ToArray();

                        var fileName = $"FleetReport_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx";

                        return File(fileBytes, 
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                            fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error exporting to Excel: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Export fleet report to CSV (alternative without additional package)
        /// </summary>
        [HttpGet("export-csv")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExportToCsv(
            [FromQuery] DateTime fromDate, 
            [FromQuery] DateTime toDate,
            [FromQuery] string origin = "",
            [FromQuery] string destination = "")
        {
            try
            {
                var query = new GetFleetReportForExportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    Origin = origin,
                    Destination = destination
                };

                var result = await _getFleetForExportHandler.Handle(query);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                if (result.Data == null || result.Data.Rows.Count == 0)
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: No Data Found To Export! Please Search Data First!"
                    });
                }

                // Convert DataTable to CSV
                var csv = new StringBuilder();

                // Add headers
                var headers = result.Data.Columns.Cast<DataColumn>()
                    .Select(column => column.ColumnName);
                csv.AppendLine(string.Join(",", headers));

                // Add rows
                foreach (DataRow row in result.Data.Rows)
                {
                    var fields = row.ItemArray.Select(field => 
                        $"\"{field?.ToString()?.Replace("\"", "\"\"")}\"");
                    csv.AppendLine(string.Join(",", fields));
                }

                var csvBytes = Encoding.UTF8.GetBytes(csv.ToString());
                var fileName = $"FleetReport_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.csv";

                return File(csvBytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error exporting to CSV: {ex.Message}"
                });
            }
        }
    }
}