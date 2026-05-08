namespace ERP.Application.DTOs;

public class CcpChallanReportRequest
{
    public string FromDate { get; set; }
    public string ToDate { get; set; }
    public string[] Origins { get; set; }
    public string[] Destinations { get; set; }
    public string ChallanType { get; set; }
    public bool Export { get; set; }
}

public class CcpDocketUpdatePayload
{
    public string DwbNo { get; set; }
    public string BookingBranch { get; set; }
    public string BookingDate { get; set; }
    public string ProductCode { get; set; }
    public string ServiceType { get; set; }
    public string PaymentBasis { get; set; }
    public string PaymentBy { get; set; }
    public string BillCustomerLocation { get; set; }
    public decimal? TotalAmount { get; set; }
    public string DeliveryBranch { get; set; }
    public string PinCode { get; set; }
    public string ConsignorCode { get; set; }
    public string ConsigneeCode { get; set; }
    public string BillingCode { get; set; }
    public int? TotalPkgs { get; set; }
    public decimal? ActualWeight { get; set; }
    public decimal? CbmWeight { get; set; }
    public decimal? Rate { get; set; }
    public decimal? ChargedWeight { get; set; }
    public string UserId { get; set; }
}

public class CcpShipmentRequest
{
    public string DwbNumbers { get; set; }
    public string RequestDate { get; set; }
    public string ShipmentId { get; set; }
    public bool IsUpdate { get; set; }
    public string UserId { get; set; }
}
