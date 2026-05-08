using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetBranchQuery() : IRequest<List<GetBranchDto>>;
}
