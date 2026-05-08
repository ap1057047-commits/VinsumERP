using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class GetSupplierByIdQueryHandler
    {
        private readonly ERPContext _context;

        public GetSupplierByIdQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<SupplierMasterDto>> Handle(GetSupplierByIdQuery query)
        {
            try
            {
                var supplier = await _context.Set<CtSmm>()
                    .Where(s => s.DivCode == query.DivCode &&
                               s.PanNo == query.PanNo &&
                               s.BranchCode == query.BranchCode &&
                               s.SupplierCode == query.SupplierCode)
                    .Select(s => new SupplierMasterDto
                    {
                        DivCode = s.DivCode,
                        PanNo = s.PanNo,
                        BranchCode = s.BranchCode,
                        SupplierCode = s.SupplierCode,
                        ConsSuppCode = s.ConsSuppCode,
                        ConsSuppName = s.ConsSuppName,
                        SupplierNamePan = s.SupplierNamePan,
                        SupplierNameNonPan = s.SupplierNameNonpan,
                        TanNo = s.TanNo,
                        ContractFromDate = s.ContractFromDate,
                        CompanyType = s.CompanyType,
                        Address = s.Address,
                        City = s.City,
                        StateCode = s.StateCode,
                        PinCode = s.PinCode,
                        Country = s.Country,
                        StdCode = s.StdCode,
                        Landline1 = s.Landline1,
                        Landline2 = s.Landline2,
                        FaxNo = s.FaxNo,
                        MobileNo = s.MobileNo,
                        EmailId = s.EmailId,
                        DealingPerson = s.DealingPerson,
                        ApprovalInd = s.ApprovalInd,
                        ApprovedUser = s.ApprovedUser,
                        ApprovalDate = s.ApprovalDate,
                        ApprovalRemark = s.ApprovalRemark,
                        ServiceCode = s.ServiceCode,
                        AadharNo = s.AadharNo,
                        PassportNo = s.PassportNo,
                        Status = s.Status,
                        Blacklisted = s.Blacklisted,
                        BlacklistReason = s.BlacklistReason
                    })
                    .FirstOrDefaultAsync();

                if (supplier == null)
                {
                    return new ApiResponseDto<SupplierMasterDto>
                    {
                        Success = false,
                        Message = "Supplier not found."
                    };
                }

                // Get selected services
                supplier.SelectedServices = await _context.Set<CtSmmService>()
                    .Where(ss => ss.DivCode == query.DivCode &&
                                ss.BranchCode == query.BranchCode &&
                                ss.SupplierCode == query.SupplierCode)
                    .Select(ss => ss.ServiceCode)
                    .ToListAsync();

                return new ApiResponseDto<SupplierMasterDto>
                {
                    Success = true,
                    Data = null,//supplier,
                    Message = "Supplier retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<SupplierMasterDto>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}