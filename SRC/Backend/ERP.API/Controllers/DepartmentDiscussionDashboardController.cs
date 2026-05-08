using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/dashboard/department-discussion")]
    public class DepartmentDiscussionDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepartmentDiscussionDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            return Ok(await _mediator.Send(
                new GetDepartmentDashboardQuery()
            ));
        }

        [HttpGet("{dept}")]
        public async Task<IActionResult> GetDetails(string dept)
        {
            return Ok(await _mediator.Send(
                new GetDepartmentDiscussionDetailsQuery(dept)
            ));
        }
    }
}
