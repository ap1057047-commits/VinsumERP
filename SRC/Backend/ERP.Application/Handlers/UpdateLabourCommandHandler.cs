using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UpdateLabourCommandHandler
    {
        private readonly OracleDbContext _context;

        public UpdateLabourCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(UpdateLabourCommand request)
        {
            try
            {
                var dto = request.LabourDto;

                // Ensure we have an ID to update
                if (dto.LabourId == null || dto.LabourId == 0)
                {
                    return new ApiResponseDto<string> { Success = false, Message = "Labour ID is required for update." };
                }

                // Fetch existing record
                var entity = await _context.HRM_LABOUR_MAST
                    .FirstOrDefaultAsync(x => x.LABOUR_ID == dto.LabourId);

                if (entity == null)
                {
                    return new ApiResponseDto<string> { Success = false, Message = $"Labour Master with ID {dto.LabourId} not found." };
                }

                // Update fields
                entity.BRANCH_CODE = string.IsNullOrWhiteSpace(dto.BranchCode) ? "NA" : dto.BranchCode;
                entity.VENDOR_CODE = string.IsNullOrWhiteSpace(dto.VendorCode) ? "NA" : dto.VendorCode;
                entity.FIRST_NAME = string.IsNullOrWhiteSpace(dto.FirstName) ? "NA" : dto.FirstName;
                entity.LAST_NAME = string.IsNullOrWhiteSpace(dto.LastName) ? "NA" : dto.LastName;
                
                // Date logic
                if (dto.Doj.HasValue)
                    entity.DOJ = dto.Doj.Value;

                entity.LABOUR_TYPE = string.IsNullOrWhiteSpace(dto.LabourType) ? "NA" : dto.LabourType;
                // 🔹 Image Handling for Aadhaar
                if (!string.IsNullOrWhiteSpace(dto.AadhaarImg) && dto.AadhaarImg.Contains("base64,"))
                {
                    try
                    {
                        var dir = Path.Combine(Directory.GetCurrentDirectory(), "Employee_Doc", "Labour");
                        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                        var base64Data = dto.AadhaarImg.Split(',')[1];
                        var bytes = Convert.FromBase64String(base64Data);
                        var fileName = $"AADHAAR_{entity.LABOUR_ID}_{DateTime.Now:yyyyMMddHHmmss}.png";
                        var fullPath = Path.Combine(dir, fileName);
                        
                        await File.WriteAllBytesAsync(fullPath, bytes);
                        entity.AADHAAR_IMG = Path.Combine("Employee_Doc", "Labour", fileName);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Image Save Error: {ex.Message}");
                    }
                }
                else if (!string.IsNullOrWhiteSpace(dto.AadhaarImg))
                {
                    // If it's not base64, it might already be a path or a small string
                    entity.AADHAAR_IMG = dto.AadhaarImg;
                }

                // Use Manual SQL with OracleParameters for better data type control
                var sql = @"
                    UPDATE HRMSTEST.HRM_LABOUR_MAST SET 
                        BRANCH_CODE = :p0, VENDOR_CODE = :p1, FIRST_NAME = :p2, 
                        LAST_NAME = :p3, DOJ = :p4, LABOUR_TYPE = :p5, 
                        AADHAAR_IMG = :p6, PAN_NO = :p7, ADHAAR_NO = :p8, 
                        MOBILE_NO = :p9, ADDRESS = :p10, BIOMAX_CODE = :p11, 
                        ACTIVE_STATUS = :p12, SELF_PUNCH_FLAG = :p13, L_AMOUNT = :p14, 
                        IFSC_CODE = :p15, BANK_NAME = :p16, BANK_BRANCH = :p17, 
                        ACCOUNT_NO = :p18, LAST_UPD_USER = :p19, LAST_UPD_DATE = :p20
                    WHERE LABOUR_ID = :p21";

                var parameters = new[]
                {
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p0", string.IsNullOrWhiteSpace(dto.BranchCode) ? "NA" : dto.BranchCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p1", string.IsNullOrWhiteSpace(dto.VendorCode) ? "NA" : dto.VendorCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p2", string.IsNullOrWhiteSpace(dto.FirstName) ? "NA" : dto.FirstName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p3", string.IsNullOrWhiteSpace(dto.LastName) ? "NA" : dto.LastName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p4", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = dto.Doj ?? entity.DOJ ?? DateTime.Now },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p5", string.IsNullOrWhiteSpace(dto.LabourType) ? "NA" : dto.LabourType),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p6", entity.AADHAAR_IMG ?? "NA"), 
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p7", string.IsNullOrWhiteSpace(dto.PanNo) ? "NA" : dto.PanNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p8", string.IsNullOrWhiteSpace(dto.AdhaarNo) ? "NA" : dto.AdhaarNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p9", string.IsNullOrWhiteSpace(dto.MobileNo) ? "NA" : dto.MobileNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p10", string.IsNullOrWhiteSpace(dto.Address) ? "NA" : dto.Address),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p11", string.IsNullOrWhiteSpace(dto.BiomaxCode) ? "0" : dto.BiomaxCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p12", string.IsNullOrWhiteSpace(dto.ActiveStatus) ? "A" : dto.ActiveStatus),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p13", string.IsNullOrWhiteSpace(dto.SelfPunchFlag) ? "N" : dto.SelfPunchFlag),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p14", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal) { Value = dto.LAmount ?? 0 },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p15", string.IsNullOrWhiteSpace(dto.IfscCode) ? "NA" : dto.IfscCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p16", string.IsNullOrWhiteSpace(dto.BankName) ? "NA" : dto.BankName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p17", string.IsNullOrWhiteSpace(dto.BankBranch) ? "NA" : dto.BankBranch),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p18", string.IsNullOrWhiteSpace(dto.AccountNo) ? "NA" : dto.AccountNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p19", request.UserCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p20", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = DateTime.Now },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p21", dto.LabourId)
                };

                await _context.Database.ExecuteSqlRawAsync(sql, parameters);

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Labour updated successfully!",
                    Data = entity.LABOUR_ID.ToString()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string> 
                { 
                    Success = false, 
                    Message = $"An error occurred: {ex.Message} | Inner: {ex.InnerException?.Message}" 
                };
            }
        }
    }
}
