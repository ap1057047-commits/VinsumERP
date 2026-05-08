using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingReportZoneController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingReportZoneController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("zones")]
        public async Task<IActionResult> GetZones(CancellationToken cancellationToken)
        {
            var zones = await _mediator.Send(new GetBookingZonesQuery(), cancellationToken);
            return Ok(zones.Select(z => new { zone = z.Zone }));
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetBookingReport(
            [FromQuery] string? zone,
            [FromQuery] string? reportType,
            CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(
                new GetBookingReportZoneQuery(zone, reportType),
                cancellationToken);

            object data = response.ReportType.Equals("SUMMARY", StringComparison.OrdinalIgnoreCase)
                ? response.SummaryRows
                : response.DetailRows;

            return Ok(new
            {
                zone = response.Zone,
                reportType = response.ReportType,
                data
            });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportBookingReport(
            [FromQuery] string? zone,
            [FromQuery] string? reportType,
            CancellationToken cancellationToken)
        {
            var export = await _mediator.Send(
                new ExportBookingReportZoneQuery(zone, reportType),
                cancellationToken);

            return File(export.Content, export.ContentType, export.FileName);
        }
    }
}