namespace ERP.Application.Commands
{
    public class BlacklistSupplierCommand
    {
        public int DivCode { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string SupplierCode { get; set; }
        public string BlacklistReason { get; set; }
        public string UserCode { get; set; }
    }
}