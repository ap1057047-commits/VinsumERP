using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/enquiry")]
public class EnquiryController : ControllerBase
{
    private readonly IMediator _mediator;

    public EnquiryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Handles the "DKT" (Docket) search type.
    /// </summary>
    [HttpGet("docket/{docketNumber}")]
    public async Task<IActionResult> GetDocketDetails(string docketNumber)
    {
        try
        {
            var query = new GetDocketDetailQuery(docketNumber);
            var result = await _mediator.Send(query);

            if (result.DocketDetails == null && result.CustomerInfo == null)
            {
                // If the first two result sets (the most critical ones) are empty, the docket doesn't exist.
                return NotFound($"Docket {docketNumber} not found.");
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // --- TODO: IMPLEMENTATION FOR OTHER SEARCH TYPES ---

    /// <summary>
    /// Handles the "INV" (Invoice) search type.
    /// </summary>
    [HttpGet("invoice/{invoiceNumber}")]
    public Task<IActionResult> GetInvoiceDetails(string invoiceNumber)
    {
        // The original SQL for "INV" is a single SELECT statement.
        // TODO: Create an 'GetInvoiceDetailsQuery' and 'GetInvoiceDetailsQueryHandler'
        // The handler will use a simpler DbSet<T>.FromSqlRaw() or DbContext.Database.SqlQueryRaw<T>().
        throw new NotImplementedException("INV search is not yet implemented.");
    }

    /// <summary>
    /// Handles the "GRN" (GRN) search type.
    /// </summary>
    [HttpGet("grn/{grnNumber}")]
    public Task<IActionResult> GetGRNDetails(string grnNumber)
    {
        // The original SQL for "GRN" is a single SELECT statement.
        // TODO: Create an 'GetGrnDetailsQuery' and 'GetGrnDetailsQueryHandler'
        // This query is structurally similar to the INV query.
        throw new NotImplementedException("GRN search is not yet implemented.");
    }
}