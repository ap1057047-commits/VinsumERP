namespace ERP.Application.DTOs
{
    public class PrintChallanAcknowledgementDto
    {
        public string ChallanNo { get; set; } = string.Empty;
        public string ChallanDate { get; set; } = string.Empty;
        public string FromBranch { get; set; } = string.Empty;
        public string ToBranch { get; set; } = string.Empty;
        public string VehicleNo { get; set; } = string.Empty;
        public int TotalDockets { get; set; }
        public decimal TotalWeight { get; set; }
        public List<ChallanDocketDto> Dockets { get; set; } = new List<ChallanDocketDto>();
    }

    public class ChallanDocketDto
    {
        public string DocketNo { get; set; } = string.Empty;
        public string ConsigneeName { get; set; } = string.Empty;
        public int Packages { get; set; }
        public decimal Weight { get; set; }
    }

    public class PrintLoaDto
    {
        public string LoaNumber { get; set; } = string.Empty;
        public string LoaDate { get; set; } = string.Empty;
        public string VehicleNo { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string ValidFrom { get; set; } = string.Empty;
        public string ValidTo { get; set; } = string.Empty;
        public string AuthorizedBy { get; set; } = string.Empty;
    }
}

