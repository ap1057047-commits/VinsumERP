using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryChallanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeliveryChallanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Searches for a docket to include in a Delivery Challan after performing all required business validations.
        /// </summary>
        /// <param name="request">The search criteria.</param>
        /// <param name="currentBranch">The user's branch code from session/claims.</param>
        [HttpPost("search-docket")]
        public async Task<IActionResult> SearchDocket([FromBody] DocketSearchRequest request, [FromQuery] string currentBranch)
        {
            var query = new SearchDocketQuery(
                request.DateSelected,
                request.VehicleNo,
                request.FleetNoSelected,
                request.DocketSearchText,
                currentBranch,
                request.VehicleTypeSelected
            );

            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
