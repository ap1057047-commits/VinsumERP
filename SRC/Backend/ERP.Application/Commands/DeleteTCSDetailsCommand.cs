using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class DeleteTCSDetailsCommand : IRequest<CommonResponse>
    {
        public int TcsNo { get; set; }
        
    }
   
}
