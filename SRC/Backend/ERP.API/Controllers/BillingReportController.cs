using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingReportController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BillingReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("SearchCustomers")]
        public async Task<IActionResult> SearchCustomers(string q)
        {
            try
            {
                var query = new BillingSearchCustomersQuery { SearchTerm = q };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("SearchBranch")]
        public async Task<IActionResult> SearchBranch(string q)
        {
            try
            {
                var query = new SearchBranchQuery { SearchTerm = q };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("GetReport")]
        public async Task<IActionResult> GetReport([FromBody] BillingReportRequest req)
        {
            try
            {
                if (req == null) return BadRequest(new { error = "Invalid request" });
                if (string.IsNullOrEmpty(req.FromDate) || string.IsNullOrEmpty(req.ToDate))
                    return BadRequest(new { error = "FromDate and ToDate required" });

                var query = new GetBillingReportQuery
                {
                    FromDate = req.FromDate,
                    ToDate = req.ToDate,
                    Type = req.Type,
                    SearchText = req.SearchText
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("GetCooperBillDetail")]
        public async Task<IActionResult> GetCooperBillDetail([FromBody] CooperRequest req)
        {
            try
            {
                if (req == null || req.InvoiceNumbers == null || req.InvoiceNumbers.Length == 0)
                    return BadRequest(new { error = "InvoiceNumbers required" });

                var query = new GetCooperBillDetailQuery
                {
                    InvoiceNumbers = req.InvoiceNumbers
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
