namespace ERP.Application.DTOs
{
    public class BillPrintPaymentDto
    {
        public string MR_Branch { get; set; }
        public string MR_No_ { get; set; }
        public string MR_Date { get; set; }
        public string Adjustment_Date { get; set; }
        public decimal Invoice_Amount { get; set; }
        public decimal Adjustment_Amount { get; set; }
        public decimal Total_Deduction { get; set; }
        public string VCH_No_ { get; set; }
        public string VCH_Date { get; set; }
    }
}
