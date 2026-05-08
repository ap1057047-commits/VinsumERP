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
    public class BusinessMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public BusinessMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBusinessUnits([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        T.UNIT_ID AS UnitId, 
                        NVL(T.UNIT_NAME, ' ') AS UnitName,
                        NVL(T.DIV_CODE, 0) AS DivCode,
                        NVL(T.VALID, ' ') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-YYYY HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-YYYY HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM HRM_BUSNESS_UNIT_MAST T
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL M ON T.AUD_USER = M.USER_CODE AND T.DIV_CODE = M.DIV_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL K ON T.LAST_UPD_USER = K.USER_CODE AND T.DIV_CODE = K.DIV_CODE
                    WHERE T.DIV_CODE = {0}
                    ORDER BY T.UNIT_ID";

                var list = await _context.Database.SqlQueryRaw<BusinessUnitRow>(sql, divCode).ToListAsync(ct);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBusinessUnit([FromBody] BusinessUnitRequest req, CancellationToken ct)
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

                        if (req.UnitId == null || req.UnitId == 0)
                        {
                            // INSERT
                            var nextId = await _context.Database.SqlQueryRaw<decimal>(
                                "SELECT (NVL(MAX(UNIT_ID), 100000) + 1) AS \"Value\" FROM HRM_BUSNESS_UNIT_MAST WHERE DIV_CODE = {0}",
                                req.DivCode).FirstAsync(ct);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_BUSNESS_UNIT_MAST (DIV_CODE, UNIT_ID, UNIT_NAME, VALID, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, SYSDATE)",
                                req.DivCode, nextId, req.UnitName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN");
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_BUSNESS_UNIT_MAST 
                                SET UNIT_NAME = {0}, VALID = {1}, LAST_UPD_USER = {2}, LAST_UPD_DATE = SYSDATE 
                                WHERE UNIT_ID = {3} AND DIV_CODE = {4}",
                                req.UnitName?.ToUpper(), req.Valid ?? "VL", req.UserName ?? "ADMIN", req.UnitId, req.DivCode);
                        }

                        return Ok(new { success = true, message = "Business Unit saved successfully" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }
    }

    public class BusinessUnitRow
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public int DivCode { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class BusinessUnitRequest
    {
        public int? UnitId { get; set; }
        public string UnitName { get; set; }
        public int DivCode { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
