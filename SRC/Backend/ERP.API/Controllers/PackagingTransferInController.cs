using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackagingTransferInController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PackagingTransferInController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Customers")]
        public async Task<IActionResult> GetCustomers()
        {
            try
            {
                var result = await _mediator.Send(new GetPackagingTransferCustomersQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Invoices")]
        public async Task<IActionResult> GetInvoices([FromQuery] string customerId, [FromQuery] string fromDate, [FromQuery] string toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    return BadRequest(new { error = "From Date is required" });

                if (string.IsNullOrWhiteSpace(toDate))
                    return BadRequest(new { error = "To Date is required" });

                var result = await _mediator.Send(new GetPackagingTransferInvoicesQuery(customerId, fromDate, toDate));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] List<PackagingTransferInGRNEntry> entries)
        {
            try
            {
                if (entries == null || entries.Count == 0)
                    return BadRequest(new { error = "No entries to save" });

                var command = new SubmitPackagingTransferInCommand(entries);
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
