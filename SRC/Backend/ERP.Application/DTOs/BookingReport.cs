namespace ERP.Application.DTOs
{
    public class BookingReportItem
    {
        public string DktNo { get; set; } = string.Empty;
        public string DktDate { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string OriginZone { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string DestZone { get; set; } = string.Empty;
        public string Basis { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public int Pkgs { get; set; }
        public decimal ActWt { get; set; }
        public decimal ChWt { get; set; }
        public string Service { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public string CNorCode { get; set; } = string.Empty;
        public string CNorName { get; set; } = string.Empty;
        public string CNeeCode { get; set; } = string.Empty;
        public string CNeeName { get; set; } = string.Empty;
        public string BillCustCode { get; set; } = string.Empty;
        public string BillCustName { get; set; } = string.Empty;
        public string CorpCode { get; set; } = string.Empty;
        public string CorpConsigneeName { get; set; } = string.Empty;
        public string DeliveryBranch { get; set; } = string.Empty;
        public string DeliveryZone { get; set; } = string.Empty;
        public string ArrivalTime { get; set; } = string.Empty;
        public string DelTime { get; set; } = string.Empty;
        public string DeliveryVehicle { get; set; } = string.Empty;
        public string BillNo { get; set; } = string.Empty;
        public string PodStmtNo { get; set; } = string.Empty;
        public string PodDispatchDate { get; set; } = string.Empty;
        public int? DispDtDlyDtDays { get; set; }
        public string PodRecBrn { get; set; } = string.Empty;
        public string PodRecDt { get; set; } = string.Empty;
        public int? PodRcvDtDispDtDays { get; set; }
        public decimal CftWt { get; set; }
        public string DrsNo { get; set; } = string.Empty;
        public string DrsDate { get; set; } = string.Empty;
        public string VehicleNo { get; set; } = string.Empty;
        public string TcsNo { get; set; } = string.Empty;
        public string TcsDate { get; set; } = string.Empty;
        public decimal TcsAmt { get; set; }
    }

    public class BranchInfo
    {
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
    }

    public enum BookingFilterType
    {
        ALL,
        SHIPPER_CODE,
        CONSIGNEE_CODE,
        Origin,
        DESTINATION,
        PRODUCT_CODE,
        PAYMENT_TYPE
    }

    public enum BookingUserType
    {
        CRPRT,
        OTHER
    }

    public class BookingReportRequest
    {
        public List<string> Zones { get; set; } = new();
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public BookingFilterType FilterType { get; set; } = BookingFilterType.ALL;
        public string? Customer { get; set; }
        public List<string> Branches { get; set; } = new();
        public string SubType { get; set; } = "ALL";
        public BookingUserType UserType { get; set; } = BookingUserType.CRPRT;
        public string? UserBranch { get; set; }
        public bool ExportToExcel { get; set; } = true;
    }

    public class BookingReportResponse
    {
        public List<BookingReportItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}