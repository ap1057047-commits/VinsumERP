using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class ApproveSupplierCommandHandler
    {
        private readonly ERPContext _context;

        public ApproveSupplierCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(ApproveSupplierCommand command)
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

                supplier.ApprovalInd = "Y";
                supplier.ApprovedUser = command.ApprovedUser;
                supplier.ApprovalDate = DateOnly.FromDateTime(DateTime.Now);
                supplier.ApprovalRemark = command.ApprovalRemark;

                _context.Set<CtSmm>().Update(supplier);
                await _context.SaveChangesAsync();

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Supplier approved successfully!",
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