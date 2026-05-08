using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcpBillUploadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CcpBillUploadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var result = await _mediator.Send(new GetCcpUploadCustomersQuery());
            return Ok(result.Select(c => new { id = c.Id, text = c.Text }));
        }

        [HttpGet("PendingInvoices")]
        public async Task<IActionResult> GetPendingInvoices(string branch, string customerFull)
        {
            if (string.IsNullOrEmpty(branch) || string.IsNullOrEmpty(customerFull))
                return BadRequest("branch and customerFull are required");

            var result = await _mediator.Send(new GetCcpPendingInvoicesQuery
            {
                Branch = branch,
                CustomerFull = customerFull
            });

            return Ok(result);
        }

        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromBody] CcpUploadRequest req)
        {
            if (req == null || req.Invoices == null || req.Invoices.Count == 0)
                return BadRequest("No invoices provided");

            var result = await _mediator.Send(new UploadCcpBillCommand { Request = req });
            return Ok(result);
        }
    }
}
