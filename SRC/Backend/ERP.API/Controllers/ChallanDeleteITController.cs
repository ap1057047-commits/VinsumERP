using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChallanDeleteITController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChallanDeleteITController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("challan/{challanNo}")]
    public async Task<IActionResult> GetChallanDetails(string challanNo)
    {
        var challan = await _mediator.Send(new GetChallanForDeleteQuery(challanNo));
        if (challan == null)
        {
            return NotFound(new { message = $"Challan {challanNo} not found." });
        }

        return Ok(challan);
    }

    [HttpDelete("challan/{challanNo}")]
    public async Task<IActionResult> DeleteChallan(string challanNo, [FromBody] DeleteChallanRequest? request)
    {
        var deletedBy = request?.DeletedBy ?? User.Identity?.Name ?? "ERPAPI";
        var result = await _mediator.Send(new DeleteChallanCommand(challanNo, deletedBy));

        if (!result.Success)
        {
            return NotFound(new { message = result.Message, success = false });
        }

        return Ok(new { message = result.Message, success = true });
    }
}

public class DeleteChallanRequest
{
    public string? DeletedBy { get; set; }
}
