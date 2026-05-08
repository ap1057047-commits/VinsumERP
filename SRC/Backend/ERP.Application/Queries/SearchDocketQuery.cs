using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class SearchDocketQuery : IRequest<SearchDocketResult>
    {
        public string DateSelected { get; }
        public string VehicleNo { get; }
        public string FleetNoSelected { get; }
        public long DocketSearchText { get; }
        public string CurrentBranch { get; }
        public string VehicleTypeSelected { get; }

        public SearchDocketQuery(
            string dateSelected,
            string vehicleNo,
            string fleetNoSelected,
            long docketSearchText,
            string currentBranch,
            string vehicleTypeSelected)
        {
            DateSelected = dateSelected?.Trim() ?? string.Empty;
            VehicleNo = vehicleNo?.Trim() ?? string.Empty;
            FleetNoSelected = fleetNoSelected?.Trim() ?? string.Empty;
            DocketSearchText = docketSearchText;
            CurrentBranch = currentBranch?.Trim() ?? string.Empty;
            VehicleTypeSelected = vehicleTypeSelected?.Trim() ?? string.Empty;
        }
    }
}