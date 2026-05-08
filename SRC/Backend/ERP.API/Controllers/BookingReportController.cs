using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get zones list for booking report
        /// </summary>
        [HttpGet("zones")]
        public async Task<IActionResult> GetZones()
        {
            try
            {
                var zones = await _mediator.Send(new GetZonesForBookingQuery());
                return Ok(zones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get branches list for booking report
        /// </summary>
        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches([FromQuery] string userType = "CRPRT", [FromQuery] string userBranch = "")
        {
            try
            {
                var query = new GetBranchesForBookingQuery
                {
                    UserType = Enum.TryParse<BookingUserType>(userType, out var ut) ? ut : BookingUserType.CRPRT,
                    UserBranch = userBranch
                };

                var branches = await _mediator.Send(query);
                return Ok(branches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get customers list (search) for booking report
        /// </summary>
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers([FromQuery] string q = "")
        {
            try
            {
                if (string.IsNullOrEmpty(q))
                    return BadRequest(new { error = "Query parameter required" });

                var customers = await _mediator.Send(new GetCustomersForBookingQuery { SearchQuery = q });
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get subtypes based on filter type for booking report
        /// </summary>
        [HttpGet("subtypes")]
        public async Task<IActionResult> GetSubTypes([FromQuery] string filterType = "ALL")
        {
            try
            {
                var filter = Enum.TryParse<BookingFilterType>(filterType, out var ft) ? ft : BookingFilterType.ALL;
                var subTypes = await _mediator.Send(new GetSubTypesForBookingQuery { FilterType = filter });
                return Ok(subTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Generate booking report
        /// </summary>
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport([FromBody] BookingReportRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var command = new GenerateBookingReportCommand
                {
                    Zones = request.Zones,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    FilterType = request.FilterType,
                    Customer = request.Customer ?? string.Empty,
                    Branches = request.Branches,
                    SubType = request.SubType,
                    UserType = request.UserType,
                    UserBranch = request.UserBranch ?? string.Empty,
                    ExportToExcel = request.ExportToExcel
                };

                var result = await _mediator.Send(command);

                if (!string.IsNullOrEmpty(result.Error))
                    return BadRequest(new { error = result.Error });

                if (result.NoData)
                    return Ok(new { noData = true, error = result.Error });

                if (request.ExportToExcel && result.ExcelData != null)
                {
                    return File(result.ExcelData, "application/vnd.ms-excel", "BookingReport.xls");
                }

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
                new BookingReportItem
                {
                    DktNo = "DWB2024010001",
                    DktDate = "01-Jan-2024",
                    Origin = "DEL",
                    OriginZone = "NORTH",
                    Destination = "MUM",
                    DestZone = "WEST",
                    Basis = "PAID",
                    Mode = "SURFACE",
                    Pkgs = 5,
                    ActWt = 25.5m,
                    ChWt = 30.0m,
                    Service = "DOOR_TO_DOOR",
                    ServiceType = "STANDARD",
                    CNorCode = "12345",
                    CNorName = "ABC Industries Ltd",
                    CNeeCode = "67890",
                    CNeeName = "XYZ Trading Co",
                    BillCustCode = "12345",
                    BillCustName = "ABC Industries Ltd",
                    CorpCode = "CORP001",
                    CorpConsigneeName = "XYZ Corporate",
                    DeliveryBranch = "MUM",
                    DeliveryZone = "WEST",
                    ArrivalTime = "02-Jan-2024 10:30",
                    DelTime = "02-Jan-2024 14:45",
                    DeliveryVehicle = "MH-01-AB-1234",
                    BillNo = "INV-2024-001",
                    PodStmtNo = "POD-2024-001",
                    PodDispatchDate = "03-Jan-2024",
                    DispDtDlyDtDays = 1,
                    PodRecBrn = "DEL",
                    PodRecDt = "04-Jan-2024",
                    PodRcvDtDispDtDays = 1,
                    CftWt = 12.5m,
                    DrsNo = "DRS-2024-001",
                    DrsDate = "02-Jan-2024 08:00",
                    VehicleNo = "MH-01-AB-1234",
                    TcsNo = "TCS-2024-001",
                    TcsDate = "02-Jan-2024",
                    TcsAmt = 500.00m
                }
            };

            return Ok(new { data = dummyData });
        }
    }
}