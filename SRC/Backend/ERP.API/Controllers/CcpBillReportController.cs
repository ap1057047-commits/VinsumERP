using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpBillReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpBillReportController(IMediator mediator)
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

        [HttpGet("billing-customers")]
        public async Task<IActionResult> GetBillingCustomers(string branch)
        {
            try
            {
                var result = await _mediator.Send(new GetCcpBillingCustomersQuery { Branch = branch });
                return Ok(result.Select(c => new { value = c.Value, label = c.Label }));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("report")]
        public async Task<IActionResult> GetReport([FromBody] CcpBillReportRequest req)
        {
            try
            {
                var result = await _mediator.Send(new GetCcpBillReportQuery { Request = req });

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
