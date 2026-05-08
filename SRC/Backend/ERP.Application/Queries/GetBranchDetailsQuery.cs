using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{

    public record GetBranchDetailsQuery() : IRequest<List<BranchDetailsDto>>;
}
