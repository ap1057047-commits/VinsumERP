using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.Internals;

public class LabourAttendanceQueryHandler
{
    private readonly OracleDbContext context;

    public LabourAttendanceQueryHandler(OracleDbContext _context)
    {
        context = _context;
    }

    public async Task<List<HRMS_ReportRowDto>> GetLabourAttendanceData(string div, string zoneCode, string branch, string month, string labourCode = "ALL", CancellationToken cancellationToken = default)
    {
        var result = new List<HRMS_ReportRowDto>();
        try {
            var con = context.Database.GetDbConnection();
            if (con.State != ConnectionState.Open) await con.OpenAsync(cancellationToken);
            using var cmd = con.CreateCommand();
            string filter = "";
            if (!string.IsNullOrEmpty(zoneCode) && zoneCode != "ALL") filter += $" AND LM.ZONE_CODE = '{zoneCode}'";
            if (!string.IsNullOrEmpty(branch) && branch != "ALL") filter += $" AND LM.BRANCH_CODE = '{branch}'";
            if (!string.IsNullOrEmpty(labourCode) && labourCode != "ALL") filter += $" AND LM.LABOUR_CODE = '{labourCode}'";

            cmd.CommandText = $@"
                SELECT * FROM (
                    SELECT LM.ZONE_NAME as zoneName, LM.BRANCH_NAME as branchName, 
                           LM.LABOUR_CODE as labourCode, LM.LABOUR_NAME as labourName, 
                           LM.LABOUR_STATUS as labourStatus,
                           TO_CHAR(A.ATTENDANCE_DATE, 'DD') as attDay,
                           NVL(A.ATTENDANCE_STATUS, 'A') as attTime
                    FROM VINSUMSHRMS.LABOURMASTER LM
                    LEFT JOIN VINSUMSHRMS.LABOUR_ATTENDANCE A ON TRIM(LM.LABOUR_CODE) = TRIM(A.LABOUR_CODE)
                         AND TO_CHAR(A.ATTENDANCE_DATE, 'MON YYYY') = UPPER('{month}')
                    WHERE LM.DIV_CODE = '{div}' {filter}
                ) 
                PIVOT (
                    MAX(attTime) FOR attDay IN (
                        '01' as col1, '02' as col2, '03' as col3, '04' as col4, '05' as col5, '06' as col6, '07' as col7, '08' as col8, '09' as col9, '10' as col10,
                        '11' as col11, '12' as col12, '13' as col14, '14' as col14, '15' as col15, '16' as col16, '17' as col17, '18' as col18, '19' as col19, '20' as col20,
                        '21' as col21, '22' as col22, '23' as col23, '24' as col24, '25' as col25, '26' as col26, '27' as col27, '28' as col28, '29' as col29, '30' as col30, '31' as col31
                    )
                ) ORDER BY zoneName, branchName, labourName";

            using var dr = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await dr.ReadAsync(cancellationToken)) {
                var row = new HRMS_ReportRowDto {
                    zoneName = dr["zoneName"]?.ToString(),
                    branchName = dr["branchName"]?.ToString(),
                    labourCode = dr["labourCode"]?.ToString(),
                    labourName = dr["labourName"]?.ToString(),
                    labourStatus = dr["labourStatus"]?.ToString(),
                    col1 = dr["col1"]?.ToString(), col2 = dr["col2"]?.ToString(), col3 = dr["col3"]?.ToString(), col4 = dr["col4"]?.ToString(), col5 = dr["col5"]?.ToString(),
                    col6 = dr["col6"]?.ToString(), col7 = dr["col7"]?.ToString(), col8 = dr["col8"]?.ToString(), col9 = dr["col9"]?.ToString(), col10 = dr["col10"]?.ToString(),
                    col11 = dr["col11"]?.ToString(), col12 = dr["col12"]?.ToString(), col13 = dr["col13"]?.ToString(), col14 = dr["col14"]?.ToString(), col15 = dr["col15"]?.ToString(),
                    col16 = dr["col16"]?.ToString(), col17 = dr["col17"]?.ToString(), col18 = dr["col18"]?.ToString(), col19 = dr["col19"]?.ToString(), col20 = dr["col20"]?.ToString(),
                    col21 = dr["col21"]?.ToString(), col22 = dr["col22"]?.ToString(), col23 = dr["col23"]?.ToString(), col24 = dr["col24"]?.ToString(), col25 = dr["col25"]?.ToString(),
                    col26 = dr["col26"]?.ToString(), col27 = dr["col27"]?.ToString(), col28 = dr["col28"]?.ToString(), col29 = dr["col29"]?.ToString(), col30 = dr["col30"]?.ToString(), col31 = dr["col31"]?.ToString(),
                };
                result.Add(row);
            }
        } catch (Exception ex) { Console.WriteLine(ex.Message); }
        return result;
    }

    public async Task<List<HRMS_DropdownItemDto>> GetBusinessUnits(string divCode, CancellationToken ct)
    {
        return await context.Database.SqlQueryRaw<HRMS_DropdownItemDto>(
            @"SELECT DISTINCT DIV_CODE AS Value, UNIT_NAME AS Text FROM VINSUMSHRMS.DIV_MASTER WHERE ISACTIVE='Y' ORDER BY Text")
            .ToListAsync(ct);
    }

    public async Task<List<HRMS_DropdownItemDto>> GetBranches(string zoneCode, CancellationToken ct)
    {
        string sql = "SELECT DISTINCT BRANCH_CODE AS Value, BRANCH_NAME AS Text FROM VINSUMSHRMS.BRANCH_MASTER WHERE ISACTIVE='Y' ";
        if (!string.IsNullOrEmpty(zoneCode) && zoneCode != "ALL") {
            sql += " AND ZONE_CODE = '" + zoneCode + "' ";
        }
        sql += " ORDER BY Text";
        return await context.Database.SqlQueryRaw<HRMS_DropdownItemDto>(sql).ToListAsync(ct);
    }

    public async Task<List<HRMS_DropdownItemDto>> GetZones(string divCode, CancellationToken ct)
    {
        return await context.Database.SqlQueryRaw<HRMS_DropdownItemDto>(
            @"SELECT DISTINCT ZONE_CODE AS Value, ZONE_NAME AS Text FROM VINSUMSHRMS.ZONE_MASTER WHERE ISACTIVE='Y' ORDER BY Text")
            .ToListAsync(ct);
    }

    public async Task<List<HRMS_DropdownItemDto>> GetLabourList(string divCode, CancellationToken ct)
    {
        return await context.Database.SqlQueryRaw<HRMS_DropdownItemDto>(
            @"SELECT DISTINCT LABOUR_CODE AS Value, LABOUR_NAME || ' (' || LABOUR_CODE || ')' AS Text FROM VINSUMSHRMS.LABOURMASTER WHERE ISACTIVE='Y' ORDER BY Text")
            .ToListAsync(ct);
    }
}
