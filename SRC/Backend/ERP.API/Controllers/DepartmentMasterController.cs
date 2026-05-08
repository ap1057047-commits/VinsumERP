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
    public class DepartmentMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public DepartmentMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        NVL(T.DEPT_ID, 0) AS DeptId,
                        NVL(T.DEPT_NAME, ' ') AS DeptName,
                        NVL(T.DEPT_CODE, ' ') AS DeptCode,
                        NVL(TO_CHAR(T.DIV_CODE), ' ') AS DivCode,
                        NVL(T.VALID, 'IV') AS Valid,
                        T.BUSINESS_UNIT AS BusinessUnit,
                        NVL(B.UNIT_NAME, ' ') AS UnitName, 
                        NVL(T.SUPERVISOR_ID, ' ') AS SupervisorId,
                        NVL(E.FIRST_NAME || ' ' || NVL(E.MIDDLE_NAME,'') || ' ' || E.LAST_NAME, ' ') AS SupervisorName,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-yyyy HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM HRM_DEPT_MAST T
                    LEFT JOIN HRM_BUSNESS_UNIT_MAST B ON T.BUSINESS_UNIT = B.UNIT_ID AND T.DIV_CODE = B.DIV_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL M ON T.AUD_USER = M.USER_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL K ON T.LAST_UPD_USER = K.USER_CODE
                    LEFT JOIN HRM_EMPLOYEE_MAST E ON T.DIV_CODE = E.DIV_CODE AND T.SUPERVISOR_ID = E.EMPLID
                    
                    WHERE T.DIV_CODE = {0}
                    ORDER BY T.DEPT_ID DESC";

                var list = await _context.Database.SqlQueryRaw<DepartmentRow>(sql, divCode).ToListAsync(ct);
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
                var businessUnits = await _context.Database.SqlQueryRaw<DropdownItem>(@"
                    SELECT CAST(UNIT_ID AS VARCHAR2(50)) AS Value, UNIT_NAME AS Text 
                    FROM HRM_BUSNESS_UNIT_MAST 
                    WHERE VALID = 'VL' AND DIV_CODE = {0}
                    ORDER BY UNIT_NAME", divCode).ToListAsync(ct);

                var supervisors = await _context.Database.SqlQueryRaw<DropdownItem>(@"
                     SELECT 
                        CAST(EMPLID AS VARCHAR2(50)) AS Value, 
                        EMPLID || ' - ' || NVL(FIRST_NAME, ' ') || ' ' || NVL(MIDDLE_NAME, ' ') || ' ' || NVL(LAST_NAME, ' ') AS Text 
                     FROM HRM_EMPLOYEE_MAST 
                     WHERE HR_STATUS = 'Y' AND DIV_CODE = {0}
                     ORDER BY FIRST_NAME", divCode).ToListAsync(ct);

                return Ok(new { businessUnits, supervisors });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveDepartment([FromBody] DepartmentRequest req, CancellationToken ct)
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

                        if (req.DeptId == 0)
                        {
                            // INSERT
                            var nextId = await _context.Database.SqlQueryRaw<decimal>(
                                "SELECT COALESCE(MAX(DEPT_ID), 0) + 1 AS \"Value\" FROM HRM_DEPT_MAST").FirstAsync(ct);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_DEPT_MAST (DIV_CODE, DEPT_ID, DEPT_NAME, DEPT_CODE, VALID, BUSINESS_UNIT, SUPERVISOR_ID, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, SYSDATE)",
                                req.DivCode, nextId, req.DeptName?.ToUpper(), req.DeptCode?.ToUpper(), req.Valid ?? "VL", req.BusinessUnit, req.SupervisorId, req.UserName ?? "ADMIN");

                            return Ok(new { success = true, condition = true, message = "Department Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_DEPT_MAST 
                                SET DEPT_NAME = {0}, DEPT_CODE = {1}, VALID = {2}, BUSINESS_UNIT = {3}, SUPERVISOR_ID = {4}, LAST_UPD_USER = {5}, LAST_UPD_DATE = SYSDATE 
                                WHERE DEPT_ID = {6} AND DIV_CODE = {7}",
                                req.DeptName?.ToUpper(), req.DeptCode?.ToUpper(), req.Valid ?? "VL", req.BusinessUnit, req.SupervisorId, req.UserName ?? "ADMIN", req.DeptId, req.DivCode);

                            return Ok(new { success = true, condition = true, message = "Department Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }
    }

    public class DropdownItem
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }

    public class DepartmentRow
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptCode { get; set; }
        public string DivCode { get; set; }
        public string Valid { get; set; }
        public int? BusinessUnit { get; set; }
        public string UnitName { get; set; }
        public string SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class DepartmentRequest
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptCode { get; set; }
        public int? BusinessUnit { get; set; }
        public string SupervisorId { get; set; }
        public int DivCode { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
