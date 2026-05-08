using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class frmBookingSlaEntryController : ControllerBase
{
    private readonly IMediator _mediator;

    public frmBookingSlaEntryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("init")]
    public async Task<IActionResult> Init([FromQuery] string branch)
    {
        return Ok(await _mediator.Send(new GetBookingSlaInit { Branch = branch }));
    }

    [HttpGet("consignees")]
    public async Task<IActionResult> GetConsignees([FromQuery] string deliveryBranch)
    {
        var result = await _mediator.Send(new GetBookingSlaConsignee
        {
            DeliveryBranch = deliveryBranch
        });

        return Ok(result);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] BookingSlaSaveRequest request)
    {
        await _mediator.Send(new SaveBookingSla { Data = request });
        return Ok();
    }


    [HttpGet("grid")]
    public async Task<IActionResult> Grid([FromQuery] string branch)
    {
        var result = await _mediator.Send(new GetBookingSlaGrid
        {
            Branch = branch
        });

        return Ok(result);
    }


}
