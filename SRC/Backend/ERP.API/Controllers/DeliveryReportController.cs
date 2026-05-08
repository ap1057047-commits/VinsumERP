using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeliveryReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get zones list
        /// </summary>
        [HttpGet("zones")]
        public async Task<IActionResult> GetZones()
        {
            try
            {
                // var zones = await _mediator.Send(new GetZonesQuery());
                // return Ok(zones);
                await Task.CompletedTask;
                return Ok(new[] { "NORTH", "SOUTH", "EAST", "WEST", "CENTRAL" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get branches list
        /// </summary>
        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches([FromQuery] string userType = "CRPRT", [FromQuery] string userBranch = "")
        {
            try
            {
                // var query = new GetBranchesQuery
                // {
                //     UserType = Enum.TryParse<UserType>(userType, out var ut) ? ut : UserType.CRPRT,
                //     UserBranch = userBranch
                // };

                // var branches = await _mediator.Send(query);
                // return Ok(branches);

                await Task.CompletedTask;
                return Ok(new[] { new { BranchCode = "DEL", Branch = "DEL - Delhi" }, new { BranchCode = "MUM", Branch = "MUM - Mumbai" } });
            
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get customers list (search)
        /// </summary>
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers([FromQuery] string q = "")
        {
            try
            {
                // if (string.IsNullOrEmpty(q))
                //     return BadRequest(new { error = "Query parameter required" });

                // var customers = await _mediator.Send(new GetCustomersQuery { SearchQuery = q });
                // return Ok(customers);

                await Task.CompletedTask;
                return Ok(new[] { "ABC Industries Ltd - 12345", "XYZ Trading Co - 67890" });
            
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get subtypes based on filter type
        /// </summary>
        [HttpGet("subtypes")]
        public async Task<IActionResult> GetSubTypes([FromQuery] string filterType = "ALL")
        {
            try
            {
                // var filter = Enum.TryParse<FilterType>(filterType, out var ft) ? ft : FilterType.ALL;
                // var subTypes = await _mediator.Send(new GetSubTypesQuery { FilterType = filter });
                // return Ok(subTypes);
                 await Task.CompletedTask;
                 return Ok(new[] { "SURFACE", "AIR", "TRAIN", "EXPRESS" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Generate delivery report
        /// </summary>
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport([FromBody] DeliveryReportRequest request)
        {
            try
            {
                // if (!ModelState.IsValid)
                //     return BadRequest(ModelState);

                // var command = new GenerateDeliveryReportCommand
                // {
                //     Zones = request.Zones ?? new List<string>(),
                //     FromDate = request.FromDate,
                //     ToDate = request.ToDate,
                //     FilterType = request.FilterType,
                //     Customer = request.Customer ?? string.Empty,
                //     Branches = request.Branches ?? new List<string>(),
                //     SubType = request.SubType ?? "ALL",
                //     UserType = request.UserType,
                //     UserBranch = request.UserBranch ?? string.Empty,
                //     ExportToExcel = request.ExportToExcel
                // };

                // var result = await _mediator.Send(command);

                // if (!string.IsNullOrEmpty(result.Error))
                //     return BadRequest(new { error = result.Error });

                // if (result.NoData)
                //     return Ok(new { noData = true, error = result.Error });

                // if (request.ExportToExcel && result.ExcelData != null)
                // {
                //     return File(result.ExcelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "DeliveryReport.xlsx");
                // }

                // return Ok(new { data = result.Data });

                await Task.CompletedTask;
                return Ok(new { data = new[] { new { DktNo = "DWB2024010001", DktDate = "01-Jan-2024", Origin = "DEL", Destination = "MUM" } } });
            
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
    /// <summary>
    /// Request model for delivery report generation
    /// </summary>
    public class DeliveryReportRequest
    {
        public List<string>? Zones { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public FilterType FilterType { get; set; } = FilterType.ALL;
        public string? Customer { get; set; }
        public List<string>? Branches { get; set; }
        public string? SubType { get; set; } = "ALL";
        public UserType UserType { get; set; } = UserType.CRPRT;
        public string? UserBranch { get; set; }
        public bool ExportToExcel { get; set; } = true;
    }
}