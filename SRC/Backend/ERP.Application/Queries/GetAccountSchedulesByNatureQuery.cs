using MediatR;

namespace ERP.Application.Queries
{
    public class GetAccountSchedulesByNatureQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Nature { get; set; }

        public GetAccountSchedulesByNatureQuery(string nature)
        {
            Nature = nature;
        }
    }
}
