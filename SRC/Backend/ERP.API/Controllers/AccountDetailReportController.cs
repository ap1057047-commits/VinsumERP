using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ERP.Application.Queries;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountDetailReportController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountDetailReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("banks")]
        public async Task<IActionResult> GetBanks()
        {
            try
            {
                var query = new GetBanksQuery();
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("accounts")]
        public async Task<IActionResult> GetAccounts([FromQuery] string bankCode)
        {
            try
            {
                if (string.IsNullOrEmpty(bankCode)) return Ok(new string[0]);
                var query = new GetAccountsQuery { BankCode = bankCode };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("reportTypes")]
        public async Task<IActionResult> GetReportTypes([FromQuery] string bankCode)
        {
            try
            {
                var query = new GetReportTypesQuery { BankCode = bankCode };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("data")]
        public async Task<IActionResult> GetData([FromQuery] string date, [FromQuery] string bankAccount, [FromQuery] string reportType)
        {
            try
            {
                if (string.IsNullOrEmpty(date) || string.IsNullOrEmpty(bankAccount) || string.IsNullOrEmpty(reportType))
                    return BadRequest("date, bankAccount and reportType are required");

                var query = new GetAccountDetailDataQuery
                {
                    Date = date,
                    BankAccount = bankAccount,
                    ReportType = reportType
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}