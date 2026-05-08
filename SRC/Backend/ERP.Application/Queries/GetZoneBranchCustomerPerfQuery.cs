using MediatR;

namespace ERP.Application.Queries
{
    public class GetZoneBranchCustomerPerfQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Type { get; set; }
        public string Basis { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
