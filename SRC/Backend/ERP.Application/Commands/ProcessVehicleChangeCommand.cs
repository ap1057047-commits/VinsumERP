using MediatR;

namespace ERP.Application.Commands
{
    public class ProcessVehicleChangeResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public string OpenKm { get; set; }
        public string FleetLabel { get; set; }
        public IEnumerable<FleetOrTCSItem> DropdownItems { get; set; } = new List<FleetOrTCSItem>();
    }

    public class FleetOrTCSItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }

    public class ProcessVehicleChangeCommand : IRequest<ProcessVehicleChangeResult>
    {
        public string VehicleNo { get; }
        public string CurrentBranch { get; }

        public ProcessVehicleChangeCommand(string vehicleNo, string currentBranch)
        {
            VehicleNo = vehicleNo?.Trim() ?? string.Empty;
            CurrentBranch = currentBranch?.Trim() ?? string.Empty;
        }
    }
}