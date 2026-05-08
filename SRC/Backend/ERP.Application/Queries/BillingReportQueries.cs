using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class BillingSearchCustomersQuery : IRequest<List<string>>
    {
        public string SearchTerm { get; set; }
    }

    public class SearchBranchQuery : IRequest<List<string>>
    {
        public string SearchTerm { get; set; }
    }

    public class GetBillingReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Type { get; set; }
        public string SearchText { get; set; }
    }

    public class GetCooperBillDetailQuery : IRequest<List<Dictionary<string, object>>>
    {
        public long[] InvoiceNumbers { get; set; }
    }
}
