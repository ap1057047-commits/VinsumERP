using System;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Bill_FlowActionsUpdateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public Bill_FlowActionsUpdateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetList(string fromDate, string toDate)
        {
            try
            {
                var result = await _mediator.Send(
                    new GetBillFlowActionListQuery
                    {
                        FromDate = fromDate,
                        ToDate = toDate
                    });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] BillFlowActionUpdateRequestDto request)
        {
            try
            {
                var result = await _mediator.Send(
                    new SaveBillFlowActionsCommand
                    {
                        Request = request
                    });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
