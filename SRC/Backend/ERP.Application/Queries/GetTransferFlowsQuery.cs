using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetTransferFlowsQuery : IRequest<IEnumerable<DropdownItemDto>>
    {
        public int FromCustomerCode { get; set; }
        public int ToCustomerCode { get; set; }

        public GetTransferFlowsQuery(int fromCustomerCode, int toCustomerCode)
        {
            FromCustomerCode = fromCustomerCode;
            ToCustomerCode = toCustomerCode;
        }
    }
}