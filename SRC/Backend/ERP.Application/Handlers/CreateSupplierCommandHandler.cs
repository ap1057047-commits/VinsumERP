using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class CreateSupplierCommandHandler
    {
        private readonly ERPContext _context;

        public CreateSupplierCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(CreateSupplierCommand command)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Validations
                    if (string.IsNullOrWhiteSpace(command.SupplierMaster.PanNo))
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Validation: PAN Number is required!"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(command.SupplierMaster.SupplierNamePan))
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Validation: Supplier Name (as per PAN) is required!"
                        };
                    }

                    // Check if supplier already exists
                    var exists = await _context.Set<CtSmm>()
                        .AnyAsync(s => s.DivCode == command.SupplierMaster.DivCode &&
                                      s.PanNo == command.SupplierMaster.PanNo &&
                                      s.BranchCode == command.SupplierMaster.BranchCode &&
                                      s.SupplierCode == command.SupplierMaster.SupplierCode);

                    if (exists)
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Supplier already exists with the same PAN and Supplier Code!"
                        };
                    }

                    // Create supplier master
                    var supplier = new CtSmm
                    {
                        DivCode = command.SupplierMaster.DivCode,
                        PanNo = command.SupplierMaster.PanNo,
                        BranchCode = command.SupplierMaster.BranchCode,
                        SupplierCode = command.SupplierMaster.SupplierCode,
                        ConsSuppCode = command.SupplierMaster.ConsSuppCode,
                        ConsSuppName = command.SupplierMaster.ConsSuppName,
                        SupplierNamePan = command.SupplierMaster.SupplierNamePan,
                        SupplierNameNonpan = command.SupplierMaster.SupplierNameNonPan,
                        TanNo = command.SupplierMaster.TanNo,
                        ContractFromDate = command.SupplierMaster.ContractFromDate,
                        CompanyType = command.SupplierMaster.CompanyType,
                        Address = command.SupplierMaster.Address,
                        City = command.SupplierMaster.City,
                        StateCode = command.SupplierMaster.StateCode,
                        PinCode = command.SupplierMaster.PinCode,
                        Country = command.SupplierMaster.Country,
                        StdCode = command.SupplierMaster.StdCode,
                        Landline1 = command.SupplierMaster.Landline1,
                        Landline2 = command.SupplierMaster.Landline2,
                        FaxNo = command.SupplierMaster.FaxNo,
                        MobileNo = command.SupplierMaster.MobileNo,
                        EmailId = command.SupplierMaster.EmailId,
                        DealingPerson = command.SupplierMaster.DealingPerson,
                        ServiceCode = command.SupplierMaster.ServiceCode,
                        AadharNo = command.SupplierMaster.AadharNo,
                        PassportNo = command.SupplierMaster.PassportNo,
                        Status = "A", // Active
                        ApprovalInd = "N", // Not approved initially
                        Blacklisted = "N",
                        AudUser = command.UserCode,
                        AudBranch = command.BranchCode,
                        AudDate = DateOnly.FromDateTime(DateTime.Now)
                    };

                    _context.Set<CtSmm>().Add(supplier);
                    await _context.SaveChangesAsync();

                    // Create supplier services
                    if (command.SupplierServices != null && command.SupplierServices.Count > 0)
                    {
                        foreach (var service in command.SupplierServices)
                        {
                            var supplierService = new CtSmmService
                            {
                                DivCode = command.SupplierMaster.DivCode,
                                BranchCode = command.SupplierMaster.BranchCode,
                                ServiceCode = service.ServiceCode,
                                SupplierCode = command.SupplierMaster.SupplierCode,
                                ConsSuppCode = command.SupplierMaster.ConsSuppCode,
                                PanNo = command.SupplierMaster.PanNo,
                                SrNo = service.SrNo,
                                ContractFromDate = service.ContractFromDate,
                                ContractToDate = service.ContractToDate,
                                Status = "A",
                                TdsRate = service.TdsRate,
                                PaymentHold = service.PaymentHold ?? "N",
                                Gstin = service.Gstin,
                                TdsFlag = service.TdsFlag ?? "N",
                                AudUser = command.UserCode,
                                AudBranch = command.BranchCode,
                                AudDate = DateOnly.FromDateTime(DateTime.Now)
                            };

                            _context.Set<CtSmmService>().Add(supplierService);
                        }

                        await _context.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();

                    return new ApiResponseDto<string>
                    {
                        Success = true,
                        Message = "Supplier created successfully!",
                        Data = command.SupplierMaster.SupplierCode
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