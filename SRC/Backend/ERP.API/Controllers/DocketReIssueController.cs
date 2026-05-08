using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocketReIssueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocketReIssueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches(CancellationToken cancellationToken)
        {
            var branches = await _mediator.Send(new GetDocketReissueBranchesQuery(), cancellationToken);
            return Ok(branches);
        }

        [HttpPost("reissue")]
        public async Task<IActionResult> ReIssueDocket([FromBody] ReIssueDocketDto data, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var updatedBy = User?.Identity?.Name ?? "SYSTEM";
            var result = await _mediator.Send(
                new ReissueDocketCommand(data.DocketNo, data.IssueToBranch, updatedBy),
                cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }

    public class ReIssueDocketDto
    {
        [Required]
        [MaxLength(30)]
        public string DocketNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string IssueToBranch { get; set; } = string.Empty;
    }
}