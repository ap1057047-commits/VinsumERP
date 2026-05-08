using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public record UploadInvoiceCommand(
        string DwbNo,
        string InvoiceNo,
        string UserCode,
        IFormFile File
    ) : IRequest<string>;
}
