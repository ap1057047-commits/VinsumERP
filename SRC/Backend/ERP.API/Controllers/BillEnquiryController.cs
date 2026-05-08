using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class BillEnquiryController : ControllerBase
{
    private readonly IMediator _mediator;

    public BillEnquiryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string billNo)
    {
        try
        {
            var result = await _mediator.Send(new GetBillEnquiryQuery
            {
                BillNo = billNo
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
