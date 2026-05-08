using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetSubTypesQuery : IRequest<List<string>>
    {
        public FilterType FilterType { get; set; }
    }
}