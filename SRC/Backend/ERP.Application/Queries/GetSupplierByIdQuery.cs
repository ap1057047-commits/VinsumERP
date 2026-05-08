namespace ERP.Application.Queries
{
    public class GetSupplierByIdQuery
    {
        public int DivCode { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string SupplierCode { get; set; }
    }
}