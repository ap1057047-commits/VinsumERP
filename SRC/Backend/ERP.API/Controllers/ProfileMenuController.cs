using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileMenuController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfileMenuController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<ProfileResponse>>> GetProfile(
        [FromQuery] string userCode,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUserProfileQuery { UserCode = userCode };
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.Success)
        {
            return result.Message == "User not found" ? NotFound(result) : BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("menu/search")]
    public async Task<ActionResult<ApiResponse<List<MenuSearchResponse>>>> SearchMenu(
        [FromQuery] string q = "",
        CancellationToken cancellationToken = default)
    {
        var query = new SearchMenuQuery { Prefix = q };
        var result = await _mediator.Send(query, cancellationToken);
        
        if (!result.Success)
        {
            return StatusCode(500, result);
        }

        return Ok(result);
    }

    [HttpPost("profile")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateProfileCommand
        {
            UserCode = request.UserCode,
            Email = request.Email,
            Mobile = request.Mobile
        };

        var result = await _mediator.Send(command, cancellationToken);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}