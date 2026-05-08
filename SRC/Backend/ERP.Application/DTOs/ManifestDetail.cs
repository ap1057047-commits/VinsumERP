namespace ERP.Application.DTOs
{
    public class ManifestDetail
    {
        public int MnfHdrId { get; set; }
        public long  Dwbno { get; set; }
        public string FromBranch { get; set; }
        public string ToBranch { get; set; }
        public DateTime Created_On { get; set; }
        public decimal Weight { get; set; }
    }
}
