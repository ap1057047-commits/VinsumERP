using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Queries;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetTransferFlowsQueryHandler : IRequestHandler<GetTransferFlowsQuery, IEnumerable<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        private const string RawSql = @"
            SELECT 
                CAST(PART_NAME AS VARCHAR)+' > '+SUBSTRING(FLOW_ID, (P4.POS)+1,100) AS [Text],
                FLOW_ID AS [Value]
            FROM RPE_FLOW_MASTER
            CROSS APPLY (SELECT (CHARINDEX('/', FLOW_ID))) AS P1(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P1.POS + 1))) AS P2(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P2.POS + 1))) AS P3(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P3.POS + 1))) AS P4(POS)
            WHERE FROM_CUSTOMER = @FromCustomerCode AND TO_CUSTOMER = @ToCustomerCode";

        public GetTransferFlowsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DropdownItemDto>> Handle(
            GetTransferFlowsQuery request,
            CancellationToken cancellationToken)
        {
            var fromCustomerParam = new SqlParameter("@FromCustomerCode", request.FromCustomerCode);
            var toCustomerParam = new SqlParameter("@ToCustomerCode", request.ToCustomerCode);

            var results = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(RawSql, fromCustomerParam, toCustomerParam)
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}