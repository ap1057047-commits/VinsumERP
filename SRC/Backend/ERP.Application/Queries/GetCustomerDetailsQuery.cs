using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerDetailsQuery(string CustomerCode, string BranchCode) : IRequest<CustomerDetailDto>;
}
