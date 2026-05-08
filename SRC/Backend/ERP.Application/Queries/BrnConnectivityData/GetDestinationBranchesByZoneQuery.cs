using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BrnConnectivityData
{
    public class GetDestinationBranchesByZoneQuery : IRequest<List<string>>
    {
        public string DestinationZone { get; set; }
    }
}
