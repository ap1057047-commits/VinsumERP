using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetOnlineDocketQuery : IRequest<OnlineDocketResponse>
    {
        public string BranchCode { get; set; }
    }
}
