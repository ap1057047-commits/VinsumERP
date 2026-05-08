using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DaywiseConnectivityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DaywiseConnectivityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("data")]
        public async Task<IActionResult> GetData([FromBody] DaywiseConnectivityRequest req)
        {
            try
            {
                var result = await _mediator.Send(new GetDaywiseConnectivityDataQuery { Request = req });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
