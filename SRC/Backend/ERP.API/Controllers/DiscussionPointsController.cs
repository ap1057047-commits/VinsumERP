using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscussionPointsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiscussionPointsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList(string dept = null)
        {
            try
            {
                var result = await _mediator.Send(new GetDiscussionPointsListQuery { Dept = dept });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] List<DiscussionPointUpdateItem> items)
        {
            if (items == null || items.Count == 0)
                return BadRequest(new { error = "No items provided" });

            try
            {
                var result = await _mediator.Send(new UpdateDiscussionPointsCommand { Items = items });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
