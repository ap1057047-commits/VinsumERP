using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetConsigneeQuery : IRequest<List<DropdownItemDto>>
    {
        public string DeliveryBranchCode { get; set; }

        public string PaymentBasisCode { get; set; }
    }
}
