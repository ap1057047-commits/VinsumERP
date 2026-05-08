namespace ERP.Application.DTOs;

public class ChallanDeleteDto
{
    public string ChallanNo { get; set; } = string.Empty;
    public string ChallanDate { get; set; } = string.Empty;
    public string ChallanType { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public string FromBranch { get; set; } = string.Empty;
    public string ToBranch { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public long? Packages { get; set; }
    public string Status { get; set; } = string.Empty;
    public string VehicleNo { get; set; } = string.Empty;
    public string TcsNo { get; set; } = string.Empty;
    public decimal? TcsWeight { get; set; }
    public List<ChallanDeleteDocketDto> Dockets { get; set; } = new();
}

public class ChallanDeleteDocketDto
{
    public string DocketNo { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public long? Packages { get; set; }
    public decimal? Weight { get; set; }
}

public class DeleteChallanResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}









