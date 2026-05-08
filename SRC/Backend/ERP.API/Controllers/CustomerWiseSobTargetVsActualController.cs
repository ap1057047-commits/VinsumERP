using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-wise-sob-target-vs-actual")]
    public class CustomerWiseSobTargetVsActualController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerWiseSobTargetVsActualController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetReport([FromQuery] string month)
        {
            if (string.IsNullOrWhiteSpace(month))
                return BadRequest("Month is required.");

            var data = await _mediator.Send(new GetSobTargetActualQuery(month));

            if (data.Count == 0)
                return NotFound("No data found!");

            return Ok(data);
        }
    }
}
