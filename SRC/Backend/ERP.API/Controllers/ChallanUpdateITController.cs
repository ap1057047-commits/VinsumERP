using System;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChallanUpdateITController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChallanUpdateITController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("challan/{challanNo}")]
    public async Task<IActionResult> GetChallanForUpdate(string challanNo)
    {
        var challan = await _mediator.Send(new GetChallanForUpdateQuery(challanNo));
        if (challan == null)
        {
            return NotFound(new { message = $"Challan {challanNo} not found." });
        }

        return Ok(challan);
    }

    [HttpGet("branches")]
    public async Task<IActionResult> GetBranches([FromQuery] string? tcsNo, [FromQuery] string? fromBranch)
    {
        var branches = await _mediator.Send(new GetChallanUpdateBranchesQuery(tcsNo, fromBranch));
        return Ok(branches);
    }

    [HttpGet("vehicles")]
    public async Task<IActionResult> SearchVehicles([FromQuery] string searchTerm)
    {
        var vehicles = await _mediator.Send(new SearchChallanUpdateVehiclesQuery(searchTerm));
        return Ok(vehicles);
    }

    [HttpPut("challan/{challanNo}")]
    public async Task<IActionResult> UpdateChallan(string challanNo, [FromBody] UpdateChallanRequest request)
    {
        if (request == null)
        {
            return BadRequest(new { message = "Request body is required." });
        }

        var routeChallan = challanNo?.Trim();
        var payloadChallan = request.ChallanNo?.Trim();
        var effectiveChallanNo = !string.IsNullOrWhiteSpace(routeChallan)
            ? routeChallan!
            : payloadChallan ?? string.Empty;

        if (string.IsNullOrWhiteSpace(effectiveChallanNo))
        {
            return BadRequest(new { message = "Challan number is required." });
        }

        if (!TryParseLong(request.Packages, out var packages, out var packagesError))
        {
            return BadRequest(new { message = packagesError });
        }

        if (!TryParseDecimal(request.Weight, out var weight, out var weightError))
        {
            return BadRequest(new { message = weightError });
        }

        var command = new UpdateChallanCommand(
            ChallanNo: effectiveChallanNo,
            ChallanDate: request.ChallanDate,
            FromBranch: request.FromBranch,
            ToBranch: request.ToBranch ?? string.Empty,
            ChallanType: request.ChallanType,
            Mode: request.Mode ?? string.Empty,
            VehicleNo: request.VehicleNo ?? string.Empty,
            TcsNo: request.TcsNo,
            Packages: packages,
            Weight: weight,
            Status: request.Status ?? string.Empty,
            ModifiedBy: User.Identity?.Name ?? "ERPAPI");

        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return NotFound(new { message = result.Message, success = false });
        }

        return Ok(new { message = result.Message, success = true });
    }

    private static bool TryParseLong(string? input, out long? value, out string? error)
    {
        value = null;
        error = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return true;
        }

        if (long.TryParse(input.Trim(), out var parsed))
        {
            value = parsed;
            return true;
        }

        error = "Packages must be a valid whole number.";
        return false;
    }

    private static bool TryParseDecimal(string? input, out decimal? value, out string? error)
    {
        value = null;
        error = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return true;
        }

        if (decimal.TryParse(input.Trim(), out var parsed))
        {
            value = parsed;
            return true;
        }

        error = "Weight must be a valid number.";
        return false;
    }
}

public class UpdateChallanRequest
{
    public string? ChallanNo { get; set; }
    public string? ChallanDate { get; set; }
    public string? FromBranch { get; set; }
    public string? ToBranch { get; set; }
    public string? ChallanType { get; set; }
    public string? Mode { get; set; }
    public string? VehicleNo { get; set; }
    public string? TcsNo { get; set; }
    public string? Packages { get; set; }
    public string? Weight { get; set; }
    public string? Status { get; set; }
}