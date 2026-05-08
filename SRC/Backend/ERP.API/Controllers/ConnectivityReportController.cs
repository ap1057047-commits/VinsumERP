using ClosedXML.Excel;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConnectivityReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConnectivityReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getzonelist")]
        public async Task<IActionResult> GetZoneList([FromQuery] string branchType, [FromQuery] string empId)
        {            
            try
            {                
                if (string.IsNullOrWhiteSpace(branchType))
                {                   
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("Branch Type is required."));
                }
                if (string.IsNullOrWhiteSpace(empId))
                {                    
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("EmpId is required."));
                }

                var query = new GetConnectivityReportZonesQuery(branchType, empId);

                var result = await _mediator.Send(query);

                if (!result.Success)
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse(result.ErrorMessage));
                }

                return Ok(ApiResponseNew<object>.SuccessResponse(result.Data));
            }
            catch (Exception ex)
            {                
                return StatusCode(500, ApiResponseNew<string>.ErrorResponse(
                 message: "An unexpected error occurred.",
                 errors: ex.Message,
                 statusCode: 500
                ));
            }
        }

        [HttpPost("getbranchlist")]
        public async Task<IActionResult> GetBranches([FromBody] ConnectivityReportZoneBranchRequst request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.BranchType))
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("Branch Type is required."));
                }
                if (string.IsNullOrWhiteSpace(request.EmpId))
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("EmpId is required."));
                }
                if (request.ZoneList == null || request.ZoneList.Count==0)
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse("Zone is required"));
                }
                    var query = new GetConnectivityReportBranchDetailsQuery(request);

                var result = await _mediator.Send(query);       
                
                if(!result.Success)                
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse(result.ErrorMessage));
                }

                return Ok(ApiResponseNew<object>.SuccessResponse(result.Data));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseNew<string>.ErrorResponse(
                 message: "An unexpected error occurred.",
                 errors: ex.Message,
                 statusCode: 500
                ));
            }
        }

        [HttpPost("report-export")]
        public async Task<IActionResult> ExportConnectivityReport([FromBody] ConnectivityReportExpoertRequst request)
        {
            try
            {
                 var result = await _mediator.Send(new GetConnectivityReportExportQuery(request));

                // var data = new GetConnectivityReportExportQuery(request);

                if (!result.Success)
                {
                    return BadRequest(ApiResponseNew<object>.ErrorResponse(result.ErrorMessage));
                }

               // return Ok(ApiResponseNew<object>.SuccessResponse(result.Data));

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Report");
                ws.Cell(1, 1).InsertTable(result.Data);

                using var ms = new MemoryStream();
                wb.SaveAs(ms);
                ms.Position = 0;

                var fileName = (request.StockType == "B" ? "Booking_Connectivity.xlsx" : (request.StockType == "H" ? "Hub_Connectivity.xlsx" : "Connectivity_Report.xlsx"));

                return File(
                    ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseNew<string>.ErrorResponse(
                 message: "An unexpected error occurred.",
                 errors: ex.Message,
                 statusCode: 500
                ));
            }
        }

        
    }
}
