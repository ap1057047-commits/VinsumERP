using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/HRMS/Asset")]
    [ApiController]
    [Tags("HRMS")]
    public class AssetLocationController : ControllerBase
    {
        private readonly OracleDbContext _context;

        public AssetLocationController(OracleDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateAsset([FromForm] AssetAllocationRequestDto request)
        {
            try
            {
                var userId = HttpContext.Session.GetString("User") ?? "DEV_USER";

                // 1. File Upload
                string docPath = "";
                if (request.Doc != null && request.Doc.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Emp_Asset_Doc", request.EmplId);
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.Doc.FileName);
                    docPath = Path.Combine(uploadsFolder, fileName);
                    
                    using (var stream = new FileStream(docPath, FileMode.Create))
                    {
                        await request.Doc.CopyToAsync(stream);
                    }
                }

                using (var conn = (OracleConnection)_context.Database.GetDbConnection())
                {
                    if (conn.State != ConnectionState.Open) await conn.OpenAsync();

                    using (var cmd = conn.CreateCommand())
                    {
                        // 2. Generate SR_NO 
                        cmd.CommandText = "SELECT NVL(MAX(SR_NO), 0) + 1 FROM HRMSTEST.CT_IT_ASSET";
                        int nextSrNo = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                        // 3. Insert
                        cmd.CommandText = @"
                            INSERT INTO HRMSTEST.CT_IT_ASSET (
                                DIV_CODE, EMPLID, ASSET_CODE, SERIAL_NO, CONFIGURATION, 
                                DOC_PATH, VENDOR_NAME, INV_NO, INV_DATE, INV_VALUE, 
                                RECOVERY_AMT, APPROVED_BY, ISSUE_DATE, REMARKS, 
                                AUD_USER, AUD_DATE, SR_NO
                            ) VALUES (
                                :divCode, :emplId, :assetCode, :serialNo, :config, 
                                :docPath, :vendor, :invNo, :invDate, :invVal, 
                                :recovery, :approver, :issueDate, :remarks, 
                                :audUser, :audDate, :srNo
                            )";

                        cmd.Parameters.Clear();
                        
                        object parseDecimalVal(decimal? val) => val.HasValue ? (object)val.Value : DBNull.Value;

                        // Strategy: Use Varchar2 for IDs. Oracle will auto-convert to NUMBER if needed.
                        // This prevents ORA-01722 in C# parameter binding stage.
                        string dCode = string.IsNullOrEmpty(request.DivCode) ? "1" : request.DivCode;

                        cmd.Parameters.Add(new OracleParameter("divCode", OracleDbType.Varchar2)).Value = dCode;
                        cmd.Parameters.Add(new OracleParameter("emplId", OracleDbType.Varchar2)).Value = request.EmplId ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("assetCode", OracleDbType.Varchar2)).Value = request.AssetCode ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("serialNo", OracleDbType.Varchar2)).Value = request.SerialNo ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("config", OracleDbType.Varchar2)).Value = request.Configuration ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("docPath", OracleDbType.Varchar2)).Value = docPath ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("vendor", OracleDbType.Varchar2)).Value = request.VendorName ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invNo", OracleDbType.Varchar2)).Value = request.InvNo ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invDate", OracleDbType.Date)).Value = request.InvDate ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invVal", OracleDbType.Decimal)).Value = parseDecimalVal(request.InvValue);
                        cmd.Parameters.Add(new OracleParameter("recovery", OracleDbType.Decimal)).Value = parseDecimalVal(request.RecoveryAmt);
                        cmd.Parameters.Add(new OracleParameter("approver", OracleDbType.Varchar2)).Value = request.ApprovedBy ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("issueDate", OracleDbType.Date)).Value = request.IssueDate ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("remarks", OracleDbType.Varchar2)).Value = (request.IssuedPurpose + " " + request.Remarks).Trim() ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("audUser", OracleDbType.Varchar2)).Value = userId;
                        cmd.Parameters.Add(new OracleParameter("audDate", OracleDbType.Date)).Value = DateTime.Now;
                        cmd.Parameters.Add(new OracleParameter("srNo", OracleDbType.Int32)).Value = nextSrNo;

                        try 
                        {
                            await cmd.ExecuteNonQueryAsync();
                        }
                        catch (Exception ex)
                        {
                            // On failure, return full details for diagnosis
                            return StatusCode(500, new { 
                                success = false, 
                                message = $"Database Error: {ex.Message}",
                                details = $"dCode={dCode}, emplId={request.EmplId}, assetCode={request.AssetCode}, srNo={nextSrNo}"
                            });
                        }
                    }
                }

                return Ok(new { success = true, message = "Asset Allocated Successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? divCode = null, [FromQuery] string? emplId = null, [FromQuery] string? serialNo = null)
        {
            try
            {
                // Ensure divCode is numeric for the query
                string searchDiv = divCode ?? "1";
                if (!int.TryParse(searchDiv, out _)) searchDiv = "1";

                var query = from a in _context.CT_IT_ASSET
                            join am in _context.CM_IT_ASSET_MAST on new { a.DivCode, a.AssetCode } equals new { am.DivCode, am.AssetCode } into amJoin
                            from am in amJoin.DefaultIfEmpty() 
                            join e in _context.HRM_EMPLOYEE_MAST on a.EmplId equals e.EMPLID into eJoin
                            from e in eJoin.DefaultIfEmpty() 
                            where a.DivCode == searchDiv
                            select new 
                            {
                                a.DivCode,
                                a.SrNo,
                                a.EmplId,
                                e.FIRST_NAME,
                                e.LAST_NAME,
                                e.BUSINESS_UNIT,
                                a.SerialNo,
                                a.AssetCode,
                                amAssetName = am.AssetName,
                                a.Configuration,
                                a.ApprovedBy,
                                a.ReturnBy,
                                a.ReturnDate,
                                a.Remarks
                            };

                if (!string.IsNullOrEmpty(emplId)) query = query.Where(x => x.EmplId == emplId);
                if (!string.IsNullOrEmpty(serialNo)) query = query.Where(x => x.SerialNo == serialNo);

                var rawResults = await query.ToListAsync();

                var result = rawResults.Select(r => new AssetSearchResponseDto
                {
                    DivCode = r.DivCode,
                    SrNo = r.SrNo,
                    EmplId = r.EmplId,
                    EmpName = ((r.FIRST_NAME ?? "") + " " + (r.LAST_NAME ?? "")).Trim(),
                    BranchCode = r.BUSINESS_UNIT?.ToString() ?? "-", 
                    DeptName = "-", 
                    SerialNo = r.SerialNo,
                    AssetName = r.amAssetName ?? r.AssetCode,
                    AssetCode = r.AssetCode,
                    Configuration = r.Configuration,
                    ApprovedBy = r.ApprovedBy,
                    ReturnBy = r.ReturnBy,
                    ReturnDate = r.ReturnDate,
                    Remarks = r.Remarks
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.ToString() });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsset([FromForm] AssetAllocationRequestDto request)
        {
            try
            {
                var userId = HttpContext.Session.GetString("User") ?? "DEV_USER";

                using (var conn = (OracleConnection)_context.Database.GetDbConnection())
                {
                    if (conn.State != ConnectionState.Open) await conn.OpenAsync();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            UPDATE HRMSTEST.CT_IT_ASSET SET
                                CONFIGURATION = :config,
                                VENDOR_NAME = :vendor,
                                INV_NO = :invNo,
                                INV_DATE = :invDate,
                                INV_VALUE = :invVal,
                                RECOVERY_AMT = :recovery,
                                APPROVED_BY = :approver,
                                ISSUE_DATE = :issueDate,
                                REMARKS = :remarks,
                                LAST_UPD_USER = :updUser,
                                LAST_UPD_DATE = :updDate
                            WHERE SR_NO = :srNo";

                        cmd.Parameters.Clear();
                        object parseDecimalVal(decimal? val) => val.HasValue ? (object)val.Value : DBNull.Value;

                        cmd.Parameters.Add(new OracleParameter("config", OracleDbType.Varchar2)).Value = request.Configuration ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("vendor", OracleDbType.Varchar2)).Value = request.VendorName ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invNo", OracleDbType.Varchar2)).Value = request.InvNo ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invDate", OracleDbType.Date)).Value = request.InvDate ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("invVal", OracleDbType.Decimal)).Value = parseDecimalVal(request.InvValue);
                        cmd.Parameters.Add(new OracleParameter("recovery", OracleDbType.Decimal)).Value = parseDecimalVal(request.RecoveryAmt);
                        cmd.Parameters.Add(new OracleParameter("approver", OracleDbType.Varchar2)).Value = request.ApprovedBy ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("issueDate", OracleDbType.Date)).Value = request.IssueDate ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("remarks", OracleDbType.Varchar2)).Value = (request.IssuedPurpose + " " + request.Remarks).Trim() ?? (object)DBNull.Value;
                        cmd.Parameters.Add(new OracleParameter("updUser", OracleDbType.Varchar2)).Value = userId;
                        cmd.Parameters.Add(new OracleParameter("updDate", OracleDbType.Date)).Value = DateTime.Now;
                        cmd.Parameters.Add(new OracleParameter("srNo", OracleDbType.Int32)).Value = request.SrNo ?? 0;

                        try 
                        {
                            int affected = await cmd.ExecuteNonQueryAsync();
                            if (affected == 0) return NotFound(new { success = false, message = "Record not found" });
                        }
                        catch (Exception ex)
                        {
                            return StatusCode(500, new { 
                                success = false, 
                                message = $"Update Error: {ex.Message}", 
                                details = $"srNo={request.SrNo}" 
                            });
                        }
                    }
                }

                return Ok(new { success = true, message = "Asset Updated Successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.ToString() });
            }
        }
    }
}
