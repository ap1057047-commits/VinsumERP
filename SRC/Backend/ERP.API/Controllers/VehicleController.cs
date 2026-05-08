using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VehicleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Searches for vehicle numbers based on a prefix and context key for autocomplete.
        /// </summary>
        /// <param name="prefixText">The text prefix to match the vehicle number.</param>
        /// <param name="contextKey">The context key determining the filtering logic (e.g., MKT, VTB, OWN).</param>
        /// <param name="count">Max number of results to return (optional).</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchVehicleNo([FromQuery] string contextKey, [FromQuery] string prefixText = "",
            [FromQuery] int count = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contextKey))
                {
                    return BadRequest("Prefix text and context key are required for vehicle search.");
                }

                // Create and send the query
                var query = new SearchVehicleNoQuery(prefixText, contextKey, count);
                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Processes vehicle number change: performs validation, retrieves last KM, inserts history, and fetches related Fleet/TCS numbers.
        /// </summary>
        /// <param name="vehicleNo">The vehicle number entered by the user.</param>
        /// <param name="currentBranch">The user's current branch code (from Session in the original code).</param>
        [HttpPost("process-change")]
        public async Task<IActionResult> ProcessVehicleChange([FromQuery] string vehicleNo, [FromQuery] string currentBranch)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(vehicleNo) || string.IsNullOrWhiteSpace(currentBranch))
                {
                    return BadRequest("Vehicle number and current branch context are required.");
                }

                var command = new ProcessVehicleChangeCommand(vehicleNo, currentBranch);
                var result = await _mediator.Send(command);

                if (!result.IsValid)
                {
                    return Ok(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        /// <summary>
        /// Save tyre attach/detach action
        /// </summary>
        [HttpPost("tyre-action")]
        public async Task<IActionResult> SaveTyreAction([FromBody] SaveTyreActionCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);

                if (!result.Success)
                {
                    return BadRequest(new { message = result.Message });
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
