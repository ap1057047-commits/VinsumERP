using ERP.API.Controllers;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/HRMS/[controller]")]
    [Tags("HRMS")]
    public class ShiftMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public ShiftMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetShifts([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.BUSINESS_UNIT AS UnitId,
                        NVL(T.SHIFT_ID, 0) AS ShiftId,
                        NVL(T.SHIFT_NAME, ' ') AS ShiftName,
                        NVL(T.SHIFT_FROM_TIME, ' ') AS StartTime,
                        NVL(T.SHIFT_TO_TIME, ' ') AS EndTime,
                        NVL(T.DURATION, ' ') AS Duration,
                        NVL(T.VALID, 'IV') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM 
                        HRM_SHIFT_MAST T
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                    WHERE 
                        T.DIV_CODE = {0}
                    ORDER BY 
                        T.SHIFT_ID DESC";

                var list = await _context.Database.SqlQueryRaw<ShiftRow>(sql, divCode).ToListAsync(ct);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpGet("dropdowns")]
        public async Task<IActionResult> GetDropdowns([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var businessUnits = await _context.Database.SqlQueryRaw<ShiftDropdownItem>(@"
                    SELECT CAST(UNIT_ID AS VARCHAR2(50)) AS ""value"", UNIT_NAME AS ""text"" 
                    FROM HRM_BUSNESS_UNIT_MAST 
                    WHERE (VALID = 'VL' OR VALID = 'Valid' OR 1=1) AND DIV_CODE = {0}
                    ORDER BY UNIT_NAME", divCode).ToListAsync(ct);

                return Ok(new { businessUnits });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveShift([FromBody] ShiftRequest req, CancellationToken ct)
        {
            try
            {
                using (var conn = _context.Database.GetDbConnection())
                {
                    if (conn.State != ConnectionState.Open) await conn.OpenAsync(ct);

                    using (var cmd = conn.CreateCommand())
                    {
                        var oracleCmd = cmd as OracleCommand;
                        if (oracleCmd != null) oracleCmd.BindByName = true;

                        if (req.ShiftId == 0)
                        {
                            // INSERT
                            cmd.CommandText = $"SELECT NVL(MAX(SHIFT_ID), 0) + 1 FROM HRM_SHIFT_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);
                            if (nextId < 1) nextId = 1;

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_SHIFT_MAST (
                                    DIV_CODE, BUSINESS_UNIT, SHIFT_ID, SHIFT_NAME, SHIFT_DESC, 
                                    SHIFT_FROM_TIME, SHIFT_TO_TIME, DURATION, VALID, AUD_USER, AUD_DATE
                                ) VALUES (
                                    {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, SYSDATE
                                )",
                                req.DivCode, req.UnitId, nextId, req.ShiftName?.ToUpper(), req.ShiftName?.ToUpper(), 
                                req.StartTime, req.EndTime, req.Duration, req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Shift Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_SHIFT_MAST 
                                SET BUSINESS_UNIT = {0}, 
                                    SHIFT_NAME = {1}, 
                                    SHIFT_DESC = {2},
                                    SHIFT_FROM_TIME = {3},
                                    SHIFT_TO_TIME = {4},
                                    DURATION = {5},
                                    VALID = {6}, 
                                    LAST_UPD_USER = {7}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {8} AND SHIFT_ID = {9}",
                                req.UnitId, req.ShiftName?.ToUpper(), req.ShiftName?.ToUpper(), 
                                req.StartTime, req.EndTime, req.Duration, req.Valid ?? "VL", req.UserName ?? "ADMIN", 
                                req.DivCode, req.ShiftId);

                            return Ok(new { success = true, message = "Shift Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class ShiftDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class ShiftRow
    {
        public int UnitId { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Duration { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class ShiftRequest
    {
        public int ShiftId { get; set; }
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public string ShiftName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Duration { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
