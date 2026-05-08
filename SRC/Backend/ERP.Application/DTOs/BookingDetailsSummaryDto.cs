namespace ERP.Application.DTOs.BookingDetails
{
    public class BookingDetailsSummaryDto
    {
        public string NewZone { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public int TotalDkt { get; set; }
        public decimal TotalWt { get; set; }
    }
}
