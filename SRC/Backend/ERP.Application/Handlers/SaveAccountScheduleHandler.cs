using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SaveAccountScheduleHandler : IRequestHandler<SaveAccountScheduleCommand, SaveResultDto>
    {
        private readonly ERPContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaveAccountScheduleHandler(ERPContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<SaveResultDto> Handle(SaveAccountScheduleCommand request, CancellationToken cancellationToken)
        {
            if (request?.Items == null)
            {
                throw new ArgumentException("No payload provided");
            }

            int inserted = 0, updated = 0;
            var providedUser = string.IsNullOrWhiteSpace(request.User) ? null : request.User;

            var conn = (SqlConnection)_context.Database.GetDbConnection();
            var wasOpen = conn.State == System.Data.ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var it in request.Items)
                        {
                            if (string.IsNullOrWhiteSpace(it.SCHEDULE_DESC) && string.IsNullOrWhiteSpace(it.SCHEDULE_CODE))
                                continue;

                            var effectiveUser = providedUser ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "SYSTEM";
                            var userMaxLen = 50;
                            var safeUser = effectiveUser != null && effectiveUser.Length > userMaxLen
                                ? effectiveUser.Substring(0, userMaxLen)
                                : effectiveUser;

                            if (!string.IsNullOrWhiteSpace(it.SCHEDULE_CODE))
                            {
                                var cmd = new SqlCommand(@"UPDATE FIN_GL_ACCOUNT_SCHEDULES SET SCHEDULE_DESC=@desc, STATUS=@status, UPDATE_BY=@user, UPDATE_DATE=GETDATE() WHERE SCHEDULE_CODE=@code AND GL_NATURE=@nature", conn, tran);
                                cmd.Parameters.AddWithValue("@desc", (object)it.SCHEDULE_DESC ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@status", (object)it.STATUS ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@user", safeUser ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@code", it.SCHEDULE_CODE);
                                cmd.Parameters.AddWithValue("@nature", it.GL_NATURE);
                                var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
                                if (rows > 0) updated++;
                            }
                            else
                            {
                                var cmd = new SqlCommand(@"INSERT INTO FIN_GL_ACCOUNT_SCHEDULES (GL_NATURE,SCHEDULE_CODE,SCHEDULE_DESC,STATUS,ENTRY_BY,ENTRY_DATE) VALUES (@nature,@code,@desc,@status,@entryBy,GETDATE())", conn, tran);
                                // Need a code - try to use DB function to generate one
                                var codeCmd = new SqlCommand("SELECT dbo.[GetScheduleCode](@nature)", conn, tran);
                                codeCmd.Parameters.AddWithValue("@nature", it.GL_NATURE);
                                var newCode = (await codeCmd.ExecuteScalarAsync(cancellationToken))?.ToString();
                                cmd.Parameters.AddWithValue("@nature", it.GL_NATURE);
                                cmd.Parameters.AddWithValue("@code", newCode ?? "");
                                cmd.Parameters.AddWithValue("@desc", (object)it.SCHEDULE_DESC ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@status", (object)it.STATUS ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@entryBy", safeUser ?? (object)DBNull.Value);
                                var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
                                if (rows > 0) inserted++;
                            }
                        }

                        await tran.CommitAsync(cancellationToken);
                        return new SaveResultDto { Inserted = inserted, Updated = updated };
                    }
                    catch (Exception)
                    {
                        try { await tran.RollbackAsync(cancellationToken); } catch { }
                        throw;
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == System.Data.ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }
        }
    }
}
