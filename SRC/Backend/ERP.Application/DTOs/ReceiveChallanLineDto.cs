namespace ERP.Application.DTOs
{
    public class ReceiveChallanLineDto
    {
        public string DwbNo { get; set; }
        public string MnfHdrId { get; set; }
        public string DispatchPcs { get; set; }
        public string DispatchWeight { get; set; }
        public string ShortPcs { get; set; }
        public string ExtraPcs { get; set; }
        public string Remark { get; set; }
        public bool IsSelected { get; set; }
        public string ToBranch { get; set; }
    }
}
