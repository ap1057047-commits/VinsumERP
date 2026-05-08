namespace ERP.Application.DTOs
{
    public class FleetxSaveRequest
    {
        public string BranchCode { get; set; }
        public string Address { get; set; }
        public string LatLong { get; set; }
        public string AddressBookType { get; set; }
        public string AddressBookCategory { get; set; }
        public int Radius { get; set; }
        public string UserCode { get; set; }
    }
}
