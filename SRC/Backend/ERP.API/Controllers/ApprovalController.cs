using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ApprovalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("GetApprovalReport")]
        public async Task<IActionResult> GetApprovalReport([FromBody] ApprovalReportRequest req)
        {
            try
            {
                if (req == null) return BadRequest(new { error = "Invalid request" });
                if (string.IsNullOrEmpty(req.FromDate) || string.IsNullOrEmpty(req.ToDate))
                    return BadRequest(new { error = "FromDate and ToDate required" });

                var query = new GetApprovalReportQuery
                {
                    FromDate = req.FromDate,
                    ToDate = req.ToDate
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Pending")]
        public async Task<IActionResult> Pending()
        {
            try
            {
                var query = new GetPendingApprovalsQuery();
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Approve")]
        public async Task<IActionResult> Approve([FromBody] ApprovalActionRequest req)
        {
            try
            {
                if (req == null || string.IsNullOrEmpty(req.AppNo)) return BadRequest(new { error = "AppNo required" });

                var command = new ApproveCommand
                {
                    AppNo = req.AppNo,
                    ModifiedBy = req.ModifiedBy
                };

                await _mediator.Send(command);
                return Ok(new { success = true, message = "Approved Successfully !!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Reject")]
        public async Task<IActionResult> Reject([FromBody] ApprovalActionRequest req)
        {
            try
            {
                if (req == null || string.IsNullOrEmpty(req.AppNo)) return BadRequest(new { error = "AppNo required" });

                var command = new RejectCommand
                {
                    AppNo = req.AppNo,
                    ModifiedBy = req.ModifiedBy
                };

                await _mediator.Send(command);
                return Ok(new { success = true, message = "Rejected Successfully !!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
