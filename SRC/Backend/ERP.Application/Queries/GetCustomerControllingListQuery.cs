using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerControllingListQuery(string Branch, string CustomerCode) : IRequest<List<CustomerControllingRow>>;
}
