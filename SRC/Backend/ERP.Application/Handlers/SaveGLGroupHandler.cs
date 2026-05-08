using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SaveGLGroupHandler : IRequestHandler<SaveGLGroupCommand>
    {
        private readonly ERPContext _context;

        public SaveGLGroupHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task Handle(
            SaveGLGroupCommand request,
            CancellationToken ct)
        {
            string sql;

            if (!request.IsUpdate)
            {
                sql = """
                INSERT INTO FIN_GL_ACCOUNT_GROUPS
                (GL_NATURE, SCHEDULE_CODE, GL_GROUP_CODE, GL_GROUP_DESC, STATUS, ENTRY_BY, ENTRY_DATE)
                VALUES
                (@nature, @schedule, @code, @desc, @status, @user, GETDATE())
            """;
            }
            else
            {
                sql = """
                UPDATE FIN_GL_ACCOUNT_GROUPS
                SET GL_GROUP_DESC = @desc,
                    STATUS = @status,
                    UPDATE_BY = @user,
                    UPDATE_DATE = GETDATE()
                WHERE GL_NATURE = @nature
                  AND SCHEDULE_CODE = @schedule
                  AND GL_GROUP_CODE = @code
            """;
            }

            await _context.Database.ExecuteSqlRawAsync(sql,
                new SqlParameter("@nature", request.Nature),
                new SqlParameter("@schedule", request.Schedule),
                new SqlParameter("@code", request.GroupCode),
                new SqlParameter("@desc", request.GroupDesc),
                new SqlParameter("@status", request.Status),
                new SqlParameter("@user", request.UserCode));
        }
    }
}
