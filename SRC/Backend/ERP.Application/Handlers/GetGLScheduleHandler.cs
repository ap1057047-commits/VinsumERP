using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetGLScheduleHandler : IRequestHandler<GetGLScheduleQuery, List<DropdownOptionDto>>
    {
        private readonly ERPContext _context;

        public GetGLScheduleHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownOptionDto>> Handle(GetGLScheduleQuery request, CancellationToken ct)
        {
            var sql = """
            SELECT CAST(SCHEDULE_CODE AS VARCHAR(10)) AS Value,
                   SCHEDULE_DESC AS Label
            FROM FIN_GL_ACCOUNT_SCHEDULES
            WHERE GL_NATURE = @nature
        """;

            return await _context.Database
                .SqlQueryRaw<DropdownOptionDto>(sql,
                    new SqlParameter("@nature", request.Nature))
                .ToListAsync(ct);
        }
    }
}
