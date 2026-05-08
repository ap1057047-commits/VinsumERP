using ERP.Application.Queries.BookingDetails;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/booking-details")]
    public class BookingDetailsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingDetailsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var result = await _mediator.Send(new GetBookingDetailsSummaryQuery());
            return Ok(result);
        }
    }
}
