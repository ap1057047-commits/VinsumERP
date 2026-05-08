using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetCustomersByBranchQueryHandler : IRequestHandler<GetCustomersByBranchQuery, List<CustomerDto>>
    {
        private readonly ERPContext _context;

        public GetCustomersByBranchQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> Handle(GetCustomersByBranchQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT CAST(CUSTOMER_CODE AS VARCHAR) + ' > ' + CUSTOMER_NAME AS TEXT,
                              CUSTOMER_CODE AS VAL 
                       FROM CUSTOMER 
                       WHERE ISNULL(CONTROLLING_BRANCH, BRANCH) = @Branch 
                       AND ISNULL(ISACTIVE, 'N') = 'Y'  
                       AND CUSTOMER_NAME NOT LIKE 'Vinsum%'
                       ORDER BY TEXT";

            var customers = new List<CustomerDto>();
            var parameter = new SqlParameter("@Branch", request.Branch);

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.Add(parameter);
                await _context.Database.OpenConnectionAsync(cancellationToken);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        customers.Add(new CustomerDto
                        {
                            Text = reader["TEXT"].ToString() ?? string.Empty,
                            Value = reader["VAL"].ToString() ?? string.Empty
                        });
                    }
                }
            }

            return customers;
        }
    }
}