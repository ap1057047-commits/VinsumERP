using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PendingDrsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PendingDrsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Export pending DRS report
        /// </summary>
        [HttpPost("pendingdrslistexport")]
        public async Task<IActionResult> ExportPendingDrs([FromBody] PendingDrsRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (request.FromDate == default)
                    return BadRequest(new { error = "Validation: Please Enter From Date !" });

                var command = new GeneratePendingDrsCommand
                {
                    FromDate = Convert.ToDateTime( request.FromDate)
                };

                var result = await _mediator.Send(command);

                if (!string.IsNullOrEmpty(result.Error))
                    return BadRequest(new { error = result.Error });

                if (result.NoData)
                    return Ok(new { noData = true, error = result.Error });

                if (result.ExcelData != null)
                {
                    return File(result.ExcelData, "application/vnd.ms-excel", "DRSPendingReport.xls");
                }

                return Ok(new { data = result.Data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get pending DRS data (JSON format)
        /// </summary>
        [HttpPost("pendingdrslist")]
        public async Task<IActionResult> GetPendingDrsData([FromBody] PendingDrsRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (request.FromDate == default)
                    return BadRequest(new { error = "Validation: Please Enter From Date !" });

                var command = new GeneratePendingDrsCommand
                {
                    FromDate = Convert.ToDateTime( request.FromDate)
                };

                var result = await _mediator.Send(command);

                if (!string.IsNullOrEmpty(result.Error))
                    return BadRequest(new { error = result.Error });

                if (result.NoData)
                    return Ok(new { noData = true, error = result.Error });

                return Ok(new { data = result.Data });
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
                new PendingDrsItem
                {
                    Zone = "NORTH",
                    DrsBrn = "DEL",
                    DrsNo = "12345",
                    VehNo = "DL-01-AB-1234",
                    BkgStn = "DEL",
                    DktNo = "DWB2024010001",
                    DktDt = "01-Jan-2024",
                    DlyDt = null,
                    DrsDt = "02-Jan-2024",
                    Mode = "SURFACE",
                    Basis = "PAID",
                    Consigner = "ABC Industries Ltd",
                    Consignee = "XYZ Trading Co"
                },
                new PendingDrsItem
                {
                    Zone = "WEST",
                    DrsBrn = "MUM",
                    DrsNo = "12346",
                    VehNo = "MH-01-CD-5678",
                    BkgStn = "MUM",
                    DktNo = "DWB2024010002",
                    DktDt = "01-Jan-2024",
                    DlyDt = "03-Jan-2024",
                    DrsDt = "02-Jan-2024",
                    Mode = "AIR",
                    Basis = "COD",
                    Consigner = "Tech Solutions Pvt Ltd",
                    Consignee = "Digital Services Inc"
                }
            };

            return Ok(new { data = dummyData });
        }
    }
}