using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class BlacklistSupplierCommandHandler
    {
        private readonly ERPContext _context;

        public BlacklistSupplierCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(BlacklistSupplierCommand command)
        {
            try
            {
                var supplier = await _context.Set<CtSmm>()
                    .FirstOrDefaultAsync(s => s.DivCode == command.DivCode &&
                                             s.PanNo == command.PanNo &&
                                             s.BranchCode == command.BranchCode &&
                                             s.SupplierCode == command.SupplierCode);

                if (supplier == null)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Supplier not found!"
                    };
                }

                supplier.Blacklisted = "Y";
                supplier.BlacklistReason = command.BlacklistReason;
                supplier.Status = "I"; // Inactive
                supplier.AuditUser = command.UserCode;
                supplier.AuditDate = DateOnly.FromDateTime(DateTime.Now);

                _context.Set<CtSmm>().Update(supplier);
                await _context.SaveChangesAsync();

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Supplier blacklisted successfully!",
                    Data = command.SupplierCode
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