using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetCustomerAdviseAndRemarksReportQueryHandler : IRequestHandler<GetCustomerAdviseAndRemarksReportQuery, List<CustomerAdviseRemarksReportDto>>
    {
        private readonly ERPContext _context;

        public GetCustomerAdviseAndRemarksReportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerAdviseRemarksReportDto>> Handle(GetCustomerAdviseAndRemarksReportQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT BM.NEW_ZONE AS ZONE,
                              A.CUSTOMER_CODE,
                              ISNULL(B.CONTROLLING_BRANCH, B.BRANCH) AS CUST_BRANCH, 
                              B.CUSTOMER_NAME,
                              A.ADVICE_AMT,
                              A.OUTSTANDING_REMARKS,
                              A.COLLECTION_REMARKS,
                              A.UNSUBMITTED_REMARKS,
                              C.UserName AS ENTRY_BY,
                              FORMAT(A.CREATED_DATE, 'dd-MMM-yyyy HH:mm') AS ENTRY_ON,
                              D.UserName AS MODIFY_BY,
                              FORMAT(A.MODIFY_DATE, 'dd-MMM-yyyy HH:mm') AS MODIFY_ON
                       FROM CUSTOMER_ADVICE_REMARKS A WITH(NOLOCK)
                       JOIN CUSTOMER B WITH(NOLOCK) ON A.CUSTOMER_CODE = B.CUSTOMER_CODE
                       LEFT JOIN BRANCH_MASTER BM WITH(NOLOCK) ON A.BRANCH_CODE = BM.BRANCH_CODE
                       LEFT JOIN EMPLOYEEMASTER C WITH(NOLOCK) ON A.CREATED_BY = C.EMPLID
                       LEFT JOIN EMPLOYEEMASTER D WITH(NOLOCK) ON A.MODIFY_BY = D.EMPLID";

            var results = new List<CustomerAdviseRemarksReportDto>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = sql;
                await _context.Database.OpenConnectionAsync(cancellationToken);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        results.Add(new CustomerAdviseRemarksReportDto
                        {
                            Zone = reader["ZONE"]?.ToString() ?? string.Empty,
                            CustomerCode = reader["CUSTOMER_CODE"]?.ToString() ?? string.Empty,
                            CustBranch = reader["CUST_BRANCH"]?.ToString() ?? string.Empty,
                            CustomerName = reader["CUSTOMER_NAME"]?.ToString() ?? string.Empty,
                            AdviceAmount = reader["ADVICE_AMT"] != DBNull.Value
                                ? Convert.ToDecimal(reader["ADVICE_AMT"])
                                : null,
                            OutstandingRemarks = reader["OUTSTANDING_REMARKS"]?.ToString() ?? string.Empty,
                            CollectionRemarks = reader["COLLECTION_REMARKS"]?.ToString() ?? string.Empty,
                            UnsubmittedRemarks = reader["UNSUBMITTED_REMARKS"]?.ToString() ?? string.Empty,
                            EntryBy = reader["ENTRY_BY"]?.ToString() ?? string.Empty,
                            EntryOn = reader["ENTRY_ON"]?.ToString() ?? string.Empty,
                            ModifyBy = reader["MODIFY_BY"]?.ToString() ?? string.Empty,
                            ModifyOn = reader["MODIFY_ON"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }

            return results;
        }
    }
}