using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TransferController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// API for Page_Load: Retrieves distinct customers that are configured as a source (FROM_CUSTOMER) in the RPE flow master.
        /// </summary>
        [HttpGet("from-customers")]
        public async Task<IActionResult> GetFromCustomers()
        {
            try
            {
                var query = new GetFromCustomersQuery();

                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// API for GetToCustomer: Retrieves distinct destination customers 
        /// that have a valid RPE flow starting from the specified source customer.
        /// </summary>
        /// <param name="fromCustomerCode">The CustomerCode (VAL) of the selected source customer.</param>
        [HttpGet("to-customers/{fromCustomerCode}")]
        public async Task<IActionResult> GetToCustomers(int fromCustomerCode)
        {
            try
            {
                if (fromCustomerCode <= 0)
                {
                    return BadRequest("Invalid source customer code.");
                }

                var query = new GetToCustomersQuery(fromCustomerCode);

                var result = await _mediator.Send(query);

                if (result == null || !result.Any())
                {
                    return NotFound("No destination customers found for the specified source customer.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// API for GetFlow: Retrieves distinct RPE flow IDs (Part Name and Flow Segment) 
        /// that are valid for the selected source and destination customers.
        /// </summary>
        /// <param name="fromCustomerCode">The CustomerCode of the selected source customer.</param>
        /// <param name="toCustomerCode">The CustomerCode of the selected destination customer.</param>
        [HttpGet("flows/{fromCustomerCode}/{toCustomerCode}")]
        public async Task<IActionResult> GetTransferFlows(int fromCustomerCode, int toCustomerCode)
        {
            try
            {
                if (fromCustomerCode <= 0 || toCustomerCode <= 0)
                {
                    return BadRequest("Both source and destination customer codes must be valid.");
                }

                var query = new GetTransferFlowsQuery(fromCustomerCode, toCustomerCode);

                var result = await _mediator.Send(query);

                if (result == null || !result.Any())
                {
                    return NotFound("No flows found for the specified customers.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// API for KitDetail: Retrieves the kit details associated with a specific RPE Flow ID.
        /// </summary>
        /// <param name="flowId">The unique ID of the RPE flow (e.g., DEL/100001/MUM/100002/P01/C01).</param>
        [HttpGet("kit-details/{flowId}")]
        public async Task<IActionResult> GetKitDetails(string flowId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(flowId))
                {
                    return BadRequest("Flow ID cannot be empty.");
                }

                var query = new GetKitDetailsQuery(flowId);

                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// API for btnSave_Click: Creates a new Transferout Header and associated Details in a single transaction.
        /// </summary>
        /// <param name="command">The header and detail data for the transferout operation.</param>
        [HttpPost("transferout")]
        public async Task<IActionResult> CreateTransferout([FromBody] CreateTransferoutCommand command)
        {
            try
            {
                int requestNo = await _mediator.Send(command);
                return StatusCode(StatusCodes.Status201Created, requestNo);
            }
            catch (ValidationException vex)
            {
                return BadRequest(new { error = vex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred during the transferout creation.");
            }
        }
    }
}
