using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/hrms")]
    public class HRMSAnnouncementController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HRMSAnnouncementController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("announcements")]
        public async Task<IActionResult> GetAnnouncements()
        {
            var data = await _mediator.Send(new GetAnnouncementsQuery());

            return Ok(new
            {
                success = true,
                data
            });
        }
    }
}
