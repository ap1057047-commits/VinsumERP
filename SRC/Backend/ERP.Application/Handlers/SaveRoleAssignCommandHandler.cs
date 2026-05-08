using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SaveRoleAssignCommandHandler : IRequestHandler<SaveRoleAssignCommand, ApiResponseDto<object>>
    {
        private readonly ERPContext _context;

        public SaveRoleAssignCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<object>> Handle(SaveRoleAssignCommand request, CancellationToken cancellationToken)
        {
            using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                await _context.Database.ExecuteSqlRawAsync("""
                    INSERT INTO role_detail_History
                    SELECT role_id, emp_id, menu_id, access_status,
                           @userCode, GETDATE(), created_by, created_on
                    FROM role_detail
                    WHERE role_id = @roleId
                """,
                new SqlParameter("@roleId", request.RoleId),
                new SqlParameter("@userCode", request.UserCode));

                await _context.Database.ExecuteSqlRawAsync("""
                    DELETE FROM role_detail WHERE role_id = @roleId
                """, new SqlParameter("@roleId", request.RoleId));

                foreach (var menuId in request.MenuIds)
                {
                    await _context.Database.ExecuteSqlRawAsync("""
                        INSERT INTO role_detail
                        (role_id, emp_id, menu_id, access_status, created_by, created_on)
                        VALUES (@roleId, NULL, @menuId, 'ENABLE', @userCode, GETDATE())
                    """,
                    new SqlParameter("@roleId", request.RoleId),
                    new SqlParameter("@menuId", menuId),
                    new SqlParameter("@userCode", request.UserCode));
                }

                await tx.CommitAsync(cancellationToken);

                return new ApiResponseDto<object>
                {
                    Success = true,
                    Message = "Record Saved"
                };
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(cancellationToken);

                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return new ApiResponseDto<object>
                {
                    Success = false,
                    Message = msg + "\\nPlease Contact at IT Admin !"
                };
            }
        }
    }
}
