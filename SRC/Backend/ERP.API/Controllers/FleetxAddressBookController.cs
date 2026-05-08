using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/fleetx/addressbook")]
    public class FleetxAddressBookController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FleetxAddressBookController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{branchCode}")]
        public async Task<IActionResult> Get(string branchCode)
            => Ok(await _mediator.Send(
                new GetFleetxByBranchQuery(branchCode)));

        [HttpPost]
        public async Task<IActionResult> Save(
            [FromBody] FleetxSaveRequest req)
        {
            var result = await _mediator.Send(
                new SaveFleetxAddressCommand(req));

            return Ok(new { message = result });
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] FleetxSaveRequest req)
        {
            var result = await _mediator.Send(
                new UpdateFleetxAddressCommand(req));

            return Ok(new { message = result });
        }
    }
}
