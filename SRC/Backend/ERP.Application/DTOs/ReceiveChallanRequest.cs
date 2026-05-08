using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class ReceiveChallanRequest
    {
        public string ChallanNo { get; set; }
        public string BranchCode { get; set; }
        public string UserCode { get; set; }
        public string UnloadBy { get; set; }
        public string ArrivalDateTime { get; set; }
        public string OpenKm { get; set; }
        public string CloseKm { get; set; }
        public string Kilometer { get; set; }
        public string FleetOpenKm { get; set; }
        public string FleetCloseKm { get; set; }
        public string DistanceKm { get; set; }
        public string ReceiveRemark { get; set; }
        public string LeciNo { get; set; }
        public string ChallanType { get; set; }
        public bool FleetStatus { get; set; }
        public List<ReceiveChallanLineDto> Lines { get; set; }
    }
}
