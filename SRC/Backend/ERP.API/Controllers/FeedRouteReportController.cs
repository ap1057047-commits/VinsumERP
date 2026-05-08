using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedRouteReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FeedRouteReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("data")]
        public async Task<IActionResult> GetData([FromQuery] string vehicleNo, [FromQuery] string fromDate, [FromQuery] string toDate)
        {
            try
            {
                var result = await _mediator.Send(new GetFeedRouteReportDataQuery
                {
                    VehicleNo = vehicleNo,
                    FromDate = fromDate,
                    ToDate = toDate
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("check")]
        public async Task<IActionResult> CheckTcs([FromQuery] string tcsNo)
        {
            try
            {
                var result = await _mediator.Send(new CheckFeedRouteTcsQuery { TcsNo = tcsNo });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { exists = false, message = ex.Message });
            }
        }
    }
}
