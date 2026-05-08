using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtBookingSla
{
    public int? CnorCode { get; set; }

    public string? CnorContactName { get; set; }

    public string? CnorContactDesg { get; set; }

    public string? CnorContactEmail { get; set; }

    public string? CnorContactMobile { get; set; }

    public string? BkgBranch { get; set; }

    public string? DlyBranch { get; set; }

    public int? CneeCode { get; set; }

    public string? CneeContactName { get; set; }

    public string? CneeContactDesg { get; set; }

    public string? CneeContactEmail { get; set; }

    public string? CneeContactMobile { get; set; }

    public int? BkgWeight { get; set; }

    public int? FtlTatDays { get; set; }

    public int? FtlBizWeight { get; set; }

    public int? PtlTatDays { get; set; }

    public int? PtlBizWeight { get; set; }

    public int? ExpressTatDays { get; set; }

    public int? ExpressBizWeight { get; set; }

    public int? AirTatDays { get; set; }

    public int? AirBizWeight { get; set; }

    public int? TrainTatDays { get; set; }

    public int? TrainBizWeight { get; set; }

    public int? WhStockDays { get; set; }

    public int? WhAreRequired { get; set; }

    public string? PaymentModeBod { get; set; }

    public string? PaymentModeTbb { get; set; }

    public string? PaymentModeCod { get; set; }

    public int? PaymentDays { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
