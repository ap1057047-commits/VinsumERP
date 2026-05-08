using MediatR;

namespace ERP.Application.Queries
{
    public class GetBranchInOutWeightReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string BranchType { get; set; }
        public string Branch { get; set; }

        public GetBranchInOutWeightReportQuery(string fromDate, string toDate, string branchType, string branch)
        {
            FromDate = fromDate;
            ToDate = toDate;
            BranchType = branchType;
            Branch = branch;
        }
    }
}
