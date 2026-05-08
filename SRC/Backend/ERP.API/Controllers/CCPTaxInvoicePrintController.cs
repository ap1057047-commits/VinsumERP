using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CCPTaxInvoicePrintController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CCPTaxInvoicePrintController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("tax-invoice/{invoiceNo}")]
        public async Task<IActionResult> GetTaxInvoice(string invoiceNo, [FromQuery] string billType = "FTL")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(invoiceNo))
                {
                    return BadRequest(new { message = "Invoice number is required" });
                }

                var query = new GetCCPTaxInvoiceQuery(invoiceNo, billType);
                var result = await _mediator.Send(query);

                if (result == null)
                {
                    return NotFound(new { 
                        message = $"Invoice '{invoiceNo}' not found in the database",
                        debug = "New handler is running - query returned null"
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorDetails = new
                {
                    message = "An error occurred while retrieving the invoice",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                };
                return StatusCode(500, errorDetails);
            }
        }

        [HttpPut("update-po/{invoiceNo}")]
        public async Task<IActionResult> UpdatePONumber(string invoiceNo, [FromBody] string poNumber)
        {
            if (string.IsNullOrWhiteSpace(poNumber))
            {
                return BadRequest(new { message = "PO Number is required" });
            }

            var command = new UpdateCCPPONumberCommand(invoiceNo, poNumber);
            var success = await _mediator.Send(command);

            if (!success)
            {
                return BadRequest(new { message = "Failed to update PO Number" });
            }

            return Ok(new { message = "PO NUMBER UPDATED!", success = true });
        }
    }
}