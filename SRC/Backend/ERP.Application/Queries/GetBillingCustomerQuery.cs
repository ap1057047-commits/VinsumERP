using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetBillingPartyQuery : IRequest<List<DropdownItemDto>>
    {
        public string PaymentBy { get; set; } 
        public string Consignor { get; set; } 
        public string Consignee { get; set; } 
        public string CustomerLocation { get; set; } 
    }
}
