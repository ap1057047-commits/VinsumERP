using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public record SaveFleetxAddressCommand(FleetxSaveRequest Request) : IRequest<string>;
}
