using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgreementRentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AgreementRentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetRentIds")]
        public async Task<IActionResult> GetRentIds(string branch)
        {
            try
            {
                var query = new GetRentIdsQuery { Branch = branch };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetBranches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var query = new GetAgreementBranchesQuery();
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetFinancialYears")]
        public async Task<IActionResult> GetFinancialYears()
        {
            try
            {
                var query = new GetFinancialYearsQuery();
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetBranchAddress")]
        public async Task<IActionResult> GetBranchAddress(string branch)
        {
            try
            {
                var query = new GetAgreementBranchAddressQuery { Branch = branch };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("SearchOwner")]
        public async Task<IActionResult> SearchOwner(string q, string branch)
        {
            try
            {
                var query = new SearchOwnerQuery { SearchTerm = q, Branch = branch };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetRentDetail")]
        public async Task<IActionResult> GetRentDetail(string rentId)
        {
            try
            {
                if (string.IsNullOrEmpty(rentId)) return BadRequest(new { error = "rentId required" });
                var query = new GetRentDetailQuery { RentId = rentId };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SaveRentRequest req)
        {
            try
            {
                // Basic validation
                if (req == null) return BadRequest(new { error = "Request body required" });
                if (string.IsNullOrWhiteSpace(req.FinancialYear)) return BadRequest(new { error = "FinancialYear required" });
                if (string.IsNullOrWhiteSpace(req.BranchCode)) return BadRequest(new { error = "BranchCode required" });
                if (string.IsNullOrWhiteSpace(req.FromDate)) return BadRequest(new { error = "FromDate required" });
                if (string.IsNullOrWhiteSpace(req.ToDate)) return BadRequest(new { error = "ToDate required" });

                var command = new SaveRentCommand
                {
                    RentAgreementId = req.RentAgreementId,
                    FinancialYear = req.FinancialYear,
                    BranchCode = req.BranchCode,
                    BranchAddress = req.BranchAddress,
                    Owner = req.Owner,
                    OwnerCode = req.OwnerCode,
                    OwnerName = req.OwnerName,
                    FromDate = req.FromDate,
                    ToDate = req.ToDate,
                    AgreementRentAmount = req.AgreementRentAmount,
                    AdvanceAmount = req.AdvanceAmount,
                    SecurityDepositAmount = req.SecurityDepositAmount,
                    Status = req.Status,
                    CreatedBy = req.CreatedBy,
                    RentType = req.RentType,
                    Area = req.Area
                };

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}