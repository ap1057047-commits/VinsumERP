using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetModesForStockQueryHandler : IRequestHandler<GetModesForStockQuery, List<ModeOption>>
    {
        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public GetModesForStockQueryHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<ModeOption>> Handle(GetModesForStockQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
                SELECT Code AS Value, Product_Name AS Label 
                FROM Service_mode WITH (NOLOCK)
                WHERE IsActive='Y' 
                ORDER BY Product_Name";

            var modes = await _context.Database
                .SqlQueryRaw<ModeOption>(sql)
                .ToListAsync(cancellationToken);

            return modes;
        }
    }
}