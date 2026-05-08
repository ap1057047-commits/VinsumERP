using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetGLGroupGridHandler : IRequestHandler<GetGLGroupGridQuery, List<GLGroupGridDto>>
    {
        private readonly ERPContext _context;

        public GetGLGroupGridHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<GLGroupGridDto>> Handle(
            GetGLGroupGridQuery request,
            CancellationToken ct)
        {
            var sql = """
            SELECT A.GL_GROUP_CODE,
                   A.GL_GROUP_DESC,
                   A.SCHEDULE_CODE,
                   A.STATUS AS IsActive,
                   ISNULL(E.UserName, ISNULL(A.UPDATE_BY, A.ENTRY_BY)) AS Update_User,
                   ISNULL(A.UPDATE_DATE, A.ENTRY_DATE) AS Update_Date
            FROM FIN_GL_ACCOUNT_GROUPS A
            LEFT JOIN EmployeeMaster E
              ON ISNULL(A.UPDATE_BY, A.ENTRY_BY) = E.UserCode
            WHERE A.GL_NATURE = @nature
              AND A.SCHEDULE_CODE = @schedule
            ORDER BY A.GL_GROUP_CODE DESC
        """;

            return await _context.Database
                .SqlQueryRaw<GLGroupGridDto>(sql,
                    new SqlParameter("@nature", request.Nature),
                    new SqlParameter("@schedule", request.Schedule))
                .ToListAsync(ct);
        }
    }

}
