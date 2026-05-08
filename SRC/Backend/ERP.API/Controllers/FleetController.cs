using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FleetController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FleetController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves active fleet entries and joins the latest GPS tracking data.
        /// Corresponds to the logic in frmOnfleetlocation.aspx.cs.
        /// </summary>
        [HttpGet("active-trips")]
        [ProducesResponseType(typeof(IEnumerable<ActiveFleetTripDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveFleetTrips()
        {
            try
            {
                var query = new GetActiveFleetTripsQuery();

                var result = await _mediator.Send(query);

                if (result == null || !result.Any())
                {
                    return NotFound("No active fleet trips found.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
