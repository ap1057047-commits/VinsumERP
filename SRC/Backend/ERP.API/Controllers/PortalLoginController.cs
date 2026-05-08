using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/portal")]
    public class PortalLoginController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PortalLoginController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("customers/list")]
        public async Task<IActionResult> GetList([FromQuery] string type)
            => Ok(await _mediator.Send(new GetCustomerListQuery(type)));

        [HttpGet("customers/{corpCode}")]
        public async Task<IActionResult> GetDetail(
            string corpCode, [FromQuery] string type)
            => Ok(await _mediator.Send(new GetCustomerLoginDetailQuery(corpCode, type)));

        [HttpPost("customer-login/save")]
        public async Task<IActionResult> Save([FromBody] PortalLoginRequest req)
            => Ok(await _mediator.Send(new SavePortalLoginCommand(req)));
    }
}
