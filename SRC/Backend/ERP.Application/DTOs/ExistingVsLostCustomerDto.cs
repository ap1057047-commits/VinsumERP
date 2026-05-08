namespace ERP.Application.DTOs
{
    public class ExistingVsLostCustomerDto
    {
        public string? Zone { get; set; }
        public string? Branch { get; set; }
        public int? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? PaymentType { get; set; }
        public string? Month { get; set; }
        public int? Dockets { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Amount { get; set; }
    }
}
