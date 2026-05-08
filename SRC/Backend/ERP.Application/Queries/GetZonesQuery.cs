using MediatR;

namespace ERP.Application.Queries
{
    public class GetZonesQuery : IRequest<List<string>>
    {
    }
}
