using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetBranchPaymentRequestBranchesQuery : IRequest<List<BranchOptionDto>>
    {
    }

    public class GetAccountSuggestionsQuery : IRequest<List<string>>
    {
        public string Prefix { get; set; }

        public GetAccountSuggestionsQuery(string prefix)
        {
            Prefix = prefix;
        }
    }

    public class GetVendorSuggestionsQuery : IRequest<List<string>>
    {
        public string Prefix { get; set; }

        public GetVendorSuggestionsQuery(string prefix)
        {
            Prefix = prefix;
        }
    }
}
