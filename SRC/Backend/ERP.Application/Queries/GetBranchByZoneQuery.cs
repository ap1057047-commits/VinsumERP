using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetBranchByZoneQuery(string Zone)
    : IRequest<List<DropdownItemDto>>;
}
