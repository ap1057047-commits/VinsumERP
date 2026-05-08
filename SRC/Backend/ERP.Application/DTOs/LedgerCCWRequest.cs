namespace ERP.Application.DTOs
{
    public class LedgerCCWRequest
    {
        public string FromMonth { get; set; }
        public string ToMonth { get; set; }
        public string Branch { get; set; }
        public string? CostCode { get; set; }
    }
}
