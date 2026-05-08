using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class bill_printController : ControllerBase
    {
        private readonly IMediator _mediator;

        public bill_printController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // -------- API 1 (already working) --------
        [HttpGet("header")]
        public async Task<IActionResult> GetHeader(string billNo)
        {
            try
            {
                var result = await _mediator.Send(new GetBillPrintHeaderQuery
                {
                    BillNo = billNo
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("dockets/od")]
        public async Task<IActionResult> GetDocketsOD(string groupInvNumber)
        {
            try
            {
                var result = await _mediator.Send(new GetBillPrintDocketOdQuery
                {
                    GroupInvNumber = groupInvNumber
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
		[HttpGet("dockets/dwi")]
        public async Task<IActionResult> GetDocketsDWI(string groupInvNumber)
        {
            try
            {
                var result = await _mediator.Send(new GetBillPrintDocketDwiQuery
                {
                    GroupInvNumber = groupInvNumber
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("dockets/dwp")]
        public async Task<IActionResult> GetDocketsDWP(string groupInvNumber)
        {
            try
            {
                var result = await _mediator.Send(new GetBillPrintDocketDwpQuery
                {
                    GroupInvNumber = groupInvNumber
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("payments")]
        public async Task<IActionResult> GetPayments(string groupInvNumber)
        {
            try
            {
                var result = await _mediator.Send(new GetBillPrintPaymentQuery
                {
                    GroupInvNumber = groupInvNumber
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
