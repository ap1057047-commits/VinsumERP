using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;

namespace ERP.Application.Handlers
{
    public class GetPaymentByQueryHandler : IRequestHandler<GetPaymentByQuery, List<DropdownItemDto>>
    {
        public Task<List<DropdownItemDto>> Handle(GetPaymentByQuery request, CancellationToken cancellationToken)
        {
            var resultList = new List<DropdownItemDto>();
            string code = request.PaymentBasisCode;

            if (code == "FOD" || code == "BOD")
            {
                resultList.Add(new DropdownItemDto { Text = "CONSIGNEE", Value = "CONSIGNEE" });
            }
            else if (code == "TBB")
            {
                resultList.Add(new DropdownItemDto { Text = "CONSIGNOR", Value = "CONSIGNOR" });
                resultList.Add(new DropdownItemDto { Text = "OTHER PARTY", Value = "OTHER PARTY" });
            }
            else // Covers "PAID" and any other default/unspecified codes
            {
                resultList.Add(new DropdownItemDto { Text = "CONSIGNOR", Value = "CONSIGNOR" });
            }

            return Task.FromResult(resultList);
        }
    }
}
