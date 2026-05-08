using System;
using System.Globalization;
using System.Linq;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillDispatchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillDispatchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            var branches = await _mediator.Send(new GetBillDispatchBranchesQuery());
            return Ok(branches);
        }

        [HttpGet("dispatch-details")]
        public async Task<IActionResult> GetDispatchDetails([FromQuery] string date, [FromQuery] string branch)
        {
            if (!DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsedDate))
            {
                return BadRequest(new { message = "Invalid dispatch date" });
            }

            if (string.IsNullOrWhiteSpace(branch))
            {
                return BadRequest(new { message = "Branch is required" });
            }

            var result = await _mediator.Send(new GetBillDispatchDetailsQuery(parsedDate, branch.Trim()));

            if (result is null)
            {
                return Ok(new
                {
                    date = parsedDate.ToString("dd-MMM-yyyy"),
                    branch = branch,
                    totalAmount = 0m,
                    billDispatchNo = string.Empty,
                    rows = Array.Empty<object>()
                });
            }

            var rows = result.Invoices.Select(invoice => new
            {
                invoiceNo = invoice.InvoiceNo,
                customerName = invoice.CustomerName,
                dispatchDate = invoice.DispatchDate?.ToString("dd-MMM-yyyy"),
                invoiceTaxes = invoice.InvoiceTaxes ?? 0m,
                totalAmount = invoice.TotalInvoiceAmount ?? 0m
            });

            return Ok(new
            {
                date = result.DispatchDate.ToString("dd-MMM-yyyy"),
                branch = result.DispatchBranch,
                totalAmount = result.TotalAmount,
                billDispatchNo = result.BillDispatchNo,
                rows
            });
        }

        [HttpPost("generate-dispatch-no")]
        public IActionResult GenerateDispatchNo([FromBody] object dispatchData)
        {
            return Ok(new
            {
                message = "Bill Dispatch No generated successfully",
                billDispatchNo = "BD202501150001",
                success = true
            });
        }

        [HttpGet("dispatch-by-no/{billDispatchNo}")]
        public async Task<IActionResult> GetDispatchByNo(string billDispatchNo)
        {
            var result = await _mediator.Send(new GetBillDispatchByNumberQuery(billDispatchNo));

            if (result is null)
            {
                return NotFound(new { message = "Bill dispatch not found" });
            }

            var invoices = result.Invoices.Select(invoice => new
            {
                invoiceNo = invoice.InvoiceNo,
                customerName = invoice.CustomerName,
                dispatchDate = invoice.DispatchDate?.ToString("dd-MMM-yyyy"),
                totalAmount = invoice.TotalInvoiceAmount ?? 0m,
                invoiceTaxes = invoice.InvoiceTaxes ?? 0m
            });

            return Ok(new
            {
                summary = new
                {
                    billDispatchNo = result.BillDispatchNo,
                    date = result.DispatchDate.ToString("dd-MMM-yyyy"),
                    branch = result.DispatchBranch,
                    totalAmount = result.TotalAmount
                },
                invoices
            });
        }
    }
}