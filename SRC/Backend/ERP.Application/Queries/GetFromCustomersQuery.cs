using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetFromCustomersQuery : IRequest<IEnumerable<DropdownItemDto>>
    {
    }
}