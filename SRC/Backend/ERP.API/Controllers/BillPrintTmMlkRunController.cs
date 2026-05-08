using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/bill-print-tm-mlk")]
    public class BillPrintTmMlkRunController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillPrintTmMlkRunController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("header")]
        public async Task<IActionResult> GetHeader([FromQuery] string billNo)
        {
            return Ok(await _mediator.Send(
                new GetBillPrintTmMlkHeaderQuery { BillNo = billNo }));
        }

        [HttpGet("line-items")]
        public async Task<IActionResult> GetLineItems([FromQuery] string billNo)
        {
            return Ok(await _mediator.Send(
                new GetBillPrintTmMlkLineItemsQuery { BillNo = billNo }));
        }
    }
}
