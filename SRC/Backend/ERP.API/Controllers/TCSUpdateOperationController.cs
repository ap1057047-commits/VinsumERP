using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TCSUpdateOperationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TCSUpdateOperationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("gettcsupdatedetails")]
        public async Task<IActionResult> GetPackagingChallanData([FromBody] TcsDetailsForUpdateRequest request)
        {
            var result = await _mediator.Send(new GetFullTcsDetailsQuery(request));


            return Ok(result);

        }


        [HttpPost("updatetcsdetails")]
        public async Task<IActionResult> UpdateEntry([FromBody] TCSUpdateOperationCommand command)
        { 
            var result = await _mediator.Send(command);

            return Ok(result);
        }


        [HttpDelete("deletetcsdetail")]
        public async Task<IActionResult> Archive(DeleteTCSDetailsCommand request)
        {
            var result = await _mediator.Send(request);

            return Ok(result);
        }

    }
}
