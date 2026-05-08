using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackagingWareHouseOutController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PackagingWareHouseOutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("FromCustomers")]
        public async Task<IActionResult> GetFromCustomers()
        {
            try
            {
                var result = await _mediator.Send(new GetPackagingFromCustomersQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("ToCustomers")]
        public async Task<IActionResult> GetToCustomers([FromQuery] string fromCustomer)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromCustomer))
                    return BadRequest(new { error = "From Customer is required" });

                var result = await _mediator.Send(new GetPackagingToCustomersQuery(fromCustomer));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Parts")]
        public async Task<IActionResult> GetParts([FromQuery] string fromCustomer, [FromQuery] string toCustomer)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromCustomer) || string.IsNullOrWhiteSpace(toCustomer))
                    return BadRequest(new { error = "From and To Customer are required" });

                var result = await _mediator.Send(new GetPartsQuery(fromCustomer, toCustomer));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("KitDetails")]
        public async Task<IActionResult> GetKitDetails([FromQuery] string flowId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(flowId))
                    return BadRequest(new { error = "Flow ID is required" });

                var result = await _mediator.Send(new GetPackagingKitDetailsQuery(flowId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("CheckStock")]
        public async Task<IActionResult> CheckStock([FromQuery] string fromCustomer, [FromQuery] string flowId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(flowId))
                    return BadRequest(new { error = "Flow ID is required" });

                var result = await _mediator.Send(new CheckStockQuery(fromCustomer, flowId));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Submit")]
        public async Task<IActionResult> Submit([FromBody] PackagingWareHouseOutSubmitRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req?.FromCustomer))
                    return BadRequest(new { error = "From Customer is required" });
                if (string.IsNullOrWhiteSpace(req?.ToCustomer))
                    return BadRequest(new { error = "To Customer is required" });
                if (string.IsNullOrWhiteSpace(req?.ChallanNo))
                    return BadRequest(new { error = "Challan No is required" });
                if (req.Parts == null || req.Parts.Count == 0)
                    return BadRequest(new { error = "At least one part is required" });

                var command = new SubmitPackagingWareHouseOutCommand(req);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
