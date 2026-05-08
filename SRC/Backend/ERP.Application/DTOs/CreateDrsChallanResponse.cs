namespace ERP.Application.DTOs
{
    public class CreateDrsChallanResponse
    {
        public bool IsSuccess { get; set; }
        public string ChallanNo { get; set; }
        public string Message { get; set; }
    }

    public class DocketItem
    {
        public string DwbNo { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int Pcs { get; set; }
        public decimal Weight { get; set; }
    }
}
