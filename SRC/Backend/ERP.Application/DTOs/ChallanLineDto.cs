namespace ERP.Application.DTOs
{
    public class ChallanLineDto
    {
        public string MnfHdrId { get; set; }
        public string DwbNo { get; set; }
        public string DwbDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        public string ProductCode { get; set; }
        public string TotalPcs { get; set; }
        public string TotalWeight { get; set; }
        public string DispatchPcs { get; set; }
        public string DispatchWeight { get; set; }
    }
}
