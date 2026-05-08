using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/finance/gl")]
    public class GLAccountGroupController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GLAccountGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("nature")]
        public async Task<IActionResult> GetNature()
        {
            var result = await _mediator.Send(new GetGLNatureQuery());
            return Ok(result);
        }

        [HttpGet("schedule")]
        public async Task<IActionResult> GetSchedule([FromQuery] string nature)
        {
            if (string.IsNullOrWhiteSpace(nature))
                return BadRequest("Nature is required");

            var result = await _mediator.Send(
                new GetGLScheduleQuery(nature)
            );

            return Ok(result);
        }

        [HttpGet("group-codes")]
        public async Task<IActionResult> GetGroupCodes(
            [FromQuery] string nature,
            [FromQuery] string schedule)
        {
            if (string.IsNullOrWhiteSpace(nature) ||
                string.IsNullOrWhiteSpace(schedule))
                return BadRequest("Nature and Schedule are required");

            var result = await _mediator.Send(
                new GetGLGroupCodesQuery(nature, schedule)
            );

            return Ok(result);
        }

        [HttpGet("groups")]
        public async Task<IActionResult> GetGroups(
            [FromQuery] string nature,
            [FromQuery] string schedule)
        {
            if (string.IsNullOrWhiteSpace(nature) ||
                string.IsNullOrWhiteSpace(schedule))
                return BadRequest("Nature and Schedule are required");

            var result = await _mediator.Send(
                new GetGLGroupGridQuery(nature, schedule)
            );

            return Ok(result);
        }

        [HttpPost("group")]
        public async Task<IActionResult> SaveGroup(
            [FromBody] SaveGLGroupCommand command)
        {
            if (command is null)
                return BadRequest("Invalid payload");

            await _mediator.Send(command);

            return Ok(new
            {
                message = command.IsUpdate
                    ? "Record Successfully Updated"
                    : "Record Successfully Inserted"
            });
        }
    }
}
