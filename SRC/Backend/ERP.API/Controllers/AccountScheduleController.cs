using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountScheduleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountScheduleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAccountNatures")]
        public async Task<IActionResult> GetAccountNatures()
        {
            try
            {
                var result = await _mediator.Send(new GetAccountNaturesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpGet("GetByNature")]
        public async Task<IActionResult> GetByNature(string nature)
        {
            try
            {
                if (string.IsNullOrEmpty(nature)) return BadRequest(new { error = "Nature required" });

                var result = await _mediator.Send(new GetAccountSchedulesByNatureQuery(nature));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetNewScheduleCode")]
        public async Task<IActionResult> GetNewScheduleCode(string nature)
        {
            try
            {
                if (string.IsNullOrEmpty(nature)) return BadRequest(new { error = "Nature required" });

                var result = await _mediator.Send(new GetNewScheduleCodeQuery(nature));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] AccountScheduleSaveRequest request)
        {
            try
            {
                if (request?.Items == null) return BadRequest(new { error = "No payload provided" });

                var command = new SaveAccountScheduleCommand(request.Items, request.User);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

