using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class UpdateFreightCommandHandler
    {
        private readonly ERPContext _context;

        public UpdateFreightCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(UpdateFreightCommand command)
        {
            try
            {
                // Validations
                if (string.IsNullOrWhiteSpace(command.DocketNo))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please search Docket first!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.Mode))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please select DWB Mode!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.ServiceType))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please select Service Type!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.Tax))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please select Tax!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.ChargeableWeight))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please fill Charge Weight!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.Rate))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please enter rate!"
                    };
                }

                if (command.Charges == null || command.Charges.Count <= 0)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Validation: Please provide Freight details!"
                    };
                }

                // Validate charge amounts
                foreach (var charge in command.Charges)
                {
                    if (string.IsNullOrWhiteSpace(charge.ChargeAmount))
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Validation: Please fill all freight amounts!"
                        };
                    }
                }

                // Begin transaction
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Check if freight is already updated using ExecuteSqlRaw
                        var checkSql = "SELECT ISNULL(SUM(ChargeAmount), 0) FROM DWBChargesDetails WHERE dwbno = {0}";
                        var existingSumList = await _context.Database
                            .SqlQueryRaw<decimal>(checkSql, command.DocketNo)
                            .ToListAsync();
                        
                        decimal existingSum = existingSumList.FirstOrDefault();

                        if (existingSum > 0)
                        {
                            await transaction.RollbackAsync();
                            return new ApiResponseDto<string>
                            {
                                Success = false,
                                Message = "Error: Freight is already updated!"
                            };
                        }

                        // Delete existing charges
                        await _context.Database.ExecuteSqlRawAsync(
                            "DELETE FROM DWBChargesDetails WHERE dwbno = {0}",
                            command.DocketNo);

                        // Insert new charges
                        foreach (var charge in command.Charges)
                        {
                            var insertChargeSql = @"
                                INSERT INTO DWBChargesDetails(DwbID, Dwbno, ChargeID, ChargeType, ChargeAmount, CreateDate, Created_By) 
                                VALUES({0}, {1}, {2}, {3}, {4}, GETDATE(), {5})";

                            await _context.Database.ExecuteSqlRawAsync(insertChargeSql,
                                command.DwbId,
                                command.DocketNo,
                                charge.ChargeID,
                                charge.ChargeType,
                                charge.ChargeAmount,
                                command.UserCode);
                        }

                        // Calculate total freight (same as freightcal() function)
                        decimal totalFreight = command.Charges.Sum(c => decimal.Parse(c.ChargeAmount));

                        // Insert into history
                        await _context.Database.ExecuteSqlRawAsync(
                            "INSERT INTO DWB_DATA_History SELECT * FROM DWB_DATA WHERE dwbno = {0}",
                            command.DocketNo);

                        // Update DWB_DATA
                        var updateSql = @"
                            UPDATE DWB_DATA 
                            SET dwb_date = {0}, 
                                rate = {1}, 
                                rateBasis = 'W', 
                                product_code = {2}, 
                                servicemode = {3}, 
                                CHARGABLE_WEIGHT = {4}, 
                                TOTAL_CHARGE = {5}, 
                                MODIFIED_DATE = GETDATE(),
                                MODIFIED_BY = {6} 
                            WHERE dwbno = {7}";

                        await _context.Database.ExecuteSqlRawAsync(updateSql,
                            command.Date,
                            command.Rate,
                            command.Mode,
                            command.ServiceType,
                            command.ChargeableWeight,
                            totalFreight,
                            command.UserCode,
                            command.DocketNo);

                        // Commit transaction
                        await transaction.CommitAsync();

                        return new ApiResponseDto<string>
                        {
                            Success = true,
                            Message = "Docket updated successfully!",
                            Data = command.DocketNo
                        };
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        throw new Exception($"Transaction failed: {ex.Message}", ex);
                    }
                }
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