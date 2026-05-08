using System;

namespace ERP.Application.DTOs;

public class DocketMaterialDto
{
    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}

public class DocketMaterialDetailsDto
{
    public string BillNo { get; set; } = string.Empty;

    public string DocketNo { get; set; } = string.Empty;

    public string CurrentMaterial { get; set; } = string.Empty;

    public string? ProductCode { get; set; }
}

public class UpdateDocketMaterialResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}










