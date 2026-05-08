using ERP.Application.Commands;
using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    [ApiController]
    [Route("api/invoice")]
    public class InvoiceUploadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoiceUploadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("invoices/{dwbNo}")]
        public async Task<IActionResult> Invoices(string dwbNo)
            => Ok(await _mediator.Send(new GetInvoicesByDwbQuery(dwbNo)));

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
            [FromForm] UploadInvoiceCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpGet("view")]
        public async Task<IActionResult> View(
            string dwbNo, string invoiceNo)
            => Ok(await _mediator.Send(
                new ViewInvoiceQuery(dwbNo, invoiceNo)));

        [HttpGet("download")]
        public async Task<IActionResult> Download(string dwbNo, string invoiceNo)
        {
            var bytes = await _mediator.Send(
                new DownloadInvoiceQuery(dwbNo, invoiceNo));

            if (bytes == null || bytes.Length == 0)
            {
                return NotFound(new
                {
                    message = "Invoice not found or file missing"
                });
            }

            return File(bytes, "application/pdf",
                $"{dwbNo}_{invoiceNo}.pdf");
        }
    }
}
