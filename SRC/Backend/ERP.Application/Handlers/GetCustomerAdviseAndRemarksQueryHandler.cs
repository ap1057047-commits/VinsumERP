using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetCustomerAdviseAndRemarksQueryHandler : IRequestHandler<GetCustomerAdviseAndRemarksQuery, List<CustomerAdviseRemarksDto>>
    {
        private readonly ERPContext _context;

        public GetCustomerAdviseAndRemarksQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerAdviseRemarksDto>> Handle(GetCustomerAdviseAndRemarksQuery request, CancellationToken cancellationToken)
        {
            var sql = "EXEC Sp_CustomerAdviceRemarks @Branch, @Customer";

            var parameters = new[]
            {
                new SqlParameter("@Branch", request.Branch ?? string.Empty),
                new SqlParameter("@Customer", request.Customer ?? string.Empty)
            };

            var results = new List<CustomerAdviseRemarksDto>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.AddRange(parameters);
                await _context.Database.OpenConnectionAsync(cancellationToken);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        results.Add(new CustomerAdviseRemarksDto
                        {
                            Zone = reader["ZONE"]?.ToString() ?? string.Empty,
                            BranchCode = reader["BRANCH_CODE"]?.ToString() ?? string.Empty,
                            CustomerCode = reader["CUSTOMER_CODE"]?.ToString() ?? string.Empty,
                            CustomerName = reader["CUSTOMER_NAME"]?.ToString() ?? string.Empty,
                            AdviceAmount = reader["ADVICE_AMT"] != DBNull.Value
                                ? Convert.ToDecimal(reader["ADVICE_AMT"])
                                : null,
                            OutstandingRemarks = reader["OUTSTANDING_REMARKS"]?.ToString() ?? string.Empty,
                            CollectionRemarks = reader["COLLECTION_REMARKS"]?.ToString() ?? string.Empty,
                            UnsubmittedRemarks = reader["UNSUBMITTED_REMARKS"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }

            return results;
        }
    }

}