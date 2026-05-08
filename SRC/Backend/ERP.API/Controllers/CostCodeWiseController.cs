using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/codeCodeWise")]
    public class CostCodeWiseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CostCodeWiseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("cost-code/search")]
        public async Task<IActionResult> SearchCostCode([FromQuery] string prefix)
        {
            return Ok(await _mediator.Send(
                new SearchCostCodeQuery(prefix)
            ));
        }

        [HttpPost("ledger-ccw/export")]
        public async Task<IActionResult> ExportLedger([FromBody] LedgerCCWRequest request)
        {
            var file = await _mediator.Send(
                new ExportLedgerCCWCommand(request)
            );

            return File(
                file,
                "application/vnd.ms-excel",
                "LedgerWithOC.xlsx"
            );
        }
    }
}
