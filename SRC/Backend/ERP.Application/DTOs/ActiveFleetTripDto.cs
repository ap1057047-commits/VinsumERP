namespace ERP.Application.DTOs
{
    public class ActiveFleetTripDto
    {
        public int? FleetNo { get; set; }
        public string? TripStartDate { get; set; }
        public string? VehicleNo { get; set; }
        public string? LiveLocation { get; set; }
        public string? LastUpdateAt { get; set; }
        public string? Origin { get; set; }
        public string? ViaPoints { get; set; }
        public string? Destination { get; set; }
        public string? DriverName { get; set; }
        public string? DriverNo { get; set; }
    }
}