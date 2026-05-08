using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtherBillingPartyChangeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OtherBillingPartyChangeController(IMediator mediator) => _mediator = mediator;



        /// <summary>
        /// This API used for getting bill details using Docket Numbers
        /// </summary>
        /// <param name="DocketNumbers"></param>
        /// <returns></returns>
        [HttpPost("getbilldetails")]
        public async Task<IActionResult> GetBillingDetails([FromBody]List<long> DocketNumbers)
        {
            if (DocketNumbers == null || DocketNumbers.Count() == 0)
            {
                return BadRequest("No Docket numbers provided.");

            }
             
            var result = await _mediator.Send(new DocketBillingQueries(DocketNumbers));
            return Ok(result);

        }




        /// <summary>
        /// This API will update the bill details 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPut("updatebillingdetails")]
        public async Task<IActionResult> UpdateBillingDetails([FromBody] UpdateDocketBillingDataCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

    }
}
