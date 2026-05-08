using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomersByBranchCodeQuery(string BranchCode) : IRequest<List<CustomerDropdownItem>>;
}
