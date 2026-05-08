using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetZoneQuery : IRequest<ZoneDto>
    {
        public string BranchCode { get; set; }
    }

}