using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetYearlyZonesQuery : IRequest<List<DropdownItemDto>>
    {
        public string BranchType { get; set; } = "";
        public string BranchCode { get; set; } = "";
    }
}
