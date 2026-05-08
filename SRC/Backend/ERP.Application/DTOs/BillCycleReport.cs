namespace ERP.Application.DTOs
{
    public class BillCycleReportItem
    {
        public long DwbNo { get; set; } = 0;

        public string? DocketDate { get; set; } = string.Empty;

        public int CustomerCode { get; set; } = 0;
        public string CustomerName { get; set; } = string.Empty;

        public string BillingBranch { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;

        public string? DeliveryDate { get; set; } = string.Empty;

        // Delivery
        public int? DeliveryDays { get; set; }
        public decimal? DeliveryAvg { get; set; }

        // POD
        public string? PodSendDate { get; set; } = string.Empty;
        public string? PodReceiveDate { get; set; } = string.Empty;
        public int? PodDays { get; set; }
        public decimal? PodAvg { get; set; }

        // Billing
        public string? BillDate { get; set; } = string.Empty;
        public string? BillSubmitDate { get; set; } = string.Empty;
        public int? BillDays { get; set; }
        public decimal? BillAvg { get; set; }

        // Payment
        public string? PaymentReceiveDate { get; set; } = string.Empty;
        public int? TotalDaysTillSubmission { get; set; }
        public int? PaymentDays { get; set; }
        public decimal? PaymentAvg { get; set; }
    }


    public class BillCycleReportResponse
    {
        public List<BillCycleReportItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}
