using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-visit-feedback")]
    public class CustomerVisitFeedbackController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerVisitFeedbackController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("customers/{branch}")]
        public async Task<IActionResult> GetCustomers(string branch)
        {
            return Ok(await _mediator.Send(
                new GetToCustomerQuery(branch)));
        }

        [HttpGet("search-employee")]
        public async Task<IActionResult> SearchEmployee(string prefix)
        {
            return Ok(await _mediator.Send(
                new SearchEmployeeQuery(prefix)));
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitFeedback(
            SubmitVisitFeedbackCommand command)
        {
            string msg = await _mediator.Send(command);
            return Ok(msg);
        }
    }
}
