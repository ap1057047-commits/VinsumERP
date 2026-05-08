using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerRateMaster
{
    public int CustomerCode { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string Mode { get; set; } = null!;

    public string ChargeType { get; set; } = null!;

    public int ChargeId { get; set; }

    public decimal? Rate { get; set; }

    public string ContractNo { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? MinimumWeight { get; set; }

    public string? FixRate { get; set; }

    public string Hamali { get; set; } = null!;

    public int? Cft { get; set; }
}
