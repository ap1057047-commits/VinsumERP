using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerContractMasterInto
{
    public int SrNo { get; set; }

    public string ContractNo { get; set; } = null!;

    public DateOnly? ValidFromDate { get; set; }

    public DateOnly? ValidToDate { get; set; }

    public string? Applicable { get; set; }

    public int? CustomerCode { get; set; }
}
