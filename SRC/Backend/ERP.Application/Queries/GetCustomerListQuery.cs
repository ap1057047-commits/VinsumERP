using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerListQuery(string Type) : IRequest<List<CustomerListItem>>;
}
