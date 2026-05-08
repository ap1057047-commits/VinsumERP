using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Commands;
using ERP.Application.Handlers;
using System.Security.Claims;
using System.Threading.Tasks;

using ERP.Application.Queries; // Add this

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/HRMS/Labour")]
    [Tags("HRMS")]
    public class LabourController : ControllerBase
    {
        private readonly CreateLabourCommandHandler _createLabourHandler;
        private readonly UpdateLabourCommandHandler _updateLabourHandler;
        private readonly GetLabourListQueryHandler _getLabourListHandler;
        private readonly GetLabourTypesQueryHandler _getLabourTypesHandler;

        public LabourController(
            CreateLabourCommandHandler createLabourHandler,
            UpdateLabourCommandHandler updateLabourHandler,
            GetLabourListQueryHandler getLabourListHandler,
            GetLabourTypesQueryHandler getLabourTypesHandler)
        {
            _createLabourHandler = createLabourHandler;
            _updateLabourHandler = updateLabourHandler;
            _getLabourListHandler = getLabourListHandler;
            _getLabourTypesHandler = getLabourTypesHandler;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetLabourList([FromQuery] int divCode = 1)
        {
            var query = new GetLabourListQuery { DivCode = divCode };
            var result = await _getLabourListHandler.Handle(query);
            return Ok(result);
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetLabourTypes()
        {
            var result = await _getLabourTypesHandler.Handle();
            return Ok(new { data = result });
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateLabour([FromBody] HrmLabourMastDto request)
        {
            // Use UserCode from claims if available
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "SYSTEM";
            
            var command = new CreateLabourCommand
            {
                LabourDto = request,
                UserCode = userCode
            };

            var result = await _createLabourHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateLabour([FromBody] HrmLabourMastDto request)
        {
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "SYSTEM";

            var command = new UpdateLabourCommand
            {
                LabourDto = request,
                UserCode = userCode
            };

            var result = await _updateLabourHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
