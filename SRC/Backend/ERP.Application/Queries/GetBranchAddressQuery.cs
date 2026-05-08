using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{

    public record GetBranchAddressQuery(string BranchCode) : IRequest<BranchAddressDto>;
}
