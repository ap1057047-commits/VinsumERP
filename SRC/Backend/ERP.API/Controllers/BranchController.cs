using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves a list of active branches filtered by a list of selected zones,
        /// or just the user's branch if the user is not 'CRPRT'.
        /// </summary>
        /// <param name="selectedZones">The list of zones to filter branches by.</param>
        [HttpPost("branches-by-zone")]
        public async Task<IActionResult> GetBranchesByZone([FromBody] List<string> selectedZones)
        {
            try
            {
                var query = new GetBranchesByZoneQuery(selectedZones: selectedZones);

                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a distinct, ordered list of zones based on user's branch type and code.
        /// </summary>
        /// <param name="branchType">The user's branch type (e.g., "CRPRT").</param>
        /// <param name="branchCode">The user's branch code (e.g., "DELH").</param>
        [HttpGet("zones")]
        public async Task<IActionResult> GetDistinctZones([FromQuery] string branchType, [FromQuery] string? branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchType))
                {
                    return BadRequest("BranchType is required.");
                }

                var query = new GetDistinctZonesQuery(branchType, branchCode);
                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetBranchDetails()
        {
            var data = await _mediator.Send(new GetBranchDetailsQuery());

            if (data == null || data.Count == 0)
                return Ok(new { message = "--No Data Found--", data = new List<object>() });

            return Ok(data);
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetBranches()
        {
            return Ok(await _mediator.Send(new GetBranchDropdownQuery()));
        }
    }
}
