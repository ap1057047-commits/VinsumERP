using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetInvoicesByDwbHandler :
    IRequestHandler<GetInvoicesByDwbQuery, List<DropdownDto>>
    {
        private readonly ERPContext _db;
        public GetInvoicesByDwbHandler(ERPContext db) => _db = db;

        public async Task<List<DropdownDto>> Handle(
            GetInvoicesByDwbQuery request, CancellationToken ct)
        {
            string sql = @$"
            SELECT InvoiceNo TEXT, InvoiceNo VAL
            FROM DWBItemDetails
            WHERE DWBNO = '{request.DwbNo}'";

            return await _db.Database
                .SqlQueryRaw<DropdownDto>(sql)
                .ToListAsync(ct);
        }
    }
}
