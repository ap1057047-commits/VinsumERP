using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceUpdateOperationController : ControllerBase
    {



        private readonly IMediator _mediator;

        public InvoiceUpdateOperationController(IMediator mediator) => _mediator = mediator;

        [HttpPost("getinvoicedetails")]
        public async Task<IActionResult> GetItems([FromBody] DocketDetailsRequest request)
        {
            var result = await _mediator.Send(new InvoiceUpdateOperationQueries(request));
            return Ok(result);
        }



        [HttpPost("updateinvoicedetails")]
        public async Task<IActionResult> UpdateInvoiceDetails([FromBody] UpdateInvoiceDetailRequest request)
        {
            var result=await _mediator.Send(new InvoiceUpdateOperationCommand(request));
            return Ok(result);
        }

        


    }
}
