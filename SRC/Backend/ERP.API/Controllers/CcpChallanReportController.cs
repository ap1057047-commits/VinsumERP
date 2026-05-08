using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpChallanReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpChallanReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetCcpBranchesQuery());
                return Ok(result.Select(b => new { value = b.Value, label = b.Label }));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("report")]
        public async Task<IActionResult> GetReport([FromBody] CcpChallanReportRequest req)
        {
            try
            {
                var result = await _mediator.Send(new GetCcpChallanReportQuery { Request = req });

                if (req.Export)
                {
                    return File(result.CsvContent, "text/csv", result.FileName);
                }

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
