using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;

[ApiController]
[Route("api")]
public class GenericController : ControllerBase
{
    private readonly IMediator _mediator;

    public GenericController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("search-menu")]
    public async Task<IActionResult> SearchMenu([FromQuery] GetMenuSearchQuery query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query.PrefixText) ||
                string.IsNullOrWhiteSpace(query.UserType) ||
                string.IsNullOrWhiteSpace(query.UserCode) ||
                string.IsNullOrWhiteSpace(query.BranchCode))
            {
                return BadRequest(new { message = "User context and search text are required." });
            }

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    [HttpGet("menus")]
    public async Task<IActionResult> GetFullMenu([FromQuery] GetFullMenuQuery query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query.UserType) || string.IsNullOrWhiteSpace(query.UserCode))
            {
                return BadRequest(new { message = "User context is incomplete." });
            }
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Fetches all initialization data needed for the Master page (user info, accessible branches).
    /// </summary>
    [HttpGet("branches")]
    public async Task<IActionResult> GetInitData([FromQuery] GetInitBranchesQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.UserType) || string.IsNullOrWhiteSpace(query.CurrentBranchCode))
        {
            return BadRequest(new { message = "User context is required for initialization." });
        }

        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
