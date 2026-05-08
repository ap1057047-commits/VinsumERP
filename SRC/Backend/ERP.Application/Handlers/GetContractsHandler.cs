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
    public class GetContractsHandler
    : IRequestHandler<GetContractsQuery, List<DropdownDto>>
    {
        private readonly ERPContext _db;

        public GetContractsHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<DropdownDto>> Handle(
            GetContractsQuery request,
            CancellationToken ct)
        {
            string sql = $@"
            SELECT CONTRACT_NO TEXT,
                   CONTRACT_NO +' > '+
                   FORMAT(VALID_FROM_DATE,'dd-MMM-yyyy') +' > '+
                   FORMAT(VALID_TO_DATE,'dd-MMM-yyyy') +' > '+
                   APPLICABLE VAL
            FROM CUSTOMER_CONTRACT_MASTER_NEW
            WHERE CUSTOMER_CODE='{request.CustomerCode}'";

            return await _db.Database
                .SqlQueryRaw<DropdownDto>(sql)
                .ToListAsync(ct);
        }
    }
}
