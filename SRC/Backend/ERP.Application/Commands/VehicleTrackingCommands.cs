using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveVehicleTrackingCommand : IRequest<VehicleTrackingSaveResponse>
    {
        public string? TrackingId { get; set; }
        public string? VehicleNo { get; set; }
        public string? VehicleType { get; set; }
        public string? ContactNo { get; set; }
        public string? WtCapacity { get; set; }
        public string? LoadWt { get; set; }
        public string? WtSlip { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? TargetTransit { get; set; }
        public string? DepartedOn { get; set; }
        public string? ArrivedOn { get; set; }
        public string? TcsNo { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public VehicleTrackingDetailRequest? Detail { get; set; }
    }
}
