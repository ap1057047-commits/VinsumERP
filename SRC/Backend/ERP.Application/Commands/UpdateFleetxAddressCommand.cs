using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public record UpdateFleetxAddressCommand(FleetxSaveRequest Request) : IRequest<string>;
}
