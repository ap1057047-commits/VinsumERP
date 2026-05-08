using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetFleetxByBranchQuery(string BranchCode) : IRequest<List<FleetxAddressBookDto>>;
}
