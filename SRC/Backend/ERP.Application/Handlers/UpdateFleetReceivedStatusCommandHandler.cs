using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class UpdateFleetReceivedStatusCommandHandler
    {
        private readonly ERPContext _context;

        public UpdateFleetReceivedStatusCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(UpdateFleetReceivedStatusCommand command)
        {
            try
            {
                // First update query
                var sql1 = @"
                    UPDATE A SET RECEIVED_BY = 'Y' 
                    FROM FLEET_ENTRY A 
                    WHERE (SELECT COUNT(1) FROM MnfHeader B 
                           JOIN BRANCH_MASTER C ON (B.TOBRN = C.BRANCH_CODE) 
                           WHERE A.FLEET_NO = B.REFNO 
                           AND B.ManifestType IN ('RC','Dummy') 
                           AND B.Ack_Ind = 'Y' 
                           AND (SELECT AreaOffice FROM BRANCH_MASTER WHERE BRANCH_CODE = A.ORIGIN) = C.AREAOFFICE) >= 1
                    AND A.RECEIVED_BY IS NULL";

                await _context.Database.ExecuteSqlRawAsync(sql1);

                // Second update query for specific vehicle
                var sql2 = @"
                    UPDATE FLEET_ENTRY 
                    SET RECEIVED_BY = 'Y' 
                    WHERE VEHICLE_NO = 'HR55X6024' 
                    AND FLEET_STATUS = 'OPEN' 
                    AND RECEIVED_BY IS NULL 
                    AND CAST(FLEET_DATE AS DATE) = CAST(GETDATE() - 7 AS DATE)";

                await _context.Database.ExecuteSqlRawAsync(sql2);

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Fleet received status updated successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}