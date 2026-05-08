using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class ReceiveChallan : IRequest<bool>
    {
        public ReceiveChallanRequest Request { get; set; }
    }
}
