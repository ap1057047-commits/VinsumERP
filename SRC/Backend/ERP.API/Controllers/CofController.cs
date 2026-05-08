using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CofController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CofController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Entry")]
        public async Task<IActionResult> GetEntry(string cofNo, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetCofEntryQuery { CofNo = cofNo };
                var result = await _mediator.Send(query, cancellationToken);

                return Ok(new
                {
                    header = result.Header,
                    lines = result.Lines,
                    branches = result.Branches
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] CofSaveRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { error = "Invalid payload" });

                var command = new SaveCofCommand
                {
                    CofNo = request.CofNo,
                    BookingBranch = request.BookingBranch,
                    CustomerCode = request.CustomerCode,
                    CustomerName = request.CustomerName,
                    DispatchedFrom = request.DispatchedFrom,
                    DispatchedTo = request.DispatchedTo,
                    TptMode = request.TptMode,
                    NoOfArticle = request.NoOfArticle,
                    DeliveryStatus = request.DeliveryStatus,
                    ActualBookedWeight = request.ActualBookedWeight,
                    DeliveredWeight = request.DeliveredWeight,
                    PkgMode = request.PkgMode,
                    Remarks = request.Remarks,
                    TotalInvAmt = request.TotalInvAmt,
                    Lines = request.Lines,
                    UserId = request.UserId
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