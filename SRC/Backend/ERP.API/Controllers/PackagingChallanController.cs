using ERP.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackagingChallanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PackagingChallanController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("getpackagingchallandata")]
        public async Task<IActionResult> GetPackagingChallanData([FromBody] PackagingChallanRequest request)
        {
            var result = await _mediator.Send(request);


            return Ok(result);

        }
    }
}
