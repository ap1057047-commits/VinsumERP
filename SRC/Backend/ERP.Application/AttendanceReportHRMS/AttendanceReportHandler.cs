using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.AttendanceReportHRMS
{
    public class AttendanceReportHandler :
        IRequestHandler<GetBusinessUnitsQuery, List<BusinessUnitDto>>,
        IRequestHandler<GetZonesQuery, List<ZoneDto>>,
        IRequestHandler<GetBranchesByZoneQuery, List<BranchDto>>,
        IRequestHandler<GetAttendanceReportQuery, List<Dictionary<string, object>>>
    {
        private readonly OracleDbContext _context;

        public AttendanceReportHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<BusinessUnitDto>> Handle(GetBusinessUnitsQuery request, CancellationToken cancellationToken)
        {
            var result = new List<BusinessUnitDto>();
            var sql = "SELECT UNIT_ID, UNIT_NAME FROM HRM_BUSNESS_UNIT_MAST WHERE VALID='VL' AND TO_NUMBER(DIV_CODE)=TO_NUMBER(:divCode) ORDER BY UNIT_ID";

            await using var con = _context.Database.GetDbConnection();
            if (con.State != ConnectionState.Open) await con.OpenAsync(cancellationToken);

            await using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;
            
            var p1 = cmd.CreateParameter();
            p1.ParameterName = "divCode";
            p1.Value = request.DivCode;
            cmd.Parameters.Add(p1);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new BusinessUnitDto
                {
                    UnitId = reader["UNIT_ID"]?.ToString(),
                    UnitName = reader["UNIT_NAME"]?.ToString()
                });
            }
            return result;
        }

        public async Task<List<ZoneDto>> Handle(GetZonesQuery request, CancellationToken cancellationToken)
        {
            // Similar to previous implementation
            var result = new List<ZoneDto>();
            var sql = "SELECT DISTINCT BRANCH_CODE, BRANCH_CODE||'>'||BRANCH_NAME AS BRANCH FROM CM_BRANCH WHERE BRANCH_CODE=ACTR_CODE AND TO_NUMBER(DIV_CODE)=TO_NUMBER(:divCode) ORDER BY BRANCH_CODE";

            await using var con = _context.Database.GetDbConnection();
            if (con.State != ConnectionState.Open) await con.OpenAsync(cancellationToken);

            await using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            var p1 = cmd.CreateParameter();
            p1.ParameterName = "divCode";
            p1.Value = request.DivCode;
            cmd.Parameters.Add(p1);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new ZoneDto
                {
                    BranchCode = reader["BRANCH_CODE"]?.ToString(),
                    BranchName = reader["BRANCH"]?.ToString()
                });
            }
            return result;
        }

        public async Task<List<BranchDto>> Handle(GetBranchesByZoneQuery request, CancellationToken cancellationToken)
        {
            var result = new List<BranchDto>();
            var sql = "SELECT DISTINCT BRANCH_CODE, BRANCH_CODE||'>'||BRANCH_NAME AS BRANCH FROM CM_BRANCH WHERE UPPER(TRIM(ACTR_CODE)) = UPPER(TRIM(:zoneCode)) AND TO_NUMBER(DIV_CODE)=TO_NUMBER(:divCode) ORDER BY BRANCH_CODE";

            await using var con = _context.Database.GetDbConnection();
            if (con.State != ConnectionState.Open) await con.OpenAsync(cancellationToken);

            await using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            var pZone = cmd.CreateParameter();
            pZone.ParameterName = "zoneCode";
            pZone.Value = request.ZoneCode;
            cmd.Parameters.Add(pZone);
            var pDiv = cmd.CreateParameter();
            pDiv.ParameterName = "divCode";
            pDiv.Value = request.DivCode;
            cmd.Parameters.Add(pDiv);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new BranchDto
                {
                    BranchCode = reader["BRANCH_CODE"]?.ToString(),
                    BranchName = reader["BRANCH"]?.ToString()
                });
            }
            return result;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
        {
            var result = new List<Dictionary<string, object>>();
            using var connection = _context.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open) await connection.OpenAsync(cancellationToken);

            DateTime? fDate = null;
            DateTime? tDate = null;

            if (DateTime.TryParse(request.FromDate, out DateTime fd)) fDate = fd;
            if (DateTime.TryParse(request.ToDate, out DateTime td)) tDate = td;

            // 1. Call Stored Procedure
            // SP generates data for the period. Usually global or session-based.
            string empId = "ADMIN"; 

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "BEGIN VINSUMHRMS.SP_ATTND_REP(:EMPID, :FDATE, :TDATE, :ERRM); END;";
                
                if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

                var pEmp = new OracleParameter("EMPID", OracleDbType.Varchar2) { Value = empId };
                var pFDate = new OracleParameter("FDATE", OracleDbType.Date) { Value = fDate ?? (object)DBNull.Value };
                var pTDate = new OracleParameter("TDATE", OracleDbType.Date) { Value = tDate ?? (object)DBNull.Value };
                var pErrm = new OracleParameter("ERRM", OracleDbType.Varchar2, 4000) { Direction = ParameterDirection.Output };

                cmd.Parameters.Add(pEmp);
                cmd.Parameters.Add(pFDate);
                cmd.Parameters.Add(pTDate);
                cmd.Parameters.Add(pErrm);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
                
                string error = pErrm.Value?.ToString();
                if (!string.IsNullOrEmpty(error) && !error.ToUpper().Contains("OK") && !error.ToUpper().Contains("SUCCESS"))
                {
                    throw new Exception($"SP_ATTND_REP Error: {error}");
                }
            }

            // 2. Select from Table using proven date-only filter to prevent 500 errors
            var sqlSelect = @"
                    SELECT *
                    FROM VINSUMHRMS.HRT_ATTND_REP
                    WHERE FROM_DATE = :FDATE
                      AND TO_DATE = :TDATE
                    ORDER BY EMP_NAME"; 

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sqlSelect;
                if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

                cmd.Parameters.Add(new OracleParameter("FDATE", OracleDbType.Date) { Value = fDate ?? (object)DBNull.Value });
                cmd.Parameters.Add(new OracleParameter("TDATE", OracleDbType.Date) { Value = tDate ?? (object)DBNull.Value });

                using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        var row = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var colName = reader.GetName(i);
                            var val = reader.GetValue(i);
                            row[colName] = val == DBNull.Value ? null : val;
                        }
                        result.Add(row);
                    }
                }
            }

            // 3. Fail-Safe Filtering in C# (prevents SQL Invalid Column Errors)
            if (request.ZoneCode != "ALL" || request.BranchCode != "ALL")
            {
                result = result.Where(row => {
                    bool zoneMatch = true;
                    bool branchMatch = true;

                    if (request.ZoneCode != "ALL")
                    {
                        // Check for common zone/actr column names
                        var zoneKeys = new[] { "ZONE", "ZONE_CODE", "ACTR_CODE", "ACT_CODE", "RACKCODE" };
                        zoneMatch = row.Any(kvp => zoneKeys.Contains(kvp.Key.ToUpper()) && kvp.Value?.ToString().Trim().ToUpper() == request.ZoneCode.Trim().ToUpper());
                    }

                    if (request.BranchCode != "ALL")
                    {
                        // Check for common branch column names
                        var branchKeys = new[] { "BRANCH", "BRANCH_CODE", "UNIT_ID" };
                        branchMatch = row.Any(kvp => branchKeys.Contains(kvp.Key.ToUpper()) && kvp.Value?.ToString().Trim().ToUpper() == request.BranchCode.Trim().ToUpper());
                    }

                    return zoneMatch && branchMatch;
                }).ToList();
            }

            return result;
        }
    }
}
