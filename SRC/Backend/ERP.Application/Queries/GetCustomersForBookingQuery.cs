using MediatR;

namespace ERP.Application.Queries
{
    public class GetCustomersForBookingQuery : IRequest<List<string>>
    {
        public string SearchQuery { get; set; } = string.Empty;
    }
}