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
    public class GetZoneQueryHandler : IRequestHandler<GetZoneQuery, ZoneDto>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;
        private readonly QueryExecutor _queryExecutor;

        public GetZoneQueryHandler(ERPContext context, IConfiguration configuration, QueryExecutor queryExecutor)
        {
            _context = context;
            _configuration = configuration;
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _queryExecutor = new QueryExecutor(connectionString!);
        }

        public async Task<ZoneDto> Handle(GetZoneQuery request, CancellationToken cancellationToken)
        {
            var parameters = new[]
            {
                new SqlParameter("@ACTION", SqlDbType.VarChar) { Value = "getZoneName" },
                new SqlParameter("@Branch_Code", SqlDbType.VarChar) { Value = request.BranchCode }
            };

            var result = await _queryExecutor.ExecuteStoredProcedureAsync<ZoneDto>(
                "uspAdminModuleGetData",
                parameters,
                cancellationToken);

            return result.FirstOrDefault();
        }
    }
}