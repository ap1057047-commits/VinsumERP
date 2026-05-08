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
    public class JobFunctionMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public JobFunctionMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetJobFunctions([FromQuery] int divCode, [FromQuery] int? deptId, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.DIV_CODE AS DivCode,
                        T.BUSINESS_UNIT AS UnitId,
                        NVL(T.FUNCTION_ID, 0) AS FunctionId, 
                        NVL(D.DEPT_ID, 0) AS DeptId, 
                        NVL(D.DEPT_NAME, ' ') AS DeptName,
                        NVL(T.FUNCTION_NAME, ' ') AS FunctionName,
                        NVL(T.VALID, 'IV') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM 
                        HRM_JOB_FUNCTION_MAST T
                    JOIN 
                        HRM_DEPT_MAST D ON T.DIV_CODE = D.DIV_CODE AND T.DEPT_ID = D.DEPT_ID
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                    WHERE 
                        T.DIV_CODE = {0}
                        AND (D.VALID = 'VL' OR D.VALID = 'Valid' OR 1=1)";
                
                var parameters = new List<object> { divCode };

                if (deptId.HasValue && deptId.Value > 0)
                {
                    sql += " AND T.DEPT_ID = {1}";
                    parameters.Add(deptId.Value);
                }

                sql += " ORDER BY T.FUNCTION_ID DESC";

                var list = await _context.Database.SqlQueryRaw<JobFunctionRow>(sql, parameters.ToArray()).ToListAsync(ct);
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
                var businessUnits = await _context.Database.SqlQueryRaw<JobDropdownItem>(@"
                    SELECT CAST(UNIT_ID AS VARCHAR2(50)) AS ""value"", UNIT_NAME AS ""text"" 
                    FROM HRM_BUSNESS_UNIT_MAST 
                    WHERE (VALID = 'VL' OR VALID = 'Valid' OR 1=1) AND DIV_CODE = {0}
                    ORDER BY UNIT_NAME", divCode).ToListAsync(ct);

                var departments = await _context.Database.SqlQueryRaw<JobDropdownItem>(@"
                    SELECT CAST(DEPT_ID AS VARCHAR2(50)) AS ""value"", DEPT_NAME AS ""text"" 
                    FROM HRM_DEPT_MAST 
                    WHERE (VALID = 'VL' OR VALID = 'Valid' OR 1=1) AND DIV_CODE = {0}
                    ORDER BY DEPT_NAME", divCode).ToListAsync(ct);

                return Ok(new { businessUnits, departments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveJobFunction([FromBody] JobFunctionRequest req, CancellationToken ct)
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

                        if (req.FunctionId == 0)
                        {
                            // INSERT
                            cmd.CommandText = $"SELECT NVL(MAX(FUNCTION_ID), 0) + 1 FROM HRM_JOB_FUNCTION_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_JOB_FUNCTION_MAST (DIV_CODE, FUNCTION_ID, BUSINESS_UNIT, DEPT_ID, FUNCTION_NAME, VALID, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, SYSDATE)",
                                req.DivCode, nextId, req.UnitId, req.DeptId, req.FunctionName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Job Function Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_JOB_FUNCTION_MAST 
                                SET BUSINESS_UNIT = {0}, 
                                    DEPT_ID = {1}, 
                                    FUNCTION_NAME = {2}, 
                                    VALID = {3}, 
                                    LAST_UPD_USER = {4}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {5} AND FUNCTION_ID = {6}",
                                req.UnitId, req.DeptId, req.FunctionName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN", req.DivCode, req.FunctionId);

                            return Ok(new { success = true, message = "Job Function Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class JobDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class JobFunctionRow
    {
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public int FunctionId { get; set; }
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string FunctionName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class JobFunctionRequest
    {
        public int FunctionId { get; set; }
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public int DeptId { get; set; }
        public string FunctionName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
