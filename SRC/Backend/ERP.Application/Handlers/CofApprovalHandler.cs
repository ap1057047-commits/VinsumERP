using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetCofApprovalEntryHandler : IRequestHandler<GetCofApprovalEntryQuery, CofApprovalEntryResponse>
    {
        private readonly ERPContext _context;

        public GetCofApprovalEntryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CofApprovalEntryResponse> Handle(GetCofApprovalEntryQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var response = new CofApprovalEntryResponse();

                // Get header with approval level check
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"SELECT TOP 1 A.*, CASE WHEN B.APPROVAL_LEVEL='L1' THEN 'L1' WHEN B.APPROVAL_LEVEL='L2' THEN 'L2' ELSE '' END AS LEVEL
                                      FROM Cof_Entry A
                                      JOIN CM_APPROVAL B ON (A.BRANCH=B.BRANCH_CODE AND B.TYPE='COF' AND B.ISACTIVE='Y' AND B.USER_CODE=@user AND B.APPROVAL_LEVEL IN ('L1','L2'))
                                      WHERE ((A.STATUS='P' AND B.APPROVAL_LEVEL='L1') OR (A.STATUS='A' AND B.APPROVAL_LEVEL='L2'))
                                      AND A.COF_NO = @cof";

                    cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            var header = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                header[reader.GetName(i)] = reader.GetValue(i);
                            }
                            response.Header = header;
                        }
                    }
                }

                // Get lines
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Cof_lines WHERE Cof_No = @cof AND status IN ('P','A')";
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));

                    var lines = new List<Dictionary<string, object>>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var line = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                line[reader.GetName(i)] = reader.GetValue(i);
                            }
                            lines.Add(line);
                        }
                    }
                    response.Lines = lines;
                }

                return response;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class ApproveCofHandler : IRequestHandler<ApproveCofCommand, CofApprovalResponse>
    {
        private readonly ERPContext _context;

        public ApproveCofHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CofApprovalResponse> Handle(ApproveCofCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                // Get user's approval level
                string level;
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "SELECT APPROVAL_LEVEL FROM CM_APPROVAL WHERE TYPE='COF' AND ISACTIVE='Y' AND USER_CODE=@user";
                    cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));

                    var levelObj = await cmd.ExecuteScalarAsync(cancellationToken);
                    level = levelObj?.ToString() ?? string.Empty;
                }

                if (level == "L1")
                {
                    // L1 approval: P -> A
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "UPDATE Cof_Entry SET status='A', Approved_by=@user, Approved_date=GETDATE() WHERE Cof_No=@cof AND status='P'";
                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "UPDATE Cof_lines SET status='A', Approved_by=@user, Approved_date=GETDATE() WHERE Cof_No=@cof AND status='P'";
                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }
                else if (level == "L2")
                {
                    // L2 approval: A -> F
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "UPDATE Cof_Entry SET status='F', FINAL_APPROVED_BY=@user, FINAL_APPROVED_DATE=GETDATE() WHERE Cof_No=@cof AND status='A'";
                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "UPDATE Cof_lines SET status='F', FINAL_APPROVED_BY=@user, FINAL_APPROVED_DATE=GETDATE() WHERE Cof_No=@cof AND status='A'";
                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }
                else
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new UnauthorizedAccessException("User does not have approval rights");
                }

                await transaction.CommitAsync(cancellationToken);

                return new CofApprovalResponse { Approved = true };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class RejectCofHandler : IRequestHandler<RejectCofCommand, CofRejectResponse>
    {
        private readonly ERPContext _context;

        public RejectCofHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CofRejectResponse> Handle(RejectCofCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                // Get user's approval level
                string level;
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "SELECT APPROVAL_LEVEL FROM CM_APPROVAL WHERE TYPE='COF' AND ISACTIVE='Y' AND USER_CODE=@user";
                    cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));

                    var levelObj = await cmd.ExecuteScalarAsync(cancellationToken);
                    level = levelObj?.ToString() ?? string.Empty;
                }

                if (level == "L1" || level == "L2")
                {
                    // Both L1 and L2 can reject by setting status to R
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;

                        if (level == "L1")
                        {
                            cmd.CommandText = "UPDATE Cof_Entry SET status='R', Approved_by=@user, Approved_date=GETDATE() WHERE Cof_No=@cof";
                        }
                        else // L2
                        {
                            cmd.CommandText = "UPDATE Cof_Entry SET status='R', FINAL_APPROVED_BY=@user, FINAL_APPROVED_DATE=GETDATE() WHERE Cof_No=@cof";
                        }

                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;

                        if (level == "L1")
                        {
                            cmd.CommandText = "UPDATE Cof_lines SET status='R', Approved_by=@user, Approved_date=GETDATE() WHERE Cof_No=@cof";
                        }
                        else // L2
                        {
                            cmd.CommandText = "UPDATE Cof_lines SET status='R', FINAL_APPROVED_BY=@user, FINAL_APPROVED_DATE=GETDATE() WHERE Cof_No=@cof";
                        }

                        cmd.Parameters.Add(new SqlParameter("@user", request.UserCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }
                else
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new UnauthorizedAccessException("User does not have approval rights");
                }

                await transaction.CommitAsync(cancellationToken);

                return new CofRejectResponse { Rejected = true };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }
}
