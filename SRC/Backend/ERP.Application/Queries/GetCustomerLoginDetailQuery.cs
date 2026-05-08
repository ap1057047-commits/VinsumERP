using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerLoginDetailQuery(string CorpCustCode, string Type) : IRequest<CustomerLoginDetailResponse>;
}
