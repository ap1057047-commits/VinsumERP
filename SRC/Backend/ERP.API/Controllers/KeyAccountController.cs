using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/kam")]
    public class KeyAccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public KeyAccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers(
            string userType, string userCode)
            => Ok(await _mediator.Send(
                new GetKamCustomersQuery(userType, userCode)));

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
            => Ok(await _mediator.Send(new GetKamEmployeesQuery()));

        [HttpGet("customer-details")]
        public async Task<IActionResult> GetCustomerDetails(string customerCode)
            => Ok(await _mediator.Send(
                new GetKamCustomerDetailsQuery(customerCode)));

        [HttpGet("grid")]
        public async Task<IActionResult> Grid(
            string userType,
            string userCode,
            string customerCode = "")
        => Ok(await _mediator.Send(new GetKamGridQuery(userType, userCode, customerCode)));

        [HttpGet("summary")]
        public async Task<IActionResult> Summary(
            string userType,
            string userCode,
            string customerCode = "")
        => Ok(await _mediator.Send(
            new GetKamSummaryQuery(userType, userCode, customerCode)));

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateKamCommand cmd)
            => Ok(await _mediator.Send(cmd));
    }
}
