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
    public class DocumentMasterController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public DocumentMasterController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDocuments([FromQuery] int divCode, CancellationToken ct)
        {
            try
            {
                var sql = @"
                    SELECT 
                        NVL(TO_CHAR(T.DIV_CODE), ' ') as DivCode,
                        NVL(T.DOC_ID, 0) as DocId,
                        NVL(T.DOC_NAME, ' ') as DocName,
                        NVL(T.MANDATORY, ' ') as Mandatory,
                        0 as BusinessUnit,
                        NVL(M.USER_NAME, ' ') as UserName,
                        NVL(TO_CHAR(T.AUD_DATE,'DD-Mon-yyyy HH12:MI:SS AM'), ' ') as AudDate,
                        NVL(K.USER_NAME, ' ') as LastUserName,
                        NVL(TO_CHAR(T.LAST_UPD_DATE,'DD-Mon-yyyy HH12:MI:SS AM'), ' ') as LastAudDate
                    FROM HRM_DOCUMENT_MAST T
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL M ON T.DIV_CODE = M.DIV_CODE AND T.AUD_USER = M.USER_CODE
                    LEFT JOIN VINSUMCORE.CM_LOGIN_DTL K ON T.DIV_CODE = K.DIV_CODE AND T.LAST_UPD_USER = K.USER_CODE
                    WHERE T.DIV_CODE = {0}
                    ORDER BY T.DOC_ID DESC";

                var list = await _context.Database.SqlQueryRaw<DocumentRow>(sql, divCode).ToListAsync(ct);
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
                var businessUnits = await _context.Database.SqlQueryRaw<DocDropdownItem>(@"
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
        public async Task<IActionResult> SaveDocument([FromBody] DocumentRequest req, CancellationToken ct)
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

                        if (req.DocId == 0)
                        {
                            // INSERT
                            // Calculate Next ID
                            cmd.CommandText = $"SELECT NVL(MAX(DOC_ID), 0) + 1 FROM HRM_DOCUMENT_MAST WHERE DIV_CODE = {req.DivCode}";
                            var nextIdObj = await cmd.ExecuteScalarAsync(ct);
                            int nextId = Convert.ToInt32(nextIdObj);

                            await _context.Database.ExecuteSqlRawAsync(@"
                                INSERT INTO HRM_DOCUMENT_MAST (DIV_CODE, DOC_ID, DOC_NAME, MANDATORY, AUD_USER, AUD_DATE)
                                VALUES ({0}, {1}, {2}, {3}, {4}, SYSDATE)",
                                req.DivCode, nextId, req.DocName?.ToUpper(), req.Mandatory, req.UserName ?? "ADMIN");

                            return Ok(new { success = true, message = "Document Created Successfully" });
                        }
                        else
                        {
                            // UPDATE
                            await _context.Database.ExecuteSqlRawAsync(@"
                                UPDATE HRM_DOCUMENT_MAST 
                                SET DOC_NAME = {0}, 
                                    MANDATORY = {1}, 
                                    LAST_UPD_USER = {2}, 
                                    LAST_UPD_DATE = SYSDATE 
                                WHERE DIV_CODE = {3} AND DOC_ID = {4}",
                                req.DocName?.ToUpper(), req.Mandatory, req.UserName ?? "ADMIN", req.DivCode, req.DocId);

                            return Ok(new { success = true, message = "Document Updated Successfully" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        public class DocDropdownItem
        {
            public string value { get; set; }
            public string text { get; set; }
        }
    }

    public class DocumentRow
    {
        public string DivCode { get; set; }
        public int DocId { get; set; }
        public string DocName { get; set; }
        public string Mandatory { get; set; }
        public int? BusinessUnit { get; set; }
        public string UserName { get; set; }
        public string AudDate { get; set; }
        public string LastUserName { get; set; }
        public string LastAudDate { get; set; }
    }

    public class DocumentRequest
    {
        public int DocId { get; set; }
        public int DivCode { get; set; }
        public string DocName { get; set; }
        public string Mandatory { get; set; }
        public int? BusinessUnit { get; set; }
        public string UserName { get; set; }
    }
}
