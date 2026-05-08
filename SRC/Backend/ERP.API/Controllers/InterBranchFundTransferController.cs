using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterBranchFundTransferController : ControllerBase
    {

        private readonly IMediator _mediator;

        public InterBranchFundTransferController(IMediator mediator) => _mediator = mediator;

        [HttpGet("financial-years")]
        public async Task<ActionResult> GetFinancialYears()
        {
            var result = await _mediator.Send(new GetFinancialYearQuery());
            return Ok(result);
        }

        [HttpGet("document-types")]
        public async Task<ActionResult> GetFundTransferDocs()
        {
            
            var result = await _mediator.Send(new GetDocumentTypesQuery());
            return Ok(result);
        }




        [HttpGet("bank-list")]
        public async Task<ActionResult> GetBankList([FromQuery] string paymode)
        {
            if (string.IsNullOrEmpty(paymode))
            {
                return BadRequest("Payment mode not found..!!");
            }

            var result = await _mediator.Send(new GetBankListQuery(paymode));
            return Ok(result);
        }


        [HttpPost("save-fund-transfer")]
        public async Task<IActionResult> SaveTransferredData([FromBody] InterBranchFundTransferCommand request)
        {
            var result = await _mediator.Send(request);

            return Ok(result);
        }

        [HttpPut("update-fund-transfer")]
        public async Task<IActionResult> UpdateDocDetails([FromBody] InterBranchFundTransferUpdateCommand request)
        {
            var result = await _mediator.Send(request);

            return Ok(result);
        }
        



    }
}
