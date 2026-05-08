using System.Globalization;
using System.Linq;
using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocketDeleteOprController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocketDeleteOprController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("docket/{docketNo}")]
    public async Task<IActionResult> GetDocketForDelete(string docketNo)
    {
        var result = await _mediator.Send(new GetDocketForDeleteQuery(docketNo));

        if (result is null)
        {
            return NotFound(new { message = $"Docket {docketNo} not found." });
        }

        var response = new
        {
            docketNo = result.DocketNo,
            docketDate = result.DocketDate?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),
            from = result.Origin,
            to = result.Destination,
            mode = result.Mode,
            basis = result.Basis,
            billCustomer = result.BillCustomer,
            deliveryCustomer = result.DeliveryCustomer,
            totalPcs = result.TotalPcs,
            chargeWeight = result.ChargeWeight,
            deliveryTime = result.DeliveryTime?.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture),
            isDeleted = result.IsDeleted,
            message = result.IsDeleted ? "Docket is already deleted." : null,
            invoiceDetails = result.InvoiceDetails.Select(i => new
            {
                invoiceNo = i.InvoiceNo,
                date = i.InvoiceDate?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),
                value = i.Value,
                consignorPartNo = i.ConsignorPartNo,
                consigneePartNo = i.ConsigneePartNo,
                itemSkuId = i.ItemSkuId,
                itemQty = i.ItemQty,
                palletId = i.PalletId,
                palletQty = i.PalletQty,
                palletType = i.PalletType
            }).ToList()
        };
        
        return Ok(response);
    }

    [HttpDelete("docket/{docketNo}")]
    public async Task<IActionResult> DeleteDocket(string docketNo, [FromQuery] string? reason = null)
    {
        var deletedBy = User.Identity?.Name ?? "SYSTEM";
        var command = new DeleteDocketCommand(docketNo, deletedBy, reason);

        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new { success = true, message = result.Message });
    }
}