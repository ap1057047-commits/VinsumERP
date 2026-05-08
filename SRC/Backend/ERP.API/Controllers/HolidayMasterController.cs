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
    public class HolidayMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HolidayMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetHolidays")]
        public async Task<IActionResult> GetHolidays(
            [FromQuery] int divCode,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetHolidayEventsQuery { DivCode = divCode }, cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetBranches")]
        public async Task<IActionResult> GetBranches(
            [FromQuery] int divCode,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetHolidayBranchesQuery { DivCode = divCode }, cancellationToken);
            return Ok(result);
        }

        [HttpPost("SaveHoliday")]
        public async Task<IActionResult> SaveHoliday(
            [FromBody] SaveHolidayMasterDto request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveHolidayCommand { Data = request }, cancellationToken);
            return Ok(result);
        }

        [HttpPost("UpdateHoliday")]
        public async Task<IActionResult> UpdateHoliday(
            [FromBody] UpdateHolidayDto request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateHolidayCommand { Data = request }, cancellationToken);
            return Ok(result);
        }
    }
}
