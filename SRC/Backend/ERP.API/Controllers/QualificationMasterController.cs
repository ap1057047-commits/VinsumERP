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
    public class QualificationMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public QualificationMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetQualifications([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.DIV_CODE AS DivCode,
                        T.BUSINESS_UNIT AS UnitId,
                        T.QUL_ID AS QulId,
                        DECODE(T.DEGREE_TYPE, 'T', 'TECHNICAL', 'N', 'NON TECHNICAL', T.DEGREE_TYPE) AS DegreeType,
                        T.DEGREE_NAME AS DegreeName,
                        NVL(T.VALID, 'IV') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM 
                        HRM_QUALIFICATION_MAST T
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                    WHERE 
                        T.DIV_CODE = {0}
                    ORDER BY 
                        T.QUL_ID DESC";

                var list = await _context.Database.SqlQueryRaw<QualificationRow>(sql, divCode).ToListAsync(ct);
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
                var businessUnits = await _context.Database.SqlQueryRaw<QualDropdownItem>(@"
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
        public async Task<IActionResult> SaveQualification([FromBody] QualificationRequest req, CancellationToken ct)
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

                        // Map Degree Type
                        string degreeType = req.DegreeType?.ToUpper() == "TECHNICAL" ? "T" : "N";

                        if (req.QulId == 0)
                        {
                            // INSERT
                            // Calculate Next ID
                            cmd.CommandText = $"SELECT NVL(MAX(QUL_ID), 0) + 1 FROM HRM_QUALIFICATION_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_QUALIFICATION_MAST (DIV_CODE, BUSINESS_UNIT, QUL_ID, DEGREE_TYPE, DEGREE_NAME, VALID, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, SYSDATE)",
                                req.DivCode, req.UnitId, nextId, degreeType, req.DegreeName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Qualification Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_QUALIFICATION_MAST 
                                SET BUSINESS_UNIT = {0}, 
                                    DEGREE_TYPE = {1}, 
                                    DEGREE_NAME = {2}, 
                                    VALID = {3}, 
                                    LAST_UPD_USER = {4}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {5} AND QUL_ID = {6}",
                                req.UnitId, degreeType, req.DegreeName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN", req.DivCode, req.QulId);

                            return Ok(new { success = true, message = "Qualification Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class QualDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class QualificationRow
    {
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public int QulId { get; set; }
        public string DegreeType { get; set; }
        public string DegreeName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class QualificationRequest
    {
        public int QulId { get; set; }
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public string DegreeType { get; set; }
        public string DegreeName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
