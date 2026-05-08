using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetCustomersByBranchQuery : IRequest<List<CustomerDto>>
    {
        public string Branch { get; set; } = string.Empty;
    }
}