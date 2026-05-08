namespace ERP.Application.DTOs
{
    public class BillingReportRequest
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Type { get; set; }
        public string SearchText { get; set; }
    }

    public class CooperRequest
    {
        public long[] InvoiceNumbers { get; set; }
    }
}
