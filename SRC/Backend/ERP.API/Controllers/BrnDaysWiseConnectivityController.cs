using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrnDaysWiseConnectivityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BrnDaysWiseConnectivityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetData")]
        public async Task<IActionResult> GetData()
        {
            try
            {
                var result = await _mediator.Send(new GetBrnDaysWiseConnectivityDataQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
