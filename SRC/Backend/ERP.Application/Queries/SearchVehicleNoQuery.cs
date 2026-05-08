using MediatR;

namespace ERP.Application.Queries
{
    public class SearchVehicleNoQuery : IRequest<IEnumerable<string>>
    {
        public string PrefixText { get; }
        public string ContextKey { get; }
        public int Count { get; }

        public SearchVehicleNoQuery(string prefixText, string contextKey, int count)
        {
            PrefixText = prefixText ?? string.Empty;
            ContextKey = contextKey ?? string.Empty;
            Count = count;
        }
    }
}