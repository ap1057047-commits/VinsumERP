using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetCustomerAdviseAndRemarksQuery : IRequest<List<CustomerAdviseRemarksDto>>
    {
        public string Branch { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
    }
}