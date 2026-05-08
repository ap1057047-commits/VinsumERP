using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{ 
    public record RemoveDocketsFromChallanCommand(int ChallanId,List<long> SelectedDockets) : IRequest<CommonResponse>; // Returns true if successful
}
