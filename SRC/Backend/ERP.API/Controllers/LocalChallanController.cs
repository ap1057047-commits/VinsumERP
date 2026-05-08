using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ERP.Application.Commands.LocalChallan;
using ERP.Application.DTOs.LocalChallan;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/local-challan")]
    public class LocalChallanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LocalChallanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLocalChallanRequest request)
        {
            var challanNo = await _mediator.Send(
                new CreateLocalChallanCommand { Request = request });

            return Ok(new
            {
                challanNo,
                message = "Local Challan created successfully"
            });
        }
    }
}
