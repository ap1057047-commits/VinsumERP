using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerMasterInitQuery(string BranchCode) : IRequest<CustomerMasterInitDto>;
}
