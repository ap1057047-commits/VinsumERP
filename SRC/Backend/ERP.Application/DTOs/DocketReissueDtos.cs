using System;

namespace ERP.Application.DTOs;

public class DocketReissueBranchDto
{
    public string BranchCode { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;
}

public class DocketReissueResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime? UpdatedOn { get; set; }
}




