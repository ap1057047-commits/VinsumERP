using System;

namespace ERP.Application.DTOs.LocalChallan
{
    public class LocalChallanDocketDto
    {
        public string DwbNo { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Consignor { get; set; } = string.Empty;
        public string Consignee { get; set; } = string.Empty;
        public int Pcs { get; set; }
        public decimal Weight { get; set; }
    }
}
