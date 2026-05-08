namespace ERP.Application.DTOs
{
    public class StockReportItem
    {
        public string Dwbno { get; set; } = string.Empty;
        public string BookingDate { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string CNorCode { get; set; } = string.Empty;
        public string? CNorName { get; set; }
        public string CNeeCode { get; set; } = string.Empty;
        public string? CNeeName { get; set; }
        public string BookingBasis { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public decimal ActWt { get; set; }
        public int TotalPkgs { get; set; }
        public int? TotalQty { get; set; }
        public string ChallanNo { get; set; } = string.Empty;
        public string ClnType { get; set; } = string.Empty;
        public string ClnOrgZone { get; set; } = string.Empty;
        public string ClnDestZone { get; set; } = string.Empty;
        public string ChallanDate { get; set; } = string.Empty;
        public string ChllanOrigin { get; set; } = string.Empty;
        public string ChallanDestination { get; set; } = string.Empty;
        public string? TCSNo { get; set; }
        public string? VehlNo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int IntransitDays { get; set; }
        public string BillStatus { get; set; } = string.Empty;
    }

    public class ModeOption
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class StockReportRequest
    {
        public string? FromBranch { get; set; }
        public List<string> ToBranches { get; set; } = new();
        public string? Mode { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 200;
        public bool Export { get; set; } = false;
    }

    public class StockReportResponse
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public List<StockReportItem> Rows { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public string? Error { get; set; }
    }
}