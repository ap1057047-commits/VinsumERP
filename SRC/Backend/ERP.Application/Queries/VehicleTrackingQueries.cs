using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetVehicleTrackingBranchesQuery : IRequest<List<VehicleTrackingBranchOption>>
    {
    }

    public class GetVehicleTrackingVehiclesQuery : IRequest<List<string>>
    {
        public string? Prefix { get; set; }
    }

    public class GetVehicleTrackingEntryQuery : IRequest<VehicleTrackingEntryResponse>
    {
        public string? VehicleNo { get; set; }
    }

    public class GetVehicleTrackingDownloadQuery : IRequest<VehicleTrackingDownloadResponse?>
    {
        public string? TrackingId { get; set; }
        public string? ReachedAt { get; set; }
        public string? TrackDate { get; set; }
    }
}
