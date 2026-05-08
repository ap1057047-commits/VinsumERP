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
    public class GetLastMonthAmountQueryHandler : IRequestHandler<GetLastMonthAmountQuery, LastMonthAmountDto>
    {
        private readonly ERPContext _context;
        private readonly QueryExecutor _queryExecutor;
        private readonly IConfiguration _configuration;

        public GetLastMonthAmountQueryHandler(ERPContext context, QueryExecutor queryExecutor, IConfiguration configuration )
        {
            _context = context;
            _configuration = configuration;
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _queryExecutor = new QueryExecutor(connectionString);
        }

        public async Task<LastMonthAmountDto> Handle(GetLastMonthAmountQuery request, CancellationToken cancellationToken)
        {
            var parameters = new[]
            {
                new SqlParameter("@ACTION", SqlDbType.VarChar) { Value = "getPreviousMonthAmountWater" },
                new SqlParameter("@Branch_Code", SqlDbType.VarChar) { Value = request.BranchCode },
                new SqlParameter("@CurrentBillingMonth", SqlDbType.DateTime) { Value = request.CurrentBillingMonth }
            };

            var result = await _queryExecutor.ExecuteStoredProcedureAsync<LastMonthAmountDto>(
                "uspAdminModuleGetData",
                parameters,
                cancellationToken);

            return result.FirstOrDefault() ?? new LastMonthAmountDto { Amount = 0.00m };
        }
    }
}