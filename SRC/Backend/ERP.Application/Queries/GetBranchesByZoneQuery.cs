using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBranchesByZoneQuery : IRequest<IEnumerable<BranchesDto>>
    {
        public List<string> SelectedZones { get; }

        public GetBranchesByZoneQuery(List<string> selectedZones)
        {
            SelectedZones = selectedZones ?? new List<string>();
        }
    }
}