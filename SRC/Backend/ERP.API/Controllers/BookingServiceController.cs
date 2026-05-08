using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingServiceController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BookingServiceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("GetBookingServiceReport")]
        public async Task<IActionResult> GetBookingServiceReport([FromBody] BookingServiceReportRequest req)
        {
            try
            {
                if (req == null) return BadRequest(new { error = "Invalid request" });
                if (string.IsNullOrEmpty(req.FromDate) || string.IsNullOrEmpty(req.ToDate))
                    return BadRequest(new { error = "FromDate and ToDate required" });
                if (string.IsNullOrEmpty(req.ReportType))
                    return BadRequest(new { error = "ReportType required" });

                var query = new GetBookingServiceReportQuery
                {
                    FromDate = req.FromDate,
                    ToDate = req.ToDate,
                    ReportType = req.ReportType,
                    Origins = req.Origins,
                    Destinations = req.Destinations
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
