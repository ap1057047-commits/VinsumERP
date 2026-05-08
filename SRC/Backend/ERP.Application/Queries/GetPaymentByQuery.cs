using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPaymentByQuery : IRequest<List<DropdownItemDto>>
    {
        public string PaymentBasisCode { get; set; }
    }
}
