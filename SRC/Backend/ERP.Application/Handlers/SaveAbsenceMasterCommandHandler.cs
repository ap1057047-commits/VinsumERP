using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class SaveAbsenceMasterCommand : IRequest<object>
    {
        public AbsenceMasterDto Data { get; set; }
    }

    public class SaveAbsenceMasterCommandHandler : IRequestHandler<SaveAbsenceMasterCommand, object>
    {
        private readonly OracleDbContext _context;

        public SaveAbsenceMasterCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<object> Handle(SaveAbsenceMasterCommand request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            if (string.IsNullOrEmpty(data.LeaveName))
                return new { Success = false, Message = "Leave Name is required" };

            try
            {
                if (data.LeaveId == 0)
                {
                    // INSERT
                    decimal newIdDecimal = 1;
                    var conn = _context.Database.GetDbConnection();
                    bool wasOpen = conn.State == ConnectionState.Open;
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);

                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "SELECT COALESCE(MAX(LEAVE_ID), 0) + 1 FROM HRM_LEAVE_MAST WHERE DIV_CODE = :divCode";
                            var pDiv = cmd.CreateParameter();
                            pDiv.ParameterName = "divCode";
                            pDiv.Value = data.DivCode;
                            cmd.Parameters.Add(pDiv);

                            var scalarResult = await cmd.ExecuteScalarAsync(cancellationToken);
                            if (scalarResult != null && scalarResult != DBNull.Value)
                            {
                                newIdDecimal = Convert.ToDecimal(scalarResult);
                            }
                        }
                    }
                    finally
                    {
                        if (!wasOpen) await conn.CloseAsync();
                    }

                    int newId = (int)newIdDecimal;

                    string insertSql = @"
                        INSERT INTO HRM_LEAVE_MAST (
                            DIV_CODE, LEAVE_ID, BUSINESS_UNIT, LEAVE_CODE, LEAVE_NAME, 
                            LEAVE_MODE, LEAVE_CAL, LEAVE_DAYS, VALID, AUD_USER, AUD_DATE
                        ) VALUES (
                            :divCode, :leaveId, :unitId, :leaveCode, :leaveName, 
                            :leaveMode, :leaveCalc, :leaveDays, :valid, :userName, SYSDATE
                        )";

                    var parameters = new[]
                    {
                        new OracleParameter("divCode", data.DivCode),
                        new OracleParameter("leaveId", newId),
                        new OracleParameter("unitId", data.UnitId),
                        new OracleParameter("leaveCode", data.LeaveCode?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("leaveName", data.LeaveName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("leaveMode", data.LeaveMode ?? (object)DBNull.Value),
                        new OracleParameter("leaveCalc", data.LeaveCalc ?? (object)DBNull.Value),
                        new OracleParameter("leaveDays", data.LeaveDays),
                        new OracleParameter("valid", data.Valid ?? "VL"),
                        new OracleParameter("userName", data.UserName ?? "ADMIN")
                    };

                    await _context.Database.ExecuteSqlRawAsync(insertSql, parameters, cancellationToken);
                    return new { Success = true, Message = "Leave created successfully" };
                }
                else
                {
                    // UPDATE
                    string updateSql = @"
                        UPDATE HRM_LEAVE_MAST 
                        SET BUSINESS_UNIT = :unitId,
                            LEAVE_CODE = :leaveCode,
                            LEAVE_NAME = :leaveName,
                            LEAVE_MODE = :leaveMode,
                            LEAVE_CAL = :leaveCalc,
                            LEAVE_DAYS = :leaveDays,
                            VALID = :valid,
                            LAST_UPD_USER = :userName,
                            LAST_UPD_DATE = SYSDATE
                        WHERE LEAVE_ID = :leaveId AND DIV_CODE = :divCode";

                    var parameters = new[]
                    {
                        new OracleParameter("unitId", data.UnitId),
                        new OracleParameter("leaveCode", data.LeaveCode?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("leaveName", data.LeaveName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("leaveMode", data.LeaveMode ?? (object)DBNull.Value),
                        new OracleParameter("leaveCalc", data.LeaveCalc ?? (object)DBNull.Value),
                        new OracleParameter("leaveDays", data.LeaveDays),
                        new OracleParameter("valid", data.Valid ?? "VL"),
                        new OracleParameter("userName", data.UserName ?? "ADMIN"),
                        new OracleParameter("leaveId", data.LeaveId),
                        new OracleParameter("divCode", data.DivCode)
                    };

                    await _context.Database.ExecuteSqlRawAsync(updateSql, parameters, cancellationToken);
                    return new { Success = true, Message = "Leave updated successfully" };
                }
            }
            catch (Exception ex)
            {
                return new { Success = false, Message = ex.Message };
            }
        }
    }
}
