using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetKitDetailsQueryHandler : IRequestHandler<GetKitDetailsQuery, IEnumerable<KitDetailDto>>
    {
        private readonly ERPContext _context;

        private const string RawSql = @"
            SELECT DISTINCT 
                B.KIT_TYPE [KitType],
                C.RPE_TYPE [RpeType],
                B.QTY AS [Qty],
                CAST(C.OUTER_LENGTH AS VARCHAR)+' * '+CAST(C.OUTER_BREADTH AS VARCHAR)+' * '+CAST(C.OUTER_HEIGHT AS VARCHAR) AS [LBH]
            FROM RPE_FLOW_MASTER A 
            JOIN RPE_KIT_MASTER B ON (A.RPE_KIT_ID=B.KIT_SYSTEM_ID AND A.DIVISION='VINSUM')
            JOIN RPE_ID_MASTER C ON (B.RPE_SYSTEM_ID=C.RPE_SYSTEM_ID)
            WHERE A.FLOW_ID= @FlowId";

        public GetKitDetailsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<KitDetailDto>> Handle(
            GetKitDetailsQuery request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.FlowId))
            {
                return Enumerable.Empty<KitDetailDto>();
            }

            string decodedFlowId = WebUtility.UrlDecode(request.FlowId);
            var flowIdParam = new SqlParameter("@FlowId", decodedFlowId);

            var results = await _context.Database
                .SqlQueryRaw<KitDetailDto>(RawSql, flowIdParam)
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}