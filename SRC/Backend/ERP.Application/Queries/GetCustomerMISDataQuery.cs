using MediatR;

namespace ERP.Application.Queries
{
    public record GetCustomerMISDataQuery(
        string FromDate,
        string ToDate,
        string CustType,
        string CustBranch,
        string Mode,
        string StockType,
        string DktType,
        string CustomerCode
    ) : IRequest<List<Dictionary<string, object>>>;
}
