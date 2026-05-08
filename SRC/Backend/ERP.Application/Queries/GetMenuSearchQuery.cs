using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetMenuSearchQuery : IRequest<List<MenuSearchDto>>
    {
        public string? PrefixText { get; set; } = string.Empty;

        public string? UserType { get; set; }

        public string? UserCode { get; set; }

        public string? BranchCode { get; set; }

        public int? ErpType { get; set; }
    }

    public class GetFullMenuQuery : IRequest<List<MenuItemDto>>
    {
        public string UserType { get; set; }
        public string UserCode { get; set; }
        public string BranchCode { get; set; }
        public int ErpType { get; set; }
    }
}
