using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetIndentNoQuery : IRequest<List<DropdownItemDto>>
    {
        public string PickupBranchCode { get; set; }

        public string DestinationBranchCode { get; set; }
    }
}
