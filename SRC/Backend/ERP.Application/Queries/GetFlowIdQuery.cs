using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetFlowIdQuery : IRequest<List<DropdownItemDto>>
    {
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        public string DeliveryBranch { get; set; }
        public string ServiceTypePackaging { get; set; }
        public string ReturnCustomer { get; set; }

        public string CurrentBranch { get; set; }
    }
}
