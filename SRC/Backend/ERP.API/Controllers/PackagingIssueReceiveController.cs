using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackagingIssueReceiveController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PackagingIssueReceiveController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Customers")]
        public async Task<IActionResult> GetCustomers()
        {
            try
            {
                var result = await _mediator.Send(new GetPackagingIssueCustomersQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Invoices")]
        public async Task<IActionResult> GetInvoices([FromQuery] string customerId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(customerId))
                    return BadRequest(new { error = "Customer is required" });

                var result = await _mediator.Send(new GetPackagingIssueInvoicesQuery(customerId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("ProductDetails")]
        public async Task<IActionResult> GetProductDetails([FromQuery] string dwbno)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dwbno))
                    return BadRequest(new { error = "DWBNO is required" });

                var result = await _mediator.Send(new GetPackagingProductDetailsQuery(dwbno));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] PackagingIssueReceiveSubmitRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req?.Dwbno))
                    return BadRequest(new { error = "DWBNO is required" });

                var result = await _mediator.Send(new SubmitPackagingIssueReceiveCommand(req));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
