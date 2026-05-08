using ERP.Application.DTOs;
using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetRequirementTypesQuery() : IRequest<List<RequirementTypeDto>>;
}
