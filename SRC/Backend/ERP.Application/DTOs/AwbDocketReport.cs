namespace ERP.Application.DTOs
{
    public class AwbDocketReportItem
    {
        public string ChallanNo { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string TcsNo { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Dest { get; set; } = string.Empty;
        public string AwbNo { get; set; } = string.Empty;
        public string FlightNo { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string DwbNo { get; set; } = string.Empty;
        public string DktOrigin { get; set; } = string.Empty;
        public string DktDest { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public long Pkg { get; set; }
        public int? Qty { get; set; }
        public string ShipperName { get; set; } = string.Empty;
        public string ConsigneeName { get; set; } = string.Empty;
        public string BillCustName { get; set; } = string.Empty;
    }

    public class AwbDocketReportResponse
    {
        public List<AwbDocketReportItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}
