using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchExpenseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchExpenseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Report")]
        public async Task<IActionResult> Report(string type, string from, string to)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                    return BadRequest(new { error = "From and To dates required" });

                var result = await _mediator.Send(new GetBranchExpenseReportQuery(type, from, to));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Download")]
        public async Task<IActionResult> Download(string srNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(srNo)) return BadRequest(new { error = "srNo required" });
                var (fileContent, fileName) = await _mediator.Send(new GetBranchExpenseDownloadQuery(srNo));
                return File(fileContent, "application/octet-stream", fileName);
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
