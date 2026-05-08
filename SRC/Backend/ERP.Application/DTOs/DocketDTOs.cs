namespace ERP.Application.DTOs
{
    public class DocketSearchRequestDto
    {
        public string DocketNo { get; set; }
        public string BranchCode { get; set; }
    }

    public class DocketDetailsDto
    {
        public string DocketNo { get; set; }
        public string Date { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Basis { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        public string Billing { get; set; }
        public string Mode { get; set; }
        public string ServiceMode { get; set; }
        public string ActualWeight { get; set; }
        public string ChargeableWeight { get; set; }
        public int DwbId { get; set; }
        public string DeliveryStatus { get; set; }
        public string FreightStatus { get; set; }
        public string TotalSumValue { get; set; }
        public string CustomerGSTIN { get; set; }
        public string FromState { get; set; }
        public string ToState { get; set; }
        public string CustomerState { get; set; }
        public List<ChargeDetailDto> Charges { get; set; }
    }

    public class ChargeDetailDto
    {
        public string ChargeID { get; set; }
        public string ChargeDesc { get; set; }
        public string RangeFrom { get; set; }
        public string RangeTo { get; set; }
        public string MinCharge { get; set; }
        public string Amount { get; set; }
    }

    public class FreightUpdateRequestDto
    {
        public string DocketNo { get; set; }
        public string Date { get; set; }
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string ChargeableWeight { get; set; }
        public string Rate { get; set; }
        public string Tax { get; set; }
        public int DwbId { get; set; }
        public List<ChargeUpdateDto> Charges { get; set; }
        public string UserCode { get; set; }
    }

    public class ChargeUpdateDto
    {
        public string ChargeID { get; set; }
        public string ChargeType { get; set; }
        public string ChargeAmount { get; set; }
    }

    public class PendingDocketDto
    {
        public string DocketNo { get; set; }
        public string Date { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Mode { get; set; }
        public string Basis { get; set; }
        public string BillingCustomer { get; set; }
        public string BookingCustomer { get; set; }
        public string DeliveryCustomer { get; set; }
        public string Pieces { get; set; }
        public string ActualWeight { get; set; }
        public string ChargeableWeight { get; set; }
    }

    public class ServiceModeDto
    {
        public string Code { get; set; }
        public string ProductName { get; set; }
    }

    public class ServiceTypeDto
    {
        public string ServiceType { get; set; }
    }

    public class TaxDto
    {
        public string TextData { get; set; }
        public string ValueData { get; set; }
    }

    public class TaxRequestDto
    {
        public string Mode { get; set; }
        public string Basis { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CustomerGSTIN { get; set; }
        public string FromState { get; set; }
        public string ToState { get; set; }
        public string CustState { get; set; }
    }


    
}