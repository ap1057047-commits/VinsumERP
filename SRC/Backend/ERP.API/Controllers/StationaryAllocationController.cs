using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Handlers;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StationaryAllocationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StationaryAllocationController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("getdipatchbranchlist")]

        public async Task<IActionResult> GetDispatchBranchDetails()
        {
            var data = await _mediator.Send(new GetDispatchBranchDetailsQuery());

            if (data == null || data.Count == 0)
                return Ok(new { message = "--No Data Found--", data = new List<object>() });
            return Ok(data);


        }


        [HttpGet("searchdocket")]
        public async Task<IActionResult> SearchDocket(long docketNo)
        {
            var data = await _mediator.Send(new DocketSearchQuery(docketNo));
            if (data == null) return NotFound("Invalid Docket!");
            return Ok(data);
        }


        [HttpPost("allocatestationary")]
        public async Task<IActionResult> Update([FromBody] StationaryAllocationRequest request)
        {
            var stationaryAllocationCommand= new StationaryAllocationCommand(request);
            var data = await _mediator.Send(stationaryAllocationCommand);
            return Ok(data);
            //  return Ok(await _mediator.Send(cmd));
        }


        [HttpGet("docketlist")]
        public async Task<IActionResult> GetList(string bookletNo)
        {
            return Ok(await _mediator.Send(new GetDocketListQuery(bookletNo)));
        }

    }

}
