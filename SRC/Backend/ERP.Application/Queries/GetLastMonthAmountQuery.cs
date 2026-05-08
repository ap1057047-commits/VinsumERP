using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetLastMonthAmountQuery : IRequest<LastMonthAmountDto>
    {
        public string BranchCode { get; set; }
        public DateTime CurrentBillingMonth { get; set; }
    }
}