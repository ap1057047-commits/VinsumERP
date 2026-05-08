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
    public class GetWaterBillExpenseDataQueryHandler : IRequestHandler<GetWaterBillExpenseDataQuery, List<WaterBillExpenseDataDto>>
    {
        private readonly ERPContext _context;
        private readonly QueryExecutor _queryExecutor;
        private readonly IConfiguration _configuration;


        public GetWaterBillExpenseDataQueryHandler(ERPContext context, QueryExecutor queryExecutor, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _queryExecutor = new QueryExecutor(connectionString!);
        }

        public async Task<List<WaterBillExpenseDataDto>> Handle(GetWaterBillExpenseDataQuery request, CancellationToken cancellationToken)
        {
            var parameters = new[]
            {
                new SqlParameter("@ACTION", SqlDbType.VarChar) { Value = "getWaterBillExpenseData" }
            };

            return await _queryExecutor.ExecuteStoredProcedureAsync<WaterBillExpenseDataDto>(
                "uspAdminModuleGetData",
                parameters,
                cancellationToken);
        }
    }
}