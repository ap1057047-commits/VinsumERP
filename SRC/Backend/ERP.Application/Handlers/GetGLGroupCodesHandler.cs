using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetGLGroupCodesHandler : IRequestHandler<GetGLGroupCodesQuery, GLGroupCodeResponse>
    {
        private readonly ERPContext _context;

        public GetGLGroupCodesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<GLGroupCodeResponse> Handle(
            GetGLGroupCodesQuery request,
            CancellationToken ct)
        {
            var nextCodeSql =
                "SELECT dbo.GetGroupCode(@nature, @schedule) AS Value";

            var nextCode = await _context.Database
                .SqlQueryRaw<string>(nextCodeSql,
                    new SqlParameter("@nature", request.Nature),
                    new SqlParameter("@schedule", request.Schedule))
                .FirstAsync(ct);

            var groupsSql = """
            SELECT CAST(GL_GROUP_CODE AS nvarchar(10)) AS Value,
                   GL_GROUP_DESC AS Label
            FROM FIN_GL_ACCOUNT_GROUPS
            WHERE GL_NATURE = @nature
              AND SCHEDULE_CODE = @schedule
            ORDER BY GL_GROUP_CODE
        """;

            var groups = await _context.Database
                .SqlQueryRaw<DropdownOptionDto>(groupsSql,
                    new SqlParameter("@nature", request.Nature),
                    new SqlParameter("@schedule", request.Schedule))
                .ToListAsync(ct);

            groups.Insert(0, new DropdownOptionDto
            {
                Label = nextCode,
                Value = "Add New Group"
            });

            return new GLGroupCodeResponse(nextCode, groups);
        }
    }
}
