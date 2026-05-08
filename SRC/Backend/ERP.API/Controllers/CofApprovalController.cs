using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CofApprovalController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CofApprovalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Entry")]
        public async Task<IActionResult> GetForApproval(string cofNo, string userCode, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrEmpty(cofNo) || string.IsNullOrEmpty(userCode))
                    return BadRequest(new { error = "cofNo and userCode are required" });

                var query = new GetCofApprovalEntryQuery
                {
                    CofNo = cofNo,
                    UserCode = userCode
                };

                var result = await _mediator.Send(query, cancellationToken);

                return Ok(new
                {
                    header = result.Header,
                    lines = result.Lines
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Approve")]
        public async Task<IActionResult> Approve([FromBody] CofApprovalRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.CofNo) || string.IsNullOrEmpty(request.UserCode))
                    return BadRequest(new { error = "CofNo and UserCode required" });

                var command = new ApproveCofCommand
                {
                    CofNo = request.CofNo,
                    UserCode = request.UserCode
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Reject")]
        public async Task<IActionResult> Reject([FromBody] CofApprovalRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.CofNo) || string.IsNullOrEmpty(request.UserCode))
                    return BadRequest(new { error = "CofNo and UserCode required" });

                var command = new RejectCofCommand
                {
                    CofNo = request.CofNo,
                    UserCode = request.UserCode
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
