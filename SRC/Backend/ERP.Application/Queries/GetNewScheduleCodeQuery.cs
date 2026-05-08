using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetNewScheduleCodeQuery : IRequest<NewScheduleCodeDto>
    {
        public string Nature { get; set; }

        public GetNewScheduleCodeQuery(string nature)
        {
            Nature = nature;
        }
    }
}
