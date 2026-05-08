namespace ERP.Application.Queries
{
    public class GetSupplierListQuery
    {
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}