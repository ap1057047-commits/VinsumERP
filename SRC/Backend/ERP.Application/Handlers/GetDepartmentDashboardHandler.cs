using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetDepartmentDashboardHandler : IRequestHandler<GetDepartmentDashboardQuery, List<string>>
    {
        private readonly ERPContext _context;

        public GetDepartmentDashboardHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(
            GetDepartmentDashboardQuery request,
            CancellationToken cancellationToken)
        {
            var sql = @"
            SELECT DISTINCT Dept_code
            FROM DiscussionPoints
            WHERE Status = 'Y'
        ";

            return await _context.Database
                .SqlQueryRaw<string>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
