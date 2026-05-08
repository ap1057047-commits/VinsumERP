using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TcsAmountAndAdvanceChangeController : ControllerBase
    {

        private readonly IMediator _mediator;

        public TcsAmountAndAdvanceChangeController(IMediator mediator) => _mediator = mediator;


        [HttpGet("gettcsdetails/{tcsNumber}")]
        public async Task<ActionResult<TcsFinancialDataResponse>> GetFinancialData(string tcsNumber)
        {
            var result = await _mediator.Send(new GetTcsFinancialDataQuery(tcsNumber));
            return Ok(result);
        }


        [HttpPost("update")]
        public async Task<IActionResult> UpdateTCS([FromBody] TcsAmountAndAdvanceChangeCommand command)
        { 
            var response = await _mediator.Send(command);
            return Ok(response); 
        }


    }
}
