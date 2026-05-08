using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveBranchRequirementCommand
    {
        public DateTime RequestDate { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string RequestRaisedBy { get; set; }
        public int RequirementId { get; set; }
        public int Quantity { get; set; }
        public DateTime TAT { get; set; }
        public string ReasonOfRequirement { get; set; }
        public DateTime? LastServiceAndPurchase { get; set; }
        public decimal Quotation1 { get; set; }
        public decimal Quotation2 { get; set; }
        public decimal Quotation3 { get; set; }
        public string BranchQuotationFile1 { get; set; }
        public string BranchQuotationFile2 { get; set; }
        public string BranchQuotationFile3 { get; set; }
        public string Remarks { get; set; }
        public string UserCode { get; set; }
    }
}