namespace ERP.Application.DTOs
{
    public class BillFlowActionListDto
    {
        public string INVOICE_NO { get; set; }
        public string INVOICE_DATE { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public decimal TOTAL_AMOUNT { get; set; }
        public string FLOW_ACTION_TAKEN { get; set; }
        public string ACTION_DATE { get; set; }
        public string NEW_FLOW_DATE { get; set; }
        public string REMARKS { get; set; }
        public string CREATED_ON { get; set; }
        public string STATUS { get; set; }
    }
}
