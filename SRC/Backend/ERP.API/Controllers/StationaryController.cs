using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/stationary")]
    public class StationaryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StationaryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string docketNo)
        {
            var data = await _mediator.Send(new SearchDocketByDocketNoQuery(docketNo));
            if (data == null) return NotFound("Invalid Docket!");
            return Ok(data);
        }

        [HttpGet("docket-list")]
        public async Task<IActionResult> GetList(string bookletNo)
        {
            return Ok(await _mediator.Send(new GetDocketListQuery(bookletNo)));
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update(UpdateStationaryCommand cmd)
        {
            return Ok(await _mediator.Send(cmd));
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            return Ok(await _mediator.Send(new GetStationaryBranchesQuery()));
        }
    }

}
