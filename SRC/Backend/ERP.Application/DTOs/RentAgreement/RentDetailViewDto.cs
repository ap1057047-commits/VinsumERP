namespace ERP.Application.DTOs.RentAgreement
{
    public class RentDetailViewDto
    {
        public string Owner { get; set; } = string.Empty;
        public string FromDate { get; set; } = string.Empty;
        public string ToDate { get; set; } = string.Empty;
        public decimal Advance { get; set; }
        public decimal RentAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal SecurityDeposit { get; set; }
        public string RentType { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public string RentTableHtml { get; set; } = string.Empty;
        public string VendorTableHtml { get; set; } = string.Empty;
    }
}
