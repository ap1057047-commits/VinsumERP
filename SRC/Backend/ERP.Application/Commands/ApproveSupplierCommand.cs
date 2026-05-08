namespace ERP.Application.Commands
{
    public class ApproveSupplierCommand
    {
        public int DivCode { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string SupplierCode { get; set; }
        public string ApprovalRemark { get; set; }
        public string ApprovedUser { get; set; }
    }
}