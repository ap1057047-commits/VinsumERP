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
    public class RoleFunctionMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public RoleFunctionMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoleFunctions([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.BUSINESS_UNIT as UnitId,
                        NVL(T.ROLE_ID, 0) as RoleId,
                        NVL(T.DEPT_ID, 0) as DeptId,
                        NVL(T.FUNCTION_ID, 0) as FunctionId,
                        NVL(T.ROLE_NAME, ' ') as RoleName,
                        NVL(T.VALID, 'IV') as Valid,
                        NVL(D.DEPT_NAME, ' ') as DeptName,
                        NVL(F.FUNCTION_NAME, ' ') as FunctionName,
                        NVL(M.USER_NAME, ' ') as UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') as AudDate,
                        NVL(K.USER_NAME, ' ') as LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') as LastAudDate
                    FROM 
                        HRM_ROLE_FUNCTION_MAST T
                    LEFT JOIN 
                        HRM_DEPT_MAST D ON T.DEPT_ID = D.DEPT_ID AND T.DIV_CODE = D.DIV_CODE
                    LEFT JOIN 
                        HRM_JOB_FUNCTION_MAST F ON T.FUNCTION_ID = F.FUNCTION_ID AND T.DIV_CODE = F.DIV_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL M ON T.AUD_USER = M.USER_CODE AND T.DIV_CODE = M.DIV_CODE
                    LEFT JOIN 
                        VINSUMCORE.CM_LOGIN_DTL K ON T.LAST_UPD_USER = K.USER_CODE AND T.DIV_CODE = K.DIV_CODE
                    WHERE 
                        T.DIV_CODE = {0}
                    ORDER BY 
                        T.ROLE_ID DESC";

                var list = await _context.Database.SqlQueryRaw<RoleFunctionRow>(sql, divCode).ToListAsync(ct);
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
                var businessUnits = await _context.Database.SqlQueryRaw<RoleDropdownItem>(@"
                    SELECT CAST(UNIT_ID AS VARCHAR2(50)) AS ""value"", UNIT_NAME AS ""text"" 
                    FROM HRM_BUSNESS_UNIT_MAST 
                    WHERE (VALID = 'VL' OR VALID = 'Valid' OR 1=1) AND DIV_CODE = {0}
                    ORDER BY UNIT_NAME", divCode).ToListAsync(ct);

                var departments = await _context.Database.SqlQueryRaw<RoleDropdownItem>(@"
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
        public async Task<IActionResult> SaveRoleFunction([FromBody] RoleFunctionRequest req, CancellationToken ct)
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

                        if (req.RoleId == 0)
                        {
                            // INSERT
                            // Calculate Next ID
                            cmd.CommandText = $"SELECT NVL(MAX(ROLE_ID), 0) + 1 FROM HRM_ROLE_FUNCTION_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_ROLE_FUNCTION_MAST (DIV_CODE, BUSINESS_UNIT, ROLE_ID, DEPT_ID, FUNCTION_ID, ROLE_NAME, VALID, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, SYSDATE)",
                                req.DivCode, req.UnitId, nextId, req.DeptId, req.FunctionId, req.RoleName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Role Function Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_ROLE_FUNCTION_MAST 
                                SET BUSINESS_UNIT = {0}, 
                                    DEPT_ID = {1}, 
                                    FUNCTION_ID = {2},
                                    ROLE_NAME = {3}, 
                                    VALID = {4}, 
                                    LAST_UPD_USER = {5}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {6} AND ROLE_ID = {7}",
                                req.UnitId, req.DeptId, req.FunctionId, req.RoleName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN", req.DivCode, req.RoleId);

                            return Ok(new { success = true, message = "Role Function Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class RoleDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class RoleFunctionRow
    {
        public int UnitId { get; set; }
        public int RoleId { get; set; }
        public int DeptId { get; set; }
        public int FunctionId { get; set; }
        public string RoleName { get; set; }
        public string Valid { get; set; }
        public string DeptName { get; set; }
        public string FunctionName { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class RoleFunctionRequest
    {
        public int RoleId { get; set; }
        public int DivCode { get; set; }
        public int UnitId { get; set; }
        public int DeptId { get; set; }
        public int FunctionId { get; set; }
        public string RoleName { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
