using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Handlers;
using System.Data;
using System.Text;
using ClosedXML.Excel;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EInvoiceRegisterController : ControllerBase
    {
        private readonly GetEInvoiceRegisterQueryHandler _getEInvoiceRegisterHandler;
        private readonly GetEInvoiceRegisterForExportQueryHandler _getEInvoiceForExportHandler;

        public EInvoiceRegisterController(
            GetEInvoiceRegisterQueryHandler getEInvoiceRegisterHandler,
            GetEInvoiceRegisterForExportQueryHandler getEInvoiceForExportHandler)
        {
            _getEInvoiceRegisterHandler = getEInvoiceRegisterHandler;
            _getEInvoiceForExportHandler = getEInvoiceForExportHandler;
        }

        /// <summary>
        /// Get E-Invoice Register data (Maps to: btnshow_Click)
        /// </summary>
        [HttpGet("register")]
        [ProducesResponseType(typeof(ApiResponseDto<List<EInvoiceRegisterDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetEInvoiceRegister([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            var query = new GetEInvoiceRegisterQuery
            {
                FromDate = fromDate,
                ToDate = toDate
            };

            var result = await _getEInvoiceRegisterHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Download E-Invoice PDF (Maps to: btndownload_Click)
        /// </summary>
        [HttpGet("download/{invoiceNumber}")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DownloadEInvoicePdf(string invoiceNumber, [FromQuery] string pdfUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(invoiceNumber))
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Invoice number is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(pdfUrl))
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "PDF URL is required."
                    });
                }

                using (var httpClient = new HttpClient())
                {
                    var pdfBytes = await httpClient.GetByteArrayAsync(pdfUrl);

                    return File(pdfBytes, "application/pdf", $"{invoiceNumber}.pdf");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error downloading PDF: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Export E-Invoice Register to Excel (Maps to: btnExcel_Click)
        /// </summary>
        [HttpGet("export-excel")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExportToExcel([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            try
            {
                var query = new GetEInvoiceRegisterForExportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var result = await _getEInvoiceForExportHandler.Handle(query);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                if (result.Data == null || result.Data.Rows.Count == 0)
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "No data found to export."
                    });
                }

                // Create Excel file using ClosedXML
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("EInvoiceRegister");

                    // Load DataTable into worksheet
                    worksheet.Cell(1, 1).InsertTable(result.Data);

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Save to memory stream
                    using (var memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        var fileBytes = memoryStream.ToArray();

                        var fileName = $"EInvoiceRegister_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx";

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
        /// Alternative: Export to CSV (simpler, no additional package needed)
        /// </summary>
        [HttpGet("export-csv")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExportToCsv([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            try
            {
                var query = new GetEInvoiceRegisterForExportQuery
                {
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var result = await _getEInvoiceForExportHandler.Handle(query);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                if (result.Data == null || result.Data.Rows.Count == 0)
                {
                    return BadRequest(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "No data found to export."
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
                var fileName = $"EInvoiceRegister_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.csv";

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