using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPinCodeQuery : IRequest<List<DropdownItemDto>>
    {
        public string DeliveryBranchCode { get; set; }
    }
}
