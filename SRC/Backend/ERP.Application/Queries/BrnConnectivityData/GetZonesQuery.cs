using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BrnConnectivityData
{
    public class GetZonesQuery : IRequest<List<string>>
    {
        public string BranchType { get; set; }
        public string Branch { get; set; }
    }
}
