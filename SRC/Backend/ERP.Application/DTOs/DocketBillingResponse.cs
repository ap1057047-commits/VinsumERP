namespace ERP.Application.DTOs
{
    public class DocketBillingResponse
    {
        public long DocketNo { get; set; }
        public string Docket_Date { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Bill_Branch { get; set; }
        public string Bill_Customer_Code { get; set; }
    }
}
