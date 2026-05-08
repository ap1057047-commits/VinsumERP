namespace ERP.Application.DTOs.Common
{
    public class SearchDocketDto
    {
        public string DwbNo { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Consignor { get; set; } = string.Empty;
        public string Consignee { get; set; } = string.Empty;
        public int TotalPcs { get; set; }
        public decimal ActualWeight { get; set; }
    }
}
