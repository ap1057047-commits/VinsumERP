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
    public class UniversityMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public UniversityMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUniversities([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.BUSINESS_UNIT AS BusinessUnit,
                        NVL(B.UNIT_NAME, ' ') AS UnitName,
                        NVL(T.UNIVERSITY_ID, 0) AS UniversityId,
                        DECODE(T.UNIVERSITY_TYPE, 'B', 'BOARD', 'U', 'UNIVERSITY', T.UNIVERSITY_TYPE) AS UniversityType,
                        NVL(T.UNIVERSITY_NAME, ' ') AS UniversityName,
                        NVL(T.STATE_NAME, ' ') AS StateName,
                        NVL(T.VALID, 'IV') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM 
                        HRM_UNIVERSITY_MAST T
                    LEFT JOIN 
                        HRM_BUSNESS_UNIT_MAST B ON T.BUSINESS_UNIT = B.UNIT_ID AND T.DIV_CODE = B.DIV_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                    WHERE 
                        T.DIV_CODE = {0}
                    ORDER BY 
                        T.UNIVERSITY_ID DESC";

                var list = await _context.Database.SqlQueryRaw<UniversityRow>(sql, divCode).ToListAsync(ct);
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
                // BUSINESS UNIT: Match legacy code (VALID='VL')
                var businessUnits = await _context.Database.SqlQueryRaw<UniDropdownItem>(@"
                    SELECT CAST(UNIT_ID AS VARCHAR2(50)) AS ""value"", UNIT_NAME AS ""text"" 
                    FROM HRM_BUSNESS_UNIT_MAST 
                    WHERE VALID = 'VL' AND DIV_CODE = {0}
                    ORDER BY UNIT_ID", divCode).ToListAsync(ct);

                // STATE: Match legacy code (CM_STATE, COUNTRY_CODE='IN', VALID='Y')
                var states = await _context.Database.SqlQueryRaw<UniDropdownItem>(@"
                    SELECT STATE_NAME AS ""value"", STATE_NAME AS ""text"" 
                    FROM CM_STATE 
                    WHERE DIV_CODE = {0} AND COUNTRY_CODE = 'IN' AND VALID = 'Y'
                    ORDER BY STATE_NAME", divCode).ToListAsync(ct);

                return Ok(new { businessUnits, states });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveUniversity([FromBody] UniversityRequest req, CancellationToken ct)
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

                        string uType = req.UniversityType;
                        if (uType == "BOARD") uType = "B";
                        else if (uType == "UNIVERSITY") uType = "U";

                        if (req.UniversityId == 0)
                        {
                            // INSERT
                            cmd.CommandText = $"SELECT NVL(MAX(UNIVERSITY_ID), 0) + 1 FROM HRM_UNIVERSITY_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);
                            if (nextId < 1) nextId = 1; 

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_UNIVERSITY_MAST (
                                    DIV_CODE, UNIVERSITY_ID, UNIVERSITY_NAME, UNIVERSITY_TYPE,
                                    STATE_NAME, BUSINESS_UNIT, VALID, AUD_USER, AUD_DATE
                                ) VALUES (
                                    {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, SYSDATE
                                )",
                                req.DivCode, nextId, req.UniversityName?.ToUpper(), uType, req.StateName, req.BusinessUnit, req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "University Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_UNIVERSITY_MAST 
                                SET BUSINESS_UNIT = {0}, 
                                    UNIVERSITY_NAME = {1}, 
                                    UNIVERSITY_TYPE = {2},
                                    STATE_NAME = {3},
                                    VALID = {4}, 
                                    LAST_UPD_USER = {5}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {6} AND UNIVERSITY_ID = {7}",
                                req.BusinessUnit, req.UniversityName?.ToUpper(), uType, req.StateName, req.Valid ?? "VL", req.UserName ?? "ADMIN", req.DivCode, req.UniversityId);

                            return Ok(new { success = true, message = "University Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class UniDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class UniversityRow
    {
        public int BusinessUnit { get; set; }
        public string UnitName { get; set; }
        public int UniversityId { get; set; }
        public string UniversityType { get; set; }
        public string UniversityName { get; set; }
        public string StateName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class UniversityRequest
    {
        public int UniversityId { get; set; }
        public int DivCode { get; set; }
        public int BusinessUnit { get; set; }
        public string UniversityName { get; set; }
        public string UniversityType { get; set; }
        public string StateName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
