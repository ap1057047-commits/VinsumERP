using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchPaymentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchPaymentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Zones")]
        public async Task<IActionResult> GetZones()
        {
            try
            {
                var result = await _mediator.Send(new GetPaymentZonesQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Branches")]
        public async Task<IActionResult> GetBranches(string zone = "")
        {
            try
            {
                var result = await _mediator.Send(new GetPaymentBranchesQuery(zone));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Pending")]
        public async Task<IActionResult> Pending(string zone = "", string branch = "", string from = "", string to = "")
        {
            try
            {
                var result = await _mediator.Send(new GetPendingPaymentsQuery(zone, branch, from, to));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Approve")]
        public async Task<IActionResult> Approve([FromBody] ApproveRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req?.RequestNo)) return BadRequest(new { error = "requestNo required" });
                var result = await _mediator.Send(new ApprovePaymentCommand(req));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Reject")]
        public async Task<IActionResult> Reject([FromBody] ApproveRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req?.RequestNo)) return BadRequest(new { error = "requestNo required" });
                var result = await _mediator.Send(new RejectPaymentCommand(req));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Report")]
        public async Task<IActionResult> Report(string zone = "", string branch = "", string from = "", string to = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                    return BadRequest(new { error = "From and To dates required" });

                var result = await _mediator.Send(new GetPaymentReportQuery(zone, branch, from, to));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Export")]
        public async Task<IActionResult> Export(string zone = "", string branch = "", string from = "", string to = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                    return BadRequest(new { error = "From and To dates required" });

                var result = await _mediator.Send(new ExportPaymentReportCommand(zone, branch, from, to));
                return File(result.FileContent, "text/csv", result.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
