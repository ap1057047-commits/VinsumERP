using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBanksQuery : IRequest<List<BankOption>>
    {
    }

    public class GetAccountsQuery : IRequest<List<string>>
    {
        public string BankCode { get; set; }
    }

    public class GetReportTypesQuery : IRequest<List<ReportTypeOption>>
    {
        public string BankCode { get; set; }
    }

    public class GetAccountDetailDataQuery : IRequest<AccountDetailReportResponse>
    {
        public string Date { get; set; }
        public string BankAccount { get; set; }
        public string ReportType { get; set; }
    }
}
