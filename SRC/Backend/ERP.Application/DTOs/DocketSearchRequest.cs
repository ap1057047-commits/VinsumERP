namespace ERP.Application.DTOs
{
    public class DocketSearchRequest
    {
        public string DateSelected { get; set; }
        public string VehicleNo { get; set; }
        public string FleetNoSelected { get; set; }
        public long DocketSearchText { get; set; }
        public string VehicleTypeSelected { get; set; }
    }
}
