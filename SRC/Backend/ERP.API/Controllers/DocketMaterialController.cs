using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocketMaterialController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocketMaterialController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("materials")]
        public async Task<IActionResult> GetMaterials()
        {
            var materials = await _mediator.Send(new GetDocketMaterialsQuery());
            return Ok(materials);
        }

        [HttpGet("bill/{billNo}")]
        public async Task<IActionResult> GetBillMaterial(string billNo)
        {
            var billDetails = await _mediator.Send(new GetDocketMaterialByBillQuery(billNo));
            if (billDetails == null)
            {
                return NotFound(new { message = "Bill number not found." });
            }

            return Ok(billDetails);
        }

        [HttpPut("update-material")]
        public async Task<IActionResult> UpdateMaterial([FromBody] UpdateMaterialRequestDto data)
        {
            var result = await _mediator.Send(new UpdateDocketMaterialCommand(data.BillNo, data.MaterialCode, User.Identity?.Name ?? "SYSTEM"));
            if (!result.Success)
            {
                return BadRequest(new { message = result.Message, success = false });
            }

            return Ok(new { message = result.Message, success = true });
        }
    }

    public class UpdateMaterialRequestDto
    {
        public string BillNo { get; set; }
        public string MaterialCode { get; set; }
    }
}