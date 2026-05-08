namespace ERP.Application.DTOs
{
    public class CofEntryResponse
    {
        public Dictionary<string, object>? Header { get; set; }
        public List<Dictionary<string, object>>? Lines { get; set; }
        public List<BranchOption>? Branches { get; set; }
    }

    public class CofLine
    {
        public string? Docket_No { get; set; }
        public string? Invoice_No { get; set; }
        public string? Docket_Date { get; set; }
        public string? Invoice_Date { get; set; }
        public string? Booking_Weight { get; set; }
        public string? Delivery_Weight { get; set; }
        public string? Consignor { get; set; }
        public string? Consignee { get; set; }
    }

    public class CofSaveRequest
    {
        public string? CofNo { get; set; }
        public string? BookingBranch { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? DispatchedFrom { get; set; }
        public string? DispatchedTo { get; set; }
        public string? TptMode { get; set; }
        public string? NoOfArticle { get; set; }
        public string? DeliveryStatus { get; set; }
        public string? ActualBookedWeight { get; set; }
        public string? DeliveredWeight { get; set; }
        public string? PkgMode { get; set; }
        public string? Remarks { get; set; }
        public string? TotalInvAmt { get; set; }
        public List<CofLine>? Lines { get; set; }
        public string? UserId { get; set; }
    }

    public class CofSaveResponse
    {
        public bool Saved { get; set; }
    }
}
