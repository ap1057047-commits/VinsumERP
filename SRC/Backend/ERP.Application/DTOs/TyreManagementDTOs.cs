namespace ERP.Application.DTOs
{
    public class TyreActionDto
    {
        public string VehicleNo { get; set; } = string.Empty;
        public string TyreNo { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // ATTACH or DETACH
        public DateTime ActionDate { get; set; }
        public string Position { get; set; } = string.Empty; // FL, FR, RL, RR, etc.
        public decimal? CurrentKm { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string EntryBy { get; set; } = string.Empty;
    }

    public class TyreActionResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string TyreNo { get; set; } = string.Empty;
    }
}

