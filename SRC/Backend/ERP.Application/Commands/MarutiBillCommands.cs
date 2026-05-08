using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SubmitMarutiBillCommand : IRequest<MarutiBillSubmitResponse>
    {
        public MarutiBillSubmitRequest Request { get; set; }
    }
}
