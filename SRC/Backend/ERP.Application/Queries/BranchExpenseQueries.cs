using MediatR;

namespace ERP.Application.Queries
{
    public class GetBranchExpenseReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Type { get; set; }
        public string From { get; set; }
        public string To { get; set; }

        public GetBranchExpenseReportQuery(string type, string from, string to)
        {
            Type = type;
            From = from;
            To = to;
        }
    }

    public class GetBranchExpenseDownloadQuery : IRequest<(byte[] FileContent, string FileName)>
    {
        public string SrNo { get; set; }

        public GetBranchExpenseDownloadQuery(string srNo)
        {
            SrNo = srNo;
        }
    }
}
