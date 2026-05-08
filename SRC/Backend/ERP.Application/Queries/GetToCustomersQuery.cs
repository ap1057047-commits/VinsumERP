using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetToCustomersQuery : IRequest<IEnumerable<DropdownItemDto>>
    {
        public int FromCustomerCode { get; set; }

        public GetToCustomersQuery(int fromCustomerCode)
        {
            FromCustomerCode = fromCustomerCode;
        }
    }
}