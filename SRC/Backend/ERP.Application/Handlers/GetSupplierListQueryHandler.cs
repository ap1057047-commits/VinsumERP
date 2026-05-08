using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class GetSupplierListQueryHandler
    {
        private readonly ERPContext _context;

        public GetSupplierListQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<SupplierListDto>>> Handle(GetSupplierListQuery query)
        {
            try
            {
                var suppliersQuery = _context.Set<CtSmm>().AsQueryable();

                //Apply filters
                if (!string.IsNullOrWhiteSpace(query.SupplierCode))
                {
                    suppliersQuery = suppliersQuery.Where(s => s.SupplierCode.Contains(query.SupplierCode));
                }

                if (!string.IsNullOrWhiteSpace(query.SupplierName))
                {
                    suppliersQuery = suppliersQuery.Where(s => s.SupplierNamePan.Contains(query.SupplierName) ||
                                                               s.SupplierNameNonpan.Contains(query.SupplierName));
                }

                if (!string.IsNullOrWhiteSpace(query.PanNo))
                {
                    suppliersQuery = suppliersQuery.Where(s => s.PanNo == query.PanNo);
                }

                if (!string.IsNullOrWhiteSpace(query.BranchCode))
                {
                    suppliersQuery = suppliersQuery.Where(s => s.BranchCode == query.BranchCode);
                }

                if (!string.IsNullOrWhiteSpace(query.Status))
                {
                    suppliersQuery = suppliersQuery.Where(s => s.Status == query.Status);
                }

                var suppliers = await suppliersQuery
                    .OrderByDescending(s => s.AudDate)
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .Select(s => new SupplierListDto
                    {
                        DivCode = s.DivCode,
                        PanNo = s.PanNo,
                        BranchCode = s.BranchCode,
                        SupplierCode = s.SupplierCode,
                        SupplierNamePan = s.SupplierNamePan,
                        City = s.City,
                        MobileNo = s.MobileNo.ToString(),
                        EmailId = s.EmailId,
                        Status = s.Status,
                        Blacklisted = s.Blacklisted,
                        ApprovalInd = s.ApprovalInd
                    })
                    .ToListAsync();

                return new ApiResponseDto<List<SupplierListDto>>
                {
                    Success = true,
                    Data = null,//suppliers,
                    Message = "Suppliers retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<SupplierListDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}