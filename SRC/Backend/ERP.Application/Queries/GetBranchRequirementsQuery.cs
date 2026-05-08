namespace ERP.Application.Queries
{
    public class GetBranchRequirementsQuery
    {
        public string BranchCode { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}