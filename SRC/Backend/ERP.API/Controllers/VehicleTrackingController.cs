using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleTrackingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VehicleTrackingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches(CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetVehicleTrackingBranchesQuery();
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("vehicles")]
        public async Task<IActionResult> GetVehicles([FromQuery] string prefix = "", CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetVehicleTrackingVehiclesQuery { Prefix = prefix };
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] VehicleTrackingSaveRequest model, CancellationToken cancellationToken = default)
        {
            try
            {
                if (model == null)
                    return BadRequest("payload required");

                var command = new SaveVehicleTrackingCommand
                {
                    TrackingId = model.TrackingId,
                    VehicleNo = model.VehicleNo,
                    VehicleType = model.VehicleType,
                    ContactNo = model.ContactNo,
                    WtCapacity = model.WtCapacity,
                    LoadWt = model.LoadWt,
                    WtSlip = model.WtSlip,
                    Origin = model.Origin,
                    Destination = model.Destination,
                    TargetTransit = model.TargetTransit,
                    DepartedOn = model.DepartedOn,
                    ArrivedOn = model.ArrivedOn,
                    TcsNo = model.TcsNo,
                    Remarks = model.Remarks,
                    CreatedBy = model.CreatedBy,
                    Detail = model.Detail
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("entry")]
        public async Task<IActionResult> GetEntry([FromQuery] string vehicleNo, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(vehicleNo))
                    return BadRequest("vehicleNo required");

                var query = new GetVehicleTrackingEntryQuery { VehicleNo = vehicleNo };
                var result = await _mediator.Send(query, cancellationToken);

                if (result.Header != null)
                    return Ok(new { header = result.Header, details = result.Details });
                else if (result.Suggestion != null)
                    return Ok(new { suggestion = result.Suggestion });
                else
                    return Ok(new { });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download([FromQuery] string trackingId, [FromQuery] string reachedAt, [FromQuery] string trackDate, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(trackingId))
                    return BadRequest("trackingId required");

                var query = new GetVehicleTrackingDownloadQuery
                {
                    TrackingId = trackingId,
                    ReachedAt = reachedAt,
                    TrackDate = trackDate
                };

                var result = await _mediator.Send(query, cancellationToken);

                if (result != null && result.FileBytes != null)
                    return File(result.FileBytes, "application/octet-stream", result.FileName);

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
