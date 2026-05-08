using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormanMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FormanMasterController(IMediator mediator) => _mediator = mediator;

        /// <summary>
        /// This API will return all the forman details
        /// </summary>
        /// <returns></returns>

        [HttpGet("getallformandetails")]
        public async Task<ActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllForemenQuery());
            return Ok(result);
        }


        /// <summary>
        /// This API will return details of a forman on basis of forman ID
        /// </summary>
        /// <param name="formanId"></param>
        /// <returns></returns>
        [HttpGet("getformandetailsbtid")]
        public async Task<ActionResult> GetFormanDetailsById([FromQuery] long formanId)
        {
            var result = await _mediator.Send(new GetForemenDetailsByIdQuery(formanId));
            return Ok(result);
        }


        /// <summary>
        /// This API will save or update forman details
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("saveformandetails")]
        public async Task<IActionResult> ManageForeman([FromBody] FormanMasterCommands command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);           
        }


    }
}
