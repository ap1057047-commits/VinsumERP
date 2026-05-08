using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;
using System;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class CreateLabourMasterCommandHandler
    {
        private readonly ERPContext _context;

        public CreateLabourMasterCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(CreateLabourMasterCommand command)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Validations
                    if (command.LabourMaster == null)
                    {
                         return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Invalid data."
                        };
                    }

                    if (string.IsNullOrWhiteSpace(command.LabourMaster.FirstName))
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Validation: First Name is required!"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(command.LabourMaster.BusinessUnit))
                    {
                         return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Validation: Business Unit is required!"
                        };
                    }

                    // Check duplicate by Aadhar or Mobile if provided
                    if (!string.IsNullOrWhiteSpace(command.LabourMaster.AadharNo))
                    {
                         var exists = await _context.LabourMasters
                            .AnyAsync(l => l.AadharNo == command.LabourMaster.AadharNo);
                         if (exists)
                         {
                             return new ApiResponseDto<string>
                            {
                                Success = false,
                                Message = "Validation: Labour with this Aadhar Number already exists."
                            };
                         }
                    }

                    var entity = new LabourMaster
                    {
                        LabourCode = "AUTO", // Or generate custom logic
                        BusinessUnit = command.LabourMaster.BusinessUnit,
                        BranchCode = command.LabourMaster.BranchCode,
                        VendorCode = command.LabourMaster.VendorCode,
                        FirstName = command.LabourMaster.FirstName,
                        LastName = command.LabourMaster.LastName,
                        Doj = command.LabourMaster.Doj,
                        LabourType = command.LabourMaster.LabourType,
                        PanNo = command.LabourMaster.PanNo,
                        AadharNo = command.LabourMaster.AadharNo,
                        AadharDocPath = command.LabourMaster.AadharDocPath,
                        Mobile = command.LabourMaster.Mobile,
                        Address = command.LabourMaster.Address,
                        BiomaxCode = command.LabourMaster.BiomaxCode,
                        ActiveStatus = command.LabourMaster.ActiveStatus ?? "ACTIVE",
                        SelfPunch = command.LabourMaster.SelfPunch,
                        SupervisorId = command.LabourMaster.SupervisorId,
                        IfscCode = command.LabourMaster.IfscCode,
                        BankName = command.LabourMaster.BankName,
                        BankBranch = command.LabourMaster.BankBranch,
                        AccountNumber = command.LabourMaster.AccountNumber,
                        Amount = command.LabourMaster.Amount,
                        GeneratedBy = command.UserCode,
                        GeneratedDate = DateTime.Now
                    };

                    _context.LabourMasters.Add(entity);
                    await _context.SaveChangesAsync();

                    // Optional: Update LabourCode with ID
                    entity.LabourCode = "LAB" + entity.LabourId.ToString("D5");
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return new ApiResponseDto<string>
                    {
                        Success = true,
                        Message = "Labour created successfully!",
                        Data = entity.LabourCode
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = $"Error: {ex.Message}"
                    };
                }
            }
        }
    }
}
