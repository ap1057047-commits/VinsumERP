using MediatR;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Queries.Common
{
    public class SearchDocketQuery : IRequest<List<SearchDocketDto>>
    {
        public string DwbNo { get; set; } = string.Empty;
        public string FromBranch { get; set; } = string.Empty;
        public DateTime ManifestDate { get; set; }
    }
}
