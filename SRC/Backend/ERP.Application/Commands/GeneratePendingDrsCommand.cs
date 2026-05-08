using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GeneratePendingDrsCommand : IRequest<PendingDrsResponse>
    {
        public DateTime FromDate { get; set; }
    }
}