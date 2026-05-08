using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class UpdateDiscussionPointsCommand : IRequest<DiscussionPointUpdateResponse>
    {
        public List<DiscussionPointUpdateItem> Items { get; set; }
    }
}
