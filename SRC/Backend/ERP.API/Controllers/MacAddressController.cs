using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MacAddressController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MacAddressController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("getmacaddressdetails/{macAddress}")]
        public async Task<IActionResult> GetMacAddressDetails(string macAddress)
        {
            var data = await _mediator.Send(new GetMacAddressQueries(macAddress));
            if (data == null) return NotFound("No Data Found");
            return Ok(data);
        }



        [HttpPost("save-macaddressdetails")]
        public async Task<IActionResult> SaveMacAddressDetails(MacAddressCommand request)
        {
            var data = await _mediator.Send(request);
            if (data == null) return NotFound("No Data Found");
            return Ok(data);
        }


        [HttpPut("update-macaddressdetails")]
        public async Task<IActionResult> SaveMacAddressDetails(MacAddressUpdateCommand request)
        {
            var data = await _mediator.Send(request);
            if (data == null) return NotFound("No Data Found");
            return Ok(data);
        }

    }
}
