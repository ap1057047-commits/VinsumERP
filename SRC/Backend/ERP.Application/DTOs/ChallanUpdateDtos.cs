namespace ERP.Application.DTOs;

public class ChallanUpdateDto
{
    public string ChallanNo { get; set; } = string.Empty;
    public string ChallanDate { get; set; } = string.Empty;
    public string FromBranch { get; set; } = string.Empty;
    public string ToBranch { get; set; } = string.Empty;
    public string ChallanType { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public string VehicleNo { get; set; } = string.Empty;
    public string TcsNo { get; set; } = string.Empty;
    public long? Packages { get; set; }
    public decimal? Weight { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ChallanBranchDto
{
    public string BranchCode { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
}

public class ChallanVehicleDto
{
    public string VehicleNo { get; set; } = string.Empty;
}

public class UpdateChallanResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}









