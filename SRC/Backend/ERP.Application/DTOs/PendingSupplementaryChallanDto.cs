namespace ERP.Application.DTOs
{
    public class PendingSupplementaryChallanDto
    {
        public string Docket { get; set; }
        public string PreviousChallanNo { get; set; }
        public string FromBranch { get; set; }
        public string ToBranch { get; set; }
        public string Pcs { get; set; }
    }
}
