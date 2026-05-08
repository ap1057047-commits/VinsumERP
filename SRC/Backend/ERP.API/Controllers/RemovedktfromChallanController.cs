using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RemovedktfromChallanController : ControllerBase
    {

        private readonly IMediator _mediator;

        public RemovedktfromChallanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getmanifestdetails")]
        public async Task<IActionResult> GetDetails(string challanId)
        {
            var query = new GetManifestDetailsQuery(challanId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [HttpDelete("deletedocket")]
        public async Task<IActionResult> CreateDispatch([FromBody] RemoveDocketsFromChallanCommand request)
        {
            try
            {
                var result = await _mediator.Send(request);
                return Ok(result);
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
