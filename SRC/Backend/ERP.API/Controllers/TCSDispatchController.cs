using ERP.Application.Commands;
using ERP.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TCSDispatchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TCSDispatchController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("gettcsdetails")]
        public async Task<IActionResult> Update([FromBody] ShowTCSDetailRequest request)
        {
            var stationaryAllocationCommand = new GetTCSDetailsCommand(request);
            var data = await _mediator.Send(stationaryAllocationCommand);
            return Ok(data);
            //  return Ok(await _mediator.Send(cmd));
        }



        [HttpPost("savedispatchedtcs")]
        public async Task<IActionResult> CreateDispatch([FromBody] SaveDispatchedTCSCommand request)
        {
            try
            {
                var dispatchId = await _mediator.Send(request);
                return Ok(new { Success = true, DispatchID = dispatchId });
            }
            catch (SqlException ex)
            { 
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }




    }
}
