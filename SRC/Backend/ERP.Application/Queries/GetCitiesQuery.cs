using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCitiesQuery(string State)
    : IRequest<List<DropdownItemDto>>;
}
