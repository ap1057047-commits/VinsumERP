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
    public class AbsenceMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AbsenceMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAbsenceMaster(
            [FromQuery] int divCode, 
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAbsenceMasterQuery { DivCode = divCode }, cancellationToken);
            return Ok(result); 
        }

        [HttpPost]
        public async Task<IActionResult> SaveAbsenceMaster(
            [FromBody] AbsenceMasterDto request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveAbsenceMasterCommand { Data = request }, cancellationToken);
            return Ok(result);
        }
    }
}
