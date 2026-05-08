namespace ERP.Application.DTOs
{
    public class VehicleTrackingBranchOption
    {
        public string? VAL { get; set; }
        public string? TEXT { get; set; }
    }

    public class VehicleTrackingSaveRequest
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

    public class VehicleTrackingDetailRequest
    {
        public string? ReachedAt { get; set; }
        public string? TrackDate { get; set; }
        public string? Remarks { get; set; }
        public string? ImageName { get; set; }
        public string? ImageBase64 { get; set; }
    }

    public class VehicleTrackingSaveResponse
    {
        public bool Success { get; set; }
        public string? TrackingId { get; set; }
    }

    public class VehicleTrackingEntryResponse
    {
        public object? Header { get; set; }
        public List<object>? Details { get; set; }
        public object? Suggestion { get; set; }
    }

    public class VehicleTrackingDownloadResponse
    {
        public byte[]? FileBytes { get; set; }
        public string? FileName { get; set; }
    }
}
