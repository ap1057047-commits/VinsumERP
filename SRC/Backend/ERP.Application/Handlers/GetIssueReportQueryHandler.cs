using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetIssueReportQueryHandler : IRequestHandler<GetIssueReportQuery, List<IssueReportDto>>
    {
        private readonly ERPContext _dbContext;

        public GetIssueReportQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<IssueReportDto>> Handle(GetIssueReportQuery request, CancellationToken cancellationToken)
        {
            string strQuery = @"
            SELECT 
                A.REQUEST_NO AS RequestNo,
                A.FROM_CUSTOMER AS FromCustomer,
                CNOR.CUSTOMER_NAME AS FromCustName,
                A.TO_CUSTOMER AS ToCustomer,
                CNEE.CUSTOMER_NAME AS ToCustName,
                format(A.ON_DATE,'dd-MMM-yyy') AS Date,
                A.REFERENCE_NO AS ReferenceNo,
                B.QTY AS Qty,
                B.PART_NAME AS PartName,
                B.FLOW_ID AS FlowId,
                C.RPE_KIT_ID AS RpeKitId
            FROM 
                ISSUE_REQUEST_HEADER A
                JOIN ISSUE_REQUEST_DETAIL B ON (A.REQUEST_NO=B.REQUEST_NO) 
                JOIN CUSTOMER CNOR ON (A.FROM_CUSTOMER=CNOR.CUSTOMER_CODE)
                JOIN CUSTOMER CNEE ON (A.TO_CUSTOMER=CNEE.CUSTOMER_CODE)
                join RPE_FLOW_MASTER C ON (B.Flow_Id=C.FLOW_ID OR B.Flow_Id LIKE '%'+CAST(C.FLOW_SYSTEM_ID AS VARCHAR)+LEFT('0'+CAST(C.FLOW_SYSTEM_PART_ID AS VARCHAR),2)+'%') 
            WHERE 
                A.On_Date BETWEEN @FromDate AND @ToDate";

            var parameters = new[]
            {
                new SqlParameter("@FromDate", request.FromDate),
                new SqlParameter("@ToDate", request.ToDate)
            };

            return await _dbContext.Database
                .SqlQueryRaw<IssueReportDto>(strQuery, parameters)
                .ToListAsync(cancellationToken);
        }
    }
}
