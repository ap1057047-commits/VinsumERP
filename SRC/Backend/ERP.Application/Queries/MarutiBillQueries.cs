using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetMarutiBillsQuery : IRequest<List<MarutiBillOption>>
    {
    }
}
