namespace ERP.Application.DTOs
{
    public class PackagingReportDto
    {
        public long? Dwbno { get; set; }
        public string? DwbPostingDate { get; set; }
        public string? DwbEffectiveDate { get; set; }
        public int? FromCode { get; set; }
        public string? FromName { get; set; }
        public int? ToCode { get; set; }
        public string? ToName { get; set; }
        public string? TransactionType { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int? Rpeid { get; set; }
        public string? RpeDiscr { get; set; }
        public string? RpeType { get; set; }
        public int? KitCode { get; set; }
        public string? KitType { get; set; }
        public int? RpeQty { get; set; }
        public string? MaterialType { get; set; }
        public string? ProductDetail { get; set; }
        public int? ChallanNo { get; set; }
        public string? ChallanDate { get; set; }
        public string? ClnFrom { get; set; }
        public string? ClnTo { get; set; }
        public string? VhlNo { get; set; }
        public string? ReceiveDate { get; set; }
        public string? ClnType { get; set; }
    }
}
