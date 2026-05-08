using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/cscode")]
    public class CsCodeRequestController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CsCodeRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities(string state)
        {
            return Ok(await _mediator.Send(new GetCitiesQuery(state)));
        }

        [HttpGet("customers/search")]
        public async Task<List<string>> SearchCustomers([FromQuery] string prefix)
            => await _mediator.Send(
                new SearchCustomersByNameQuery { PrefixText = prefix });

        [HttpGet("customers/detail/{customerCode}")]
        public async Task<string> GetCustomerDetail(string customerCode)
            => await _mediator.Send(
                new GetCustomerDetailQuery
                {
                    CustomerCode = customerCode
                });

        [HttpPost("save")]
        public async Task<bool> SaveCustomer([FromBody] SaveCsCodeRequestCommand cmd)
            => await _mediator.Send(cmd);

        [HttpGet("init")]
        public async Task<IActionResult> Init()
        {
            var branch = User.FindFirst("Branch")?.Value;
            return Ok(await _mediator.Send(
                new GetCsCodeRequestInitQuery(branch)));
        }
    }
}
