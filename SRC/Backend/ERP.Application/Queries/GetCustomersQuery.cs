using ERP.Application.DTOs;
using ERP.Domain.Entities.Current;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetCustomersQuery : IRequest<List<string>>
    {
        public string SearchQuery { get; set; } = string.Empty;
    }

    public class GetCustomerGSTQuery : IRequest<List<CustomerDTO>>
    {
        public string SearchQuery { get; set; } = string.Empty;
    }

    public class GetCustomerEinvoiceGSTQuery : IRequest<List<CustomerEinvoice>>
    {
        public string SearchQuery { get; set; } = string.Empty;
    }
    
    public class GetCustomersPanQuery : IRequest<List<DropdownItemDto>>
    {
        public bool IsCodeWise { get; set; } = false;
    }

    public class GetCustomerPackagingReportQuery : IRequest<List<PackagingReportDto>>
    {
        public string? FromDate { get; set; }

        public string? ToDate { get; set; }

        public string? PanNumber { get; set; }
        public int? CustomerCode { get; set; }
        public bool IsCodeWise { get; set; } = false;
    }
}