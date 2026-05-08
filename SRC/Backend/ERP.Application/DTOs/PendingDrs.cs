namespace ERP.Application.DTOs
{
    public class PendingDrsItem
    {
        public string Zone { get; set; } = string.Empty;
        public string DrsBrn { get; set; } = string.Empty;
        public string DrsNo { get; set; } = string.Empty;
        public string? VehNo { get; set; }
        public string BkgStn { get; set; } = string.Empty;
        public string DktNo { get; set; } = string.Empty;
        public string DktDt { get; set; } = string.Empty;
        public string? DlyDt { get; set; }
        public string DrsDt { get; set; } = string.Empty;
        public string? Mode { get; set; }
        public string? Basis { get; set; }
        public string? Consigner { get; set; }
        public string? Consignee { get; set; }
    }

    public class PendingDrsRequest
    {
        public string FromDate { get; set; }
    }

    public class PendingDrsResponse
    {
        public List<PendingDrsItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}