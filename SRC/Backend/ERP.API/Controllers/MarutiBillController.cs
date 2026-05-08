using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarutiBillController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MarutiBillController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("bills")]
        public async Task<IActionResult> GetBills()
        {
            try
            {
                var result = await _mediator.Send(new GetMarutiBillsQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] MarutiBillSubmitRequest model)
        {
            try
            {
                if (model == null || string.IsNullOrEmpty(model.BillNo))
                    return BadRequest("billNo required");

                var result = await _mediator.Send(new SubmitMarutiBillCommand { Request = model });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
