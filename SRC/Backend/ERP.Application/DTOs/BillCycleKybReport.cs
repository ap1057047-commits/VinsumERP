namespace ERP.Application.DTOs
{
    public class BillCycleKybReportItem
    {
        public long DwbNo { get; set; } = 0;
        public string? DocketDate { get; set; } = string.Empty;

        public int CustomerCode { get; set; } = 0;
        public string CustomerName { get; set; } = string.Empty;

        public string BillingBranch { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;

        public string DeliveryDate { get; set; } = string.Empty;
        public int Days { get; set; }
        public decimal Avg { get; set; }

        public string PodSend { get; set; } = string.Empty;
        public string PodReceive { get; set; } = string.Empty;
        public int PodDays { get; set; }
        public decimal PodAvg { get; set; }

        public string BillDate { get; set; } = string.Empty;
        public string BillSubmit { get; set; } = string.Empty;
        public int BillDays { get; set; }
        public decimal BillAvg { get; set; }

        public string PaymentReceive { get; set; } = string.Empty;
        public int TotalDaysTillSubmission { get; set; }
        public int PaymentDays { get; set; }
        public decimal PaymentAvg { get; set; }
    }

    public class BillCycleKybReportResponse
    {
        public List<BillCycleKybReportItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}
