using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetCustomerLocationQuery : IRequest<List<DropdownItemDto>>
    {
        public bool IsOtherParty { get; set; }
    }
}
