namespace ERP.Application.DTOs
{
    public class BillFlowActionUpdateItemDto
    {
        public string InvoiceNo { get; set; }
        public string FlowActionTaken { get; set; }
        public string ActionDate { get; set; }
        public string NewFlowDate { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public string CreatedOn { get; set; } // nullable
    }
}
