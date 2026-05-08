using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class GetSupplierServicesQueryHandler
    {
        private readonly ERPContext _context;

        public GetSupplierServicesQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<SupplierServiceDto>>> Handle(GetSupplierServicesQuery query)
        {
            try
            {
                var services = await _context.Set<CtSmmService>()
                    .Where(ss => ss.DivCode == query.DivCode &&
                                ss.BranchCode == query.BranchCode &&
                                ss.SupplierCode == query.SupplierCode)
                    .Select(ss => new SupplierServiceDto
                    {
                        DivCode = ss.DivCode,
                        BranchCode = ss.BranchCode,
                        ServiceCode = ss.ServiceCode,
                        SupplierCode = ss.SupplierCode,
                        ConsSuppCode = ss.ConsSuppCode,
                        PanNo = ss.PanNo,
                        SrNo = ss.SrNo,
                        ContractFromDate = ss.ContractFromDate,
                        ContractToDate = ss.ContractToDate,
                        Status = ss.Status,
                        TdsRate = ss.TdsRate,
                        PaymentHold = ss.PaymentHold,
                        Gstin = ss.Gstin,
                        TdsFlag = ss.TdsFlag
                    })
                    .ToListAsync();

                return new ApiResponseDto<List<SupplierServiceDto>>
                {
                    Success = true,
                    Data = null,//services,
                    Message = "Supplier services retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<SupplierServiceDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}