using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchInOutWeightController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchInOutWeightController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Report")]
        public async Task<IActionResult> Report(string fromDate, string toDate, string branchType, string branch)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                    return BadRequest(new { error = "From and To dates required" });

                var result = await _mediator.Send(new GetBranchInOutWeightReportQuery(fromDate, toDate, branchType, branch));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
