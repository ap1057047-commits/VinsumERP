using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetConsignorQuery : IRequest<List<DropdownItemDto>>
    {
        public string BranchCode { get; set; }
    }
}
