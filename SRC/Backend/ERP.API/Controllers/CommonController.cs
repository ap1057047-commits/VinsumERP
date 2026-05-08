using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ERP.Application.Queries.Common;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/common")]
    public class CommonController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CommonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("vehicles")]
        public async Task<IActionResult> SearchVehicles([FromQuery] string q)
        {
            return Ok(await _mediator.Send(new SearchVehicleQuery(q)));
        }

        [HttpGet("branches")]
        public async Task<IActionResult> LocalBranches()
        {
            return Ok(await _mediator.Send(new GetLocalBranchesQuery()));
        }

        [HttpGet("dockets")]
        public async Task<IActionResult> SearchDocket(
            [FromQuery] string dwbNo,
            [FromQuery] string fromBranch,
            [FromQuery] DateTime manifestDate)
        {
            var result = await _mediator.Send(
                new SearchDocketQuery
                {
                    DwbNo = dwbNo,
                    FromBranch = fromBranch,
                    ManifestDate = manifestDate.Date
                });

            return Ok(result);
        }
    }
}
