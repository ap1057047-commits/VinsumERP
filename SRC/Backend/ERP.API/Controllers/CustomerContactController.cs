using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-contact")]
    public class CustomerContactController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerContactController(IMediator mediator) => _mediator = mediator;

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] string branch)
        {
            var res = await _mediator.Send(new GetCustomerDropdownQuery { BranchCode = branch });
            return Ok(res);
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetContacts([FromQuery] string customerCode)
        {
            var res = await _mediator.Send(new GetCustomerContactsQuery { CustomerCode = customerCode });
            return Ok(res);
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveContacts([FromBody] SaveCustomerContactsCommand cmd)
        {
            var res = await _mediator.Send(cmd);
            return Ok(res);
        }

        [HttpGet("search-city")]
        public async Task<IActionResult> SearchCity([FromQuery] string prefix)
        {
            var res = await _mediator.Send(new SearchCityQuery { Prefix = prefix });
            return Ok(res);
        }
    }
}
