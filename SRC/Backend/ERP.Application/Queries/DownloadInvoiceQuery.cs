using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record DownloadInvoiceQuery(string DwbNo, string InvoiceNo)
    : IRequest<byte[]>;
}
