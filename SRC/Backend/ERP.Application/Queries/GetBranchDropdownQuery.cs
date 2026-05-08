using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetBranchDropdownQuery() : IRequest<List<DropdownOptionDto>>;
}
