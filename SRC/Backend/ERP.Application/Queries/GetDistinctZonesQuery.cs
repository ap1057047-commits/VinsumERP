using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetDistinctZonesQuery : IRequest<IEnumerable<ZoneDto>>
    {
        public string BranchType { get; }

        public string? BranchCode { get; }

        public GetDistinctZonesQuery(string branchType, string? branchCode)
        {
            BranchType = branchType;
            BranchCode = branchCode;
        }
    }
}