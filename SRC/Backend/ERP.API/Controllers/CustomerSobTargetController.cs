using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-sob-target")]
    public class CustomerSobTargetController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerSobTargetController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("zones")]
        public async Task<IActionResult> GetZones([FromQuery] string branch)
        {
            var data = await _mediator.Send(new GetZonesQueries(branch));
            return Ok(data);
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetReport([FromQuery] string zone)
        {
            var data = await _mediator.Send(new GetSobTargetQuery(zone));
            return Ok(data);
        }
    }
}
