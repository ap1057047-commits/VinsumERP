using MediatR;
using ERP.Application.DTOs.LocalChallan;

namespace ERP.Application.Commands.LocalChallan
{
    public class CreateLocalChallanCommand : IRequest<string>
    {
        public CreateLocalChallanRequest Request { get; set; } = new();
    }
}
