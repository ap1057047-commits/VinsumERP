using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BrnConnectivityData
{
    public class GetOriginBranchesByZoneQuery : IRequest<List<string>>
    {
        public string OriginZone { get; set; }
    }
}
