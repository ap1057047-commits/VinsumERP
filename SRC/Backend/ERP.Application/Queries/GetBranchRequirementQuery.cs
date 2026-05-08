using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetBranchRequirementQuery() : IRequest<List<BranchRequirement>>;
}
