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
    public class DocketEntryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocketEntryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("init")]
        public async Task<IActionResult> InitializeDocketEntry([FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("BranchCode is required for initialization.");
                }

                var query = new GetBranchInitQuery { BranchCode = branchCode };
                var response = await _mediator.Send(query);

                if (!response.BookingAllowed)
                {
                    return StatusCode(403, response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("verify/{docketNumber}")]
        public async Task<IActionResult> VerifyDocket(string docketNumber, [FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(docketNumber) || string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("DocketNumber and BranchCode are required.");
                }

                var query = new GetDocketVerifyQuery
                {
                    DocketNumber = docketNumber,
                    BranchCode = branchCode
                };

                var response = await _mediator.Send(query);
                return Ok(new
                {
                    isValid = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("online/next")]
        public async Task<IActionResult> GetNextOnlineDocket([FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("BranchCode is required to generate a docket number.");
                }

                var query = new GetOnlineDocketQuery { BranchCode = branchCode };

                var response = await _mediator.Send(query);

                if (response.NextDocketNumber == "N")
                {
                    return StatusCode(404, new { error = "Could not generate next online docket number.", branchCode });
                }

                return Ok(new { DocketNumber = response.NextDocketNumber });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("service-types/{productCode}")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetServiceTypesByProduct(string productCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productCode))
                {
                    return BadRequest("ProductCode is required to fetch service types.");
                }

                var query = new GetServiceTypeQuery { ProductCode = productCode };

                var response = await _mediator.Send(query);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("billing/party/{paymentBasisCode}")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetPaymentBy(string paymentBasisCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentBasisCode))
                {
                    return BadRequest("PaymentBasisCode is required.");
                }

                var query = new GetPaymentByQuery { PaymentBasisCode = paymentBasisCode };
                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("billing/other-party-locations")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetCustomerLocation([FromQuery] bool isOtherParty)
        {
            try
            {
                var query = new GetCustomerLocationQuery { IsOtherParty = isOtherParty };
                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("consignors")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetConsignor([FromQuery] string branchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    return BadRequest("BranchCode is required to fetch consignors.");
                }

                var query = new GetConsignorQuery { BranchCode = branchCode };
                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("consignees")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetConsignee([FromQuery] string deliveryBranchCode, [FromQuery] string paymentBasisCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deliveryBranchCode))
                {
                    return BadRequest("DeliveryBranchCode is required to fetch consignees.");
                }

                var query = new GetConsigneeQuery
                {
                    DeliveryBranchCode = deliveryBranchCode,
                    PaymentBasisCode = paymentBasisCode
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("billing-party")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetBillingParty([FromQuery] string? paymentBy, [FromQuery] string? consignor,
            [FromQuery] string? consignee, [FromQuery] string? customerLocation)
        {
            try
            {
                var query = new GetBillingPartyQuery
                {
                    Consignee = consignee,
                    Consignor = consignor,
                    CustomerLocation = customerLocation,
                    PaymentBy = paymentBy
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("flows")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetFlows([FromQuery] string? currentBranch, [FromQuery] string? consignor,
            [FromQuery] string? consignee, [FromQuery] string? deliveryBranch, [FromQuery] string? returnCustomer, [FromQuery] string? serviceTypePackaging)
        {
            try
            {
                var query = new GetFlowIdQuery
                {
                    Consignee = consignee,
                    Consignor = consignor,
                    CurrentBranch = currentBranch,
                    DeliveryBranch = deliveryBranch,
                    ReturnCustomer = returnCustomer,
                    ServiceTypePackaging = serviceTypePackaging
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }



        [HttpGet("products")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetProducts([FromQuery] string? prefixText, [FromQuery] bool isLooseKitAllowed,
            [FromQuery] int? count)
        {
            try
            {
                var query = new SearchProductQuery
                {
                    Count = count ?? 10,
                    IsLooseKitAllowed = isLooseKitAllowed,
                    PrefixText = prefixText ?? ""
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("pincodes")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetPinCode([FromQuery] string deliveryBranchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deliveryBranchCode))
                {
                    return BadRequest("DeliveryBranchCode is required to fetch pincodes.");
                }

                var query = new GetPinCodeQuery { DeliveryBranchCode = deliveryBranchCode };
                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpGet("indents")]
        public async Task<ActionResult<List<DropdownItemDto>>> GetIndentNo([FromQuery] string pickupBranchCode, [FromQuery] string destinationBranchCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pickupBranchCode) || string.IsNullOrWhiteSpace(destinationBranchCode))
                {
                    return BadRequest("PickupBranchCode and DestinationBranchCode are required.");
                }

                var query = new GetIndentNoQuery
                {
                    PickupBranchCode = pickupBranchCode,
                    DestinationBranchCode = destinationBranchCode
                };

                var response = await _mediator.Send(query);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveDocket([FromBody] SaveDocketCommand command)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(command.DocketNo))
                {
                    return BadRequest(new { Message = "Docket number is missing." });
                }

                var response = await _mediator.Send(command);

                if (!response.IsSuccess)
                {
                    return BadRequest(response);
                }

                return StatusCode(201, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }
    }
}
