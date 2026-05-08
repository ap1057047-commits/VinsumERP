using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Queries;

[ApiController]
[Route("api/[controller]")]
public class PrintController : ControllerBase
{
    private readonly IMediator _mediator;

    public PrintController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves all data required to render a print copy of a docket (DWB).
    /// </summary>
    /// <param name="docketNumber">The DWB number to search for.</param>
    /// <returns>A comprehensive set of docket, item, and charge details.</returns>
    [HttpGet("docket/{docketNumber}")]
    public async Task<IActionResult> GetPrintDocketDetails(long docketNumber)
    {
        try
        {
            var query = new GetPrintDocketQuery(docketNumber);
            var result = await _mediator.Send(query);

            if (result.DocketDetails == null)
            {
                return NotFound($"Docket {docketNumber} not found.");
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
    [HttpGet("loa/{loaNumber}")]
    public async Task<IActionResult> GetLoaDetails(string loaNumber)
    {
        try
        {
            var query = new GetPrintLoaQuery(loaNumber);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

}