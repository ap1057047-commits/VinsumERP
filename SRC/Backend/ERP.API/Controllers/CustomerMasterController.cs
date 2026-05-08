using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-master")]
    public class CustomerMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("init")]
        public async Task<IActionResult> Init()
        {
            var branch = User.FindFirst("Branch")?.Value;
            return Ok(await _mediator.Send(new GetCustomerMasterInitQuery(branch)));
        }

        [HttpGet("states")]
        public async Task<IActionResult> GetStates([FromQuery] string countryCode)
        {
            return Ok(await _mediator.Send(new GetStatesQuery(countryCode)));
        }

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities([FromQuery] string countryCode, [FromQuery] string stateCode)
        {
            return Ok(await _mediator.Send(new GetCitiesByStateAndCountryQuery(countryCode, stateCode)));
        }

        [HttpGet("pincodes")]
        public async Task<IActionResult> GetPincodes([FromQuery] string cityCode)
        {
            return Ok(await _mediator.Send(new GetPincodesQuery(cityCode)));
        }

        [HttpGet("customer")]
        public async Task<IActionResult> GetCustomer([FromQuery] string customerCode, [FromQuery] string branchCode)
        {
            return Ok(await _mediator.Send(new GetCustomerDetailsQuery(customerCode, branchCode)));
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveCustomer([FromBody] SaveCustomerCommand command)
        {
            try
            {
                return Ok(await _mediator.Send(command));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
