using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StockReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get branches for stock report filter
        /// </summary>
        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var branches = await _mediator.Send(new GetBranchesForStockQuery());
                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get modes for stock report filter
        /// </summary>
        [HttpGet("modes")]
        public async Task<IActionResult> GetModes()
        {
            try
            {
                var modes = await _mediator.Send(new GetModesForStockQuery());
                return Ok(modes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get stock report data with pagination
        /// </summary>
        [HttpPost("data")]
        public async Task<IActionResult> GetStockReportData([FromBody] StockReportRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var command = new GenerateStockReportCommand
                {
                    FromBranch = request.FromBranch,
                    ToBranches = request.ToBranches,
                    Mode = request.Mode,
                    Page = request.Page,
                    PageSize = request.PageSize,
                    Export = false
                };

                var result = await _mediator.Send(command);

                if (!string.IsNullOrEmpty(result.Error))
                    return StatusCode(500, new { error = result.Error });

                return Ok(new
                {
                    page = result.Page,
                    pageSize = result.PageSize,
                    total = result.Total,
                    rows = result.Rows
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Export stock report to Excel
        /// </summary>
        [HttpPost("export")]
        public async Task<IActionResult> ExportStockReport([FromBody] StockReportRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var command = new GenerateStockReportCommand
                {
                    FromBranch = request.FromBranch,
                    ToBranches = request.ToBranches,
                    Mode = request.Mode,
                    Export = true
                };

                var result = await _mediator.Send(command);

                if (!string.IsNullOrEmpty(result.Error))
                    return StatusCode(500, new { error = result.Error });

                if (result.ExcelData == null)
                    return BadRequest(new { error = "Failed to generate Excel file" });

                var filename = $"IntransitStockReport_{DateTime.Now:yyyy-MM-dd}.xlsx";
                return File(result.ExcelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Test endpoint with dummy data
        /// </summary>
        [HttpGet("test")]
        public async Task<IActionResult> GetTestData()
        {
            await Task.CompletedTask;
            
            var dummyData = new[]
            {
                new StockReportItem
                {
                    Dwbno = "DWB2024010001",
                    BookingDate = "01-Jan-2024",
                    Zone = "NORTH",
                    Origin = "DEL",
                    Destination = "MUM",
                    CNorCode = "12345",
                    CNorName = "ABC Industries Ltd",
                    CNeeCode = "67890",
                    CNeeName = "XYZ Trading Co",
                    BookingBasis = "PAID",
                    Mode = "SURFACE",
                    ActWt = 25.5m,
                    TotalPkgs = 5,
                    TotalQty = 100,
                    ChallanNo = "CH001",
                    ClnType = "Delivery",
                    ClnOrgZone = "NORTH",
                    ClnDestZone = "WEST",
                    ChallanDate = "02-Jan-2024 10:00",
                    ChllanOrigin = "DEL",
                    ChallanDestination = "MUM",
                    TCSNo = "TCS001",
                    VehlNo = "DL-01-AB-1234",
                    Status = "Intransit",
                    IntransitDays = 3,
                    BillStatus = "Billed"
                }
            };

            return Ok(new { 
                page = 1, 
                pageSize = 200, 
                total = 1, 
                rows = dummyData 
            });
        }
    }
}