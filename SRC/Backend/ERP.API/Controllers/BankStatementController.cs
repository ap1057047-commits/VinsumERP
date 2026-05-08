using System.Globalization;
using System.Linq;
using System.Text;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankStatementController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BankStatementController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("account-codes")]
        public async Task<IActionResult> GetAccountCodes([FromQuery] string? search)
        {
            var items = await _mediator.Send(new GetBankAccountCodesQuery(search));
            return Ok(items);
        }

        [HttpGet("account-numbers/{accountCode}")]
        public async Task<IActionResult> GetAccountNumbers(string accountCode)
        {
            if (string.IsNullOrWhiteSpace(accountCode))
            {
                return BadRequest(new { message = "Account code is required." });
            }

            var numbers = await _mediator.Send(new GetBankAccountNumbersQuery(accountCode));
            return Ok(numbers);
        }

        [HttpGet("statement")]
        public async Task<IActionResult> GetBankStatement(
            [FromQuery] string accountCode,
            [FromQuery] string accountNo,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            if (string.IsNullOrWhiteSpace(accountCode) || string.IsNullOrWhiteSpace(accountNo))
            {
                return BadRequest(new { message = "Account code and account number are required." });
            }

            if (toDate < fromDate)
            {
                return BadRequest(new { message = "To date must be greater than or equal to From date." });
            }

            var result = await _mediator.Send(new GetBankStatementQuery(accountCode, accountNo, fromDate, toDate));

            return Ok(new
            {
                openingBalance = result.OpeningBalance,
                closingBalance = result.ClosingBalance,
                rows = result.Rows
            });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportBankStatement(
            [FromQuery] string accountCode,
            [FromQuery] string accountNo,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            if (string.IsNullOrWhiteSpace(accountCode) || string.IsNullOrWhiteSpace(accountNo))
            {
                return BadRequest(new { message = "Account code and account number are required." });
            }

            if (toDate < fromDate)
            {
                return BadRequest(new { message = "To date must be greater than or equal to From date." });
            }

            var result = await _mediator.Send(new GetBankStatementQuery(accountCode, accountNo, fromDate, toDate));

            var csv = BuildCsv(result);
            var fileName = $"BankStatement_{accountCode}_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.csv";
            return File(Encoding.UTF8.GetBytes(csv), "application/vnd.ms-excel", fileName);
        }

        private static string BuildCsv(BankStatementResultDto result)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"Opening Balance,{result.OpeningBalance:0.00}");
            builder.AppendLine($"Closing Balance,{result.ClosingBalance:0.00}");
            builder.AppendLine();
            builder.AppendLine("Branch,Doc Date,Doc Type,Doc No,Cheque No,Cheque Date,Account Desc,Debit Amount,Credit Amount,Narration");

            foreach (var row in result.Rows)
            {
                builder.AppendLine(string.Join(',', new[]
                {
                    Escape(row.Branch),
                    row.DocDate?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
                    Escape(row.DocType),
                    Escape(row.DocNo),
                    Escape(row.ChequeNo),
                    row.ChequeDate?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
                    Escape(row.AccountDesc),
                    (row.DebitAmount ?? 0m).ToString("0.00", CultureInfo.InvariantCulture),
                    (row.CreditAmount ?? 0m).ToString("0.00", CultureInfo.InvariantCulture),
                    Escape(row.Narration)
                }));
            }

            return builder.ToString();
        }

        private static string Escape(string? input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            var needsQuotes = input.Contains(',') || input.Contains('"') || input.Contains('\n');
            var sanitized = input.Replace("\"", "\"\"");
            return needsQuotes ? $"\"{sanitized}\"" : sanitized;
        }
    }
}