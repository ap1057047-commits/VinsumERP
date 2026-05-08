using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubLedgerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubLedgerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetSubLedgerListQuery();
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SubLedgerSaveRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request?.Items == null)
                    return BadRequest(new { error = "No payload provided" });

                var providedUser = string.IsNullOrWhiteSpace(request.User) ? null : request.User;
                var effectiveUser = providedUser ?? User?.Identity?.Name ?? "SYSTEM";

                request.User = effectiveUser;

                var command = new SaveSubLedgerCommand
                {
                    Request = request
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
