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
    public class CategoryMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public CategoryMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        NVL(T.CAT_ID, 0) AS CatId,
                        NVL(T.CAT_CODE, ' ') AS CatCode,
                        NVL(T.CAT_NAME, ' ') AS CatName,
                        NVL(T.BUSINESS_UNIT, 0) AS UnitId,
                        NVL(B.UNIT_NAME, ' ') AS UnitName,
                        NVL(TO_CHAR(T.EFFECTIVE_DATE, 'YYYY-MM-DD'), ' ') AS EffDate,
                        NVL(T.DIV_CODE, 0) AS DivCode,
                        NVL(T.EFFECTIVE_STATUS, ' ') AS Valid,
                        NVL(M.USER_NAME, ' ') AS UserName,
                        NVL(TO_CHAR(T.AUD_DATE, 'DD-Mon-YYYY HH12:MI:SS AM'), ' ') AS AudDate,
                        NVL(K.USER_NAME, ' ') AS LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE, 'DD-Mon-YYYY HH12:MI:SS AM'), ' ') AS LastAudDate
                    FROM HRM_CATEGORY_MAST T
                    LEFT JOIN HRM_BUSNESS_UNIT_MAST B ON T.BUSINESS_UNIT = B.UNIT_ID AND T.DIV_CODE = B.DIV_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL M ON T.AUD_USER = M.USER_CODE AND T.DIV_CODE = M.DIV_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL K ON T.LAST_UPD_USER = K.USER_CODE AND T.DIV_CODE = K.DIV_CODE
                    WHERE T.DIV_CODE = {0}
                    ORDER BY T.CAT_ID DESC";

                var list = await _context.Database.SqlQueryRaw<CategoryRow>(sql, divCode).ToListAsync(ct);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveCategory([FromBody] CategoryMasterRequest req, CancellationToken ct)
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

                        // Check if exists by Code to decide Update vs Insert
                        // Legacy logic doesn't strictly use ID for update if code matches? 
                        // Actually let's assume if CatCode exists, we update. 
                        
                        var checkSql = "SELECT COUNT(*) FROM HRM_CATEGORY_MAST WHERE DIV_CODE = {0} AND CAT_CODE = {1}";
                        // We need to execute scalar.
                        // EF Core Raw SQL for scalar is tricky without a type.
                        // Let's us `ExecuteScalar` on the inner command.
                        
                        cmd.CommandText = $"SELECT COUNT(*) FROM HRM_CATEGORY_MAST WHERE DIV_CODE = {req.DivCode} AND CAT_CODE = '{req.CatCode}'";
                        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));

                        if (count > 0)
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_CATEGORY_MAST 
                                SET BUSINESS_UNIT = {0}, CAT_NAME = {1}, EFFECTIVE_DATE = {2}, EFFECTIVE_STATUS = {3}, LAST_UPD_USER = {4}, LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {5} AND CAT_CODE = {6}",
                                req.UnitId, req.CatName?.ToUpper(), req.EffDate, req.Valid ?? "VL", req.UserName ?? "ADMIN", req.DivCode, req.CatCode);

                            return Ok(new { success = true, message = "Category Updated Successfully" });
                        }
                        else
                        {
                            // INSERT
                            var nextId = await _context.Database.SqlQueryRaw<decimal>(
                                "SELECT (NVL(MAX(CAT_ID), 0) + 1) AS \"Value\" FROM HRM_CATEGORY_MAST WHERE DIV_CODE = {0}",
                                req.DivCode).FirstAsync(ct);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_CATEGORY_MAST (DIV_CODE, CAT_ID, CAT_CODE, CAT_NAME, BUSINESS_UNIT, EFFECTIVE_DATE, EFFECTIVE_STATUS, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, SYSDATE)",
                                req.DivCode, nextId, req.CatCode?.ToUpper(), req.CatName?.ToUpper(), req.UnitId, req.EffDate, req.Valid ?? "VL", req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Category Created Successfully" });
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

    public class CategoryRow
    {
        public int CatId { get; set; }
        public string CatCode { get; set; }
        public string CatName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string EffDate { get; set; }
        public int DivCode { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class CategoryMasterRequest
    {
        public int? CatId { get; set; }
        public string CatCode { get; set; }
        public string CatName { get; set; }
        public int UnitId { get; set; }
        public DateTime? EffDate { get; set; }
        public int DivCode { get; set; }
        public string Valid { get; set; }
        public string UserName { get; set; }
    }
}
