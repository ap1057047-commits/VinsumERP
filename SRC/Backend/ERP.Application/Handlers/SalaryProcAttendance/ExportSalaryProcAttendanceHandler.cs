using ERP.Application.DTOs;
using ERP.Application.Queries.SalaryProcAttendance;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.SalaryProcAttendance
{
    public class ExportSalaryProcAttendanceHandler : IRequestHandler<ExportSalaryProcAttendanceQuery, ApiResponseDto<DataTable>>
    {
        private readonly OracleDbContext _context;

        public ExportSalaryProcAttendanceHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<DataTable>> Handle(ExportSalaryProcAttendanceQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Execute Stored Procedure
                var empIdParam = new OracleParameter("EMPID", OracleDbType.Varchar2) { Value = request.LoggedInUserCode };
                var fDateParam = new OracleParameter("FDATE", OracleDbType.Date) { Value = request.FromDate };
                var tDateParam = new OracleParameter("TDATE", OracleDbType.Date) { Value = request.ToDate };
                var errmParam = new OracleParameter("ERRM", OracleDbType.Varchar2, 1000)
                {
                    Direction = ParameterDirection.Output
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "BEGIN VINSUMHRMS.SP_ATTND_REP(:EMPID, :FDATE, :TDATE, :ERRM); END;",
                    new[] { empIdParam, fDateParam, tDateParam, errmParam },
                    cancellationToken
                );

                string errorMsg = errmParam.Value?.ToString();
                if (!string.IsNullOrEmpty(errorMsg) && !errorMsg.ToUpper().Contains("OK"))
                {
                    return new ApiResponseDto<DataTable> { Success = false, Message = errorMsg };
                }

                // 2. Fetch Data from Table
                DataTable dt = new DataTable();
                string sql = @"
                    SELECT *
                    FROM VINSUMHRMS.HRT_ATTND_REP
                    WHERE FROM_DATE = :FDATE
                      AND TO_DATE = :TDATE
                      AND (EMPLID = :EMPLID OR :EMPLID IS NULL)
                    ORDER BY EMP_NAME";

                // Handle "ALL" logic for TargetEmployeeId
                object targetEmpValue = (request.TargetEmployeeId == "ALL" || string.IsNullOrEmpty(request.TargetEmployeeId)) 
                                        ? DBNull.Value 
                                        : request.TargetEmployeeId;

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.CommandType = CommandType.Text;

                    var pFDate = new OracleParameter("FDATE", OracleDbType.Date) { Value = request.FromDate };
                    var pTDate = new OracleParameter("TDATE", OracleDbType.Date) { Value = request.ToDate };
                    var pEmpId = new OracleParameter("EMPLID", OracleDbType.Varchar2) { Value = targetEmpValue };
                    // For the second occurrence in "OR :EMPLID IS NULL", usually one parameter binding is enough if by name.
                    // But standard ADO.NET often requires duplicate params for duplicate placeholders if not BindByName.
                    // Since we're using OracleCommand indirectly (via EF Core connection), we cast to try explicit BindByName.

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync(cancellationToken);
                    
                    if (command is OracleCommand oraCmd)
                    {
                        oraCmd.BindByName = true;
                    }

                    command.Parameters.Add(pFDate);
                    command.Parameters.Add(pTDate);
                    command.Parameters.Add(pEmpId);

                    using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                    {
                        dt.Load(reader);
                    }
                }

                return new ApiResponseDto<DataTable> { Success = true, Data = dt };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<DataTable> { Success = false, Message = $"Error generating report: {ex.Message}" };
            }
        }
    }
}
