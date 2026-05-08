using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpChallanPendingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpChallanPendingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("zones")]
        public async Task<IActionResult> GetZones([FromQuery] string branchType = "", [FromQuery] string branchCode = "")
        {
            try
            {
                var result = await _mediator.Send(new GetCcpZonesQuery
                {
                    BranchType = branchType,
                    BranchCode = branchCode
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] string zone = "")
        {
            try
            {
                var result = await _mediator.Send(new GetCcpChallanSummaryQuery { Zone = zone });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("manifest")]
        public async Task<IActionResult> GetManifest([FromQuery] string branch = "", [FromQuery] string manifestType = "")
        {
            try
            {
                var result = await _mediator.Send(new GetCcpManifestQuery
                {
                    Branch = branch,
                    ManifestType = manifestType
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
