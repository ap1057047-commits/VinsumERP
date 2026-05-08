using ERP.Application.DTOs;
using ERP.Application.Handlers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/HRMS/[controller]")]
    [ApiController]
    [Tags("HRMS")]
    public class LoanMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LoanMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetLoans(
            [FromQuery] int divCode, 
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLoanMasterQuery { DivCode = divCode }, cancellationToken);
            return Ok(result); 
        }

        [HttpPost]
        public async Task<IActionResult> SaveLoan(
            [FromBody] LoanMasterDto request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveLoanMasterCommand { Data = request }, cancellationToken);
            return Ok(result);
        }
    }
}
