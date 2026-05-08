using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetDiscussionPointsListQuery : IRequest<List<DiscussionPointItem>>
    {
        public string Dept { get; set; }
    }
}
