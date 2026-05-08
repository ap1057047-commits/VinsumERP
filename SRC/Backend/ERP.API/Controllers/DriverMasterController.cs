using Microsoft.AspNetCore.Mvc;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using MediatR;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DriverMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Vehicles")]
        public async Task<IActionResult> GetVehicles(CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetVehiclesQuery();
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("Foremen")]
        public async Task<IActionResult> GetForemen(CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetForemenQuery();
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetByDL")]
        public async Task<IActionResult> GetByDL(string dlNo, string dob, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetDriverByDLQuery { DLNo = dlNo, Dob = dob };
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                    return NotFound(new { message = "No record found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetDriverListQuery();
                var result = await _mediator.Send(query, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("FetchAndInsertDL")]
        public async Task<IActionResult> FetchAndInsertDL([FromBody] LicenseFetchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.DLNo))
                    return BadRequest(new { error = "DLNo required" });

                var command = new FetchAndInsertDLCommand
                {
                    DLNo = request.DLNo,
                    Dob = request.Dob
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result.ResponseData);
            }
            catch (HttpRequestException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] DriverMasterDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var branchCode = HttpContext?.Session?.GetString("Branch") ?? "";
                var userCode = HttpContext?.Session?.GetString("UserCode") ?? "";

                var command = new CreateDriverCommand
                {
                    DL_No = dto.DL_No,
                    DL_Issue_Date = dto.DL_Issue_Date,
                    DL_Valid_Upto = dto.DL_Valid_Upto,
                    Driver_Name = dto.Driver_Name,
                    Father_Name = dto.Father_Name,
                    Mobile_No = dto.Mobile_No,
                    Card_no = dto.Card_no,
                    Aadhar = dto.Aadhar,
                    Vehicle_no = dto.Vehicle_no,
                    Address = dto.Address,
                    Issue_Authority = dto.Issue_Authority,
                    Foreman_id = dto.Foreman_id,
                    Black_Listed = dto.Black_Listed,
                    Driver_Status = dto.Driver_Status,
                    DL_Doc_File = dto.DL_Doc_File,
                    BranchCode = branchCode,
                    UserCode = userCode
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] DriverMasterDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.DL_No))
                    return BadRequest(new { error = "DL_No required" });

                var command = new UpdateDriverCommand
                {
                    DL_No = dto.DL_No,
                    DL_Issue_Date = dto.DL_Issue_Date,
                    DL_Valid_Upto = dto.DL_Valid_Upto,
                    Driver_Name = dto.Driver_Name,
                    Father_Name = dto.Father_Name,
                    Mobile_No = dto.Mobile_No,
                    Card_no = dto.Card_no,
                    Aadhar = dto.Aadhar,
                    Vehicle_no = dto.Vehicle_no,
                    Address = dto.Address,
                    Issue_Authority = dto.Issue_Authority,
                    Foreman_id = dto.Foreman_id,
                    Black_Listed = dto.Black_Listed,
                    Driver_Status = dto.Driver_Status
                };

                var result = await _mediator.Send(command, cancellationToken);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Driver not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
