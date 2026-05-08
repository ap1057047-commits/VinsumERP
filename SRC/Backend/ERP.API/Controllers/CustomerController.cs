using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Searches for cutomer with the GST number.
        /// </summary>
        /// <param name="gstNumber">Customer's GST number</param>
        [HttpGet("gst/{gstNumber}")]
        public async Task<IActionResult> GetCustomerByGst(string gstNumber)
        {
            try
            {
                var query = new GetCustomerGSTQuery
                {
                    SearchQuery = gstNumber
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Searches for einvoices with the GST number.
        /// </summary>
        /// <param name="gstNumber">Customer's GST number</param>
        [HttpGet("e-invoice/{gstNumber}")]
        public async Task<IActionResult> GetCustomerEinvoiceByGst(string gstNumber)
        {
            try
            {
                var query = new GetCustomerEinvoiceGSTQuery
                {
                    SearchQuery = gstNumber
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Update pincode in customer einvoice by gst number
        /// </summary>
        [HttpPost("e-invoice/pincode")]
        public async Task<IActionResult> Initialize([FromBody] UpdateEinvoicePinCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Executes the dynamic Customer Booking Review report based on three date parameters.
        /// </summary>
        /// <param name="query">The date range parameters for the report.</param>
        /// <returns>A list of dictionaries representing the dynamic report data.</returns>
        [HttpGet("booking-analysis")]
        public async Task<IActionResult> GetCustomerBookingReview([FromQuery] GetCustomerBookingReviewQuery query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query.EffectiveDate))
                {
                    return BadRequest("Validation: Please Select Effective Date!");
                }
                if (string.IsNullOrWhiteSpace(query.FromDate))
                {
                    return BadRequest("Validation: Please Select From Date Required!");
                }
                if (string.IsNullOrWhiteSpace(query.ToDate))
                {
                    return BadRequest("Validation: Please Select To date Required!");
                }

                var result = await _mediator.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Fetches the list of active customers (by PAN) for a dropdown.
        /// This replaces the data loading logic in the legacy Page_Load event.
        /// </summary>
        /// <returns>A list of objects with 'Text' and 'Value' properties for dropdown filling.</returns>
        [HttpGet("pan")]
        public async Task<IActionResult> GetCustomersForDropdown([FromQuery] GetCustomersPanQuery query)
        {
            try
            {
                //var query = new GetCustomersPanQuery();
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}