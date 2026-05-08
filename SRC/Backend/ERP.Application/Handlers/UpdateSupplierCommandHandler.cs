using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class UpdateSupplierCommandHandler
    {
        private readonly ERPContext _context;

        public UpdateSupplierCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(UpdateSupplierCommand command)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Find existing supplier
                    var supplier = await _context.Set<CtSmm>()
                        .FirstOrDefaultAsync(s => s.DivCode == command.SupplierMaster.DivCode &&
                                                 s.PanNo == command.SupplierMaster.PanNo &&
                                                 s.BranchCode == command.SupplierMaster.BranchCode &&
                                                 s.SupplierCode == command.SupplierMaster.SupplierCode);

                    if (supplier == null)
                    {
                        return new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = "Supplier not found!"
                        };
                    }

                    // Update supplier master
                    supplier.ConsSuppCode = command.SupplierMaster.ConsSuppCode;
                    supplier.ConsSuppName = command.SupplierMaster.ConsSuppName;
                    supplier.SupplierNamePan = command.SupplierMaster.SupplierNamePan;
                    supplier.SupplierNameNonpan = command.SupplierMaster.SupplierNameNonPan;
                    supplier.TanNo = command.SupplierMaster.TanNo;
                    supplier.ContractFromDate = command.SupplierMaster.ContractFromDate;
                    supplier.CompanyType = command.SupplierMaster.CompanyType;
                    supplier.Address = command.SupplierMaster.Address;
                    supplier.City = command.SupplierMaster.City;
                    supplier.StateCode = command.SupplierMaster.StateCode;
                    supplier.PinCode = command.SupplierMaster.PinCode;
                    supplier.Country = command.SupplierMaster.Country;
                    supplier.StdCode = command.SupplierMaster.StdCode;
                    supplier.Landline1 = command.SupplierMaster.Landline1;
                    supplier.Landline2 = command.SupplierMaster.Landline2;
                    supplier.FaxNo = command.SupplierMaster.FaxNo;
                    supplier.MobileNo = command.SupplierMaster.MobileNo;
                    supplier.EmailId = command.SupplierMaster.EmailId;
                    supplier.DealingPerson = command.SupplierMaster.DealingPerson;
                    supplier.ServiceCode = command.SupplierMaster.ServiceCode;
                    supplier.AadharNo = command.SupplierMaster.AadharNo;
                    supplier.PassportNo = command.SupplierMaster.PassportNo;
                    supplier.Status = command.SupplierMaster.Status;
                    supplier.AuditUser = command.UserCode;
                    supplier.AuditBranch = command.BranchCode;
                    supplier.AuditDate = DateOnly.FromDateTime(DateTime.Now);

                    _context.Set<CtSmm>().Update(supplier);
                    await _context.SaveChangesAsync();

                    // Delete existing services
                    var existingServices = await _context.Set<CtSmmService>()
                        .Where(ss => ss.DivCode == command.SupplierMaster.DivCode &&
                                    ss.BranchCode == command.SupplierMaster.BranchCode &&
                                    ss.SupplierCode == command.SupplierMaster.SupplierCode)
                        .ToListAsync();

                    _context.Set<CtSmmService>().RemoveRange(existingServices);
                    await _context.SaveChangesAsync();

                    //Add updated services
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
                        Message = "Supplier updated successfully!",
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