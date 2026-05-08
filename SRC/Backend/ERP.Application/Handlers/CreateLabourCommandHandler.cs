using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class CreateLabourCommandHandler
    {
        private readonly OracleDbContext _context;

        public CreateLabourCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(CreateLabourCommand command)
        {
            // Note: OracleDbContext typically doesn't support async transactions in the same way depending on the provider version, 
            // but we'll try standard EF Core pattern.
            
            try
            {
                var dto = command.LabourDto;

                // Basic Validation
                if (dto == null) 
                    return new ApiResponseDto<string> { Success = false, Message = "Invalid Data" };

                // Manual ID Generation to avoid ORA-50032 Output Parameter Null issue
                var maxId = await _context.HRM_LABOUR_MAST.MaxAsync(x => (int?)x.LABOUR_ID) ?? 0;
                var newId = maxId + 1;

                // 🔹 Image Handling for Aadhaar
                string aadhaarPath = "NA";
                if (!string.IsNullOrWhiteSpace(dto.AadhaarImg) && dto.AadhaarImg.Contains("base64,"))
                {
                    try
                    {
                        var dir = Path.Combine(Directory.GetCurrentDirectory(), "Employee_Doc", "Labour");
                        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                        var base64Data = dto.AadhaarImg.Split(',')[1];
                        var bytes = Convert.FromBase64String(base64Data);
                        var fileName = $"AADHAAR_{newId}_{DateTime.Now:yyyyMMddHHmmss}.png";
                        var fullPath = Path.Combine(dir, fileName);
                        
                        await File.WriteAllBytesAsync(fullPath, bytes);
                        aadhaarPath = Path.Combine("Employee_Doc", "Labour", fileName);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Image Save Error: {ex.Message}");
                    }
                }

                // Use Manual SQL with OracleParameters for better data type control
                var sql = @"
                    INSERT INTO HRMSTEST.HRM_LABOUR_MAST (
                        LABOUR_ID, DIV_CODE, BRANCH_CODE, VENDOR_CODE, L_CODE, 
                        FIRST_NAME, LAST_NAME, DOJ, LABOUR_TYPE, ADDRESS, 
                        PAN_NO, ADHAAR_NO, MOBILE_NO, ACTIVE_STATUS, 
                        LOC_VARIFIED, PIC_VARIFIED, SELF_PUNCH_FLAG, SUPERVISOR_ID, 
                        SHIFT_FROM, SHIFT_TO, ZONE_SUPERVISOR, COSINE, L_AMOUNT, 
                        BANK_BRANCH, BANK_NAME, IFSC_CODE, ACCOUNT_NO, BIOMAX_CODE, 
                        IMG_PATH, USER_FCM_TOKEN, DOL, REQUESTED_IMG, AADHAAR_IMG, 
                        EMPLID, UOM, L_PASSWORD, LATITUDE, LONGITUDE, 
                        AUD_USER, AUD_DATE, LAST_UPD_USER, LAST_UPD_DATE
                    ) VALUES (
                        :p0, :p1, :p2, :p3, :p4, :p5, :p6, :p7, :p8, :p9, 
                        :p10, :p11, :p12, :p13, :p14, :p15, :p16, :p17, 
                        :p18, :p19, :p20, :p21, :p22, :p23, :p24, :p25, :p26, :p27, 
                        :p28, :p29, :p30, :p31, :p32, :p33, :p34, :p35, :p36, :p37, 
                        :p38, :p39, :p40, :p41
                    )";

                var parameters = new[]
                {
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p0", newId),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p1", dto.DivCode ?? 1),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p2", string.IsNullOrWhiteSpace(dto.BranchCode) ? "NA" : dto.BranchCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p3", string.IsNullOrWhiteSpace(dto.VendorCode) ? "NA" : dto.VendorCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p4", string.IsNullOrEmpty(dto.LCode) ? "AUTO" : dto.LCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p5", string.IsNullOrWhiteSpace(dto.FirstName) ? "NA" : dto.FirstName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p6", string.IsNullOrWhiteSpace(dto.LastName) ? "NA" : dto.LastName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p7", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = dto.Doj ?? DateTime.Now },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p8", string.IsNullOrWhiteSpace(dto.LabourType) ? "NA" : dto.LabourType),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p9", string.IsNullOrWhiteSpace(dto.Address) ? "NA" : dto.Address),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p10", string.IsNullOrWhiteSpace(dto.PanNo) ? "NA" : dto.PanNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p11", string.IsNullOrWhiteSpace(dto.AdhaarNo) ? "NA" : dto.AdhaarNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p12", string.IsNullOrWhiteSpace(dto.MobileNo) ? "NA" : dto.MobileNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p13", string.IsNullOrWhiteSpace(dto.ActiveStatus) ? "A" : dto.ActiveStatus),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p14", string.IsNullOrWhiteSpace(dto.LocVarified) ? "N" : dto.LocVarified),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p15", string.IsNullOrWhiteSpace(dto.PicVarified) ? "N" : dto.PicVarified),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p16", string.IsNullOrWhiteSpace(dto.SelfPunchFlag) ? "N" : dto.SelfPunchFlag),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p17", string.IsNullOrWhiteSpace(dto.SupervisorId) ? "0" : dto.SupervisorId),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p18", string.IsNullOrWhiteSpace(dto.ShiftFrom) ? "09:00" : dto.ShiftFrom),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p19", string.IsNullOrWhiteSpace(dto.ShiftTo) ? "18:00" : dto.ShiftTo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p20", string.IsNullOrWhiteSpace(dto.ZoneSupervisor) ? "0" : dto.ZoneSupervisor),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p21", string.IsNullOrWhiteSpace(dto.Cosine) ? "0" : dto.Cosine),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p22", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal) { Value = dto.LAmount ?? 0 },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p23", string.IsNullOrWhiteSpace(dto.BankBranch) ? "NA" : dto.BankBranch),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p24", string.IsNullOrWhiteSpace(dto.BankName) ? "NA" : dto.BankName),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p25", string.IsNullOrWhiteSpace(dto.IfscCode) ? "NA" : dto.IfscCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p26", string.IsNullOrWhiteSpace(dto.AccountNo) ? "NA" : dto.AccountNo),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p27", string.IsNullOrWhiteSpace(dto.BiomaxCode) ? "NA" : dto.BiomaxCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p28", string.IsNullOrWhiteSpace(dto.ImgPath) ? "NA" : dto.ImgPath),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p29", string.IsNullOrWhiteSpace(dto.UserFcmToken) ? "NA" : dto.UserFcmToken),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p30", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = (object)dto.Dol ?? DBNull.Value },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p31", string.IsNullOrWhiteSpace(dto.RequestedImg) ? "NA" : dto.RequestedImg),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p32", aadhaarPath),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p33", string.IsNullOrWhiteSpace(dto.EmplId) ? "0" : dto.EmplId),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p34", string.IsNullOrWhiteSpace(dto.Uom) ? "NA" : dto.Uom),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p35", string.IsNullOrWhiteSpace(dto.LPassword) ? "123456" : dto.LPassword),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p36", string.IsNullOrWhiteSpace(dto.Latitude) ? "0" : dto.Latitude),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p37", string.IsNullOrWhiteSpace(dto.Longitude) ? "0" : dto.Longitude),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p38", command.UserCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p39", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = DateTime.Now },
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p40", command.UserCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("p41", Oracle.ManagedDataAccess.Client.OracleDbType.Date) { Value = DateTime.Now }
                };

                await _context.Database.ExecuteSqlRawAsync(sql, parameters);

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Labour created successfully!",
                    Data = newId.ToString()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}"
                };
            }
        }
    }
}
