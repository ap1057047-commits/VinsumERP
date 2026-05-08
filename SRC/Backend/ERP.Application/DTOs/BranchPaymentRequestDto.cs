namespace ERP.Application.DTOs
{
    public class PaymentRow
    {
        public string Branch { get; set; }
        public string AccountDescription { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Narration { get; set; }
        public string VendorName { get; set; }
        public string Amount { get; set; }
    }

    public class BranchPaymentSaveRequest
    {
        public List<PaymentRow> Items { get; set; }
        public string CreatedBy { get; set; }
    }

    public class BranchPaymentSaveResponse
    {
        public bool success { get; set; }
    }
}
