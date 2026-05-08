using MediatR;

namespace ERP.Application.Queries
{
    public class SearchCustomersByNameQuery: IRequest<List<string>>
    {
        public string PrefixText { get; set; } = "";
    }
}
