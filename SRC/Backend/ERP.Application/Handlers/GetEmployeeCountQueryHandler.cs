using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetEmployeeCountQueryHandler : IRequestHandler<GetEmployeeCountQuery, EmployeeCountDto>
    {
        private readonly ERPContext _context;
        private readonly QueryExecutor _queryExecutor;
        private readonly IConfiguration _configuration;

        public GetEmployeeCountQueryHandler(ERPContext context, QueryExecutor queryExecutor, IConfiguration configuration)
        {
            _context = context;
             _configuration = configuration;

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _queryExecutor = new QueryExecutor(connectionString);
        }

        public async Task<EmployeeCountDto> Handle(GetEmployeeCountQuery request, CancellationToken cancellationToken)
        {
            var parameters = new[]
            {
                new SqlParameter("@ACTION", SqlDbType.VarChar) { Value = "getEmployeeCount" },
                new SqlParameter("@Branch_Code", SqlDbType.VarChar) { Value = request.BranchCode }
            };

            var result = await _queryExecutor.ExecuteStoredProcedureAsync<EmployeeCountDto>(
                "uspAdminModuleGetData",
                parameters,
                cancellationToken);

            return result.FirstOrDefault();
        }
    }
}