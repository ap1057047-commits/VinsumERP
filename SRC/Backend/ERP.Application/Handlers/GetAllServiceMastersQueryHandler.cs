using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class GetAllServiceMastersQueryHandler
    {
        private readonly ERPContext _context;

        public GetAllServiceMastersQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<ServiceMasterDto>>> Handle(GetAllServiceMastersQuery query)
        {
            try
            {
                var services = await _context.Set<CmSmmService>()
                    .Where(s => s.Status == "A") // Active services only
                    .OrderBy(s => s.SrNo)
                    .Select(s => new ServiceMasterDto
                    {
                        ServiceCode = s.ServiceCode,
                        ServiceDesc = s.ServiceDesc ?? string.Empty, // Handle null
                        SrNo = s.SrNo,
                        CostType = s.CostType ?? string.Empty, // Handle null
                        Status = s.Status ?? string.Empty, // Handle null
                        PurchaseOrderReq = s.PurchaseOrderReq ?? string.Empty, // Handle null
                        AdvanceAllowed = s.AdvanceAllowed ?? string.Empty, // Handle null
                        DepositReq = s.DepositReq ?? string.Empty, // Handle null
                        IsSelected = false
                    })
                    .ToListAsync();

                return new ApiResponseDto<List<ServiceMasterDto>>
                {
                    Success = true,
                    Data = null,//services,
                    Message = "Service masters retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<ServiceMasterDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}