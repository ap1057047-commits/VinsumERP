using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlAccount
{
    public int SerialNo { get; set; }

    public int GlAccountNature { get; set; }

    public int GlSchedule { get; set; }

    public int GlGroup { get; set; }

    public string GlAccountCode { get; set; } = null!;

    public string GlAccountDesc { get; set; } = null!;

    public string GlAccountType { get; set; } = null!;

    public string GlType { get; set; } = null!;

    public string ReqCostRef { get; set; } = null!;

    public string? ReqDocRef { get; set; }

    public string? ReqPaidTo { get; set; }

    public string? ReqReceivedFrom { get; set; }

    public string? FundTransfer { get; set; }

    public string? CreditAllowed { get; set; }

    public string? DebitAllowed { get; set; }

    public string? Reqrefno { get; set; }

    public string? Reqrefdate { get; set; }

    public DateTime GlOpeningDate { get; set; }

    public string UseStatus { get; set; } = null!;

    public string ActiveStatus { get; set; } = null!;

    public DateTime? ClosingDate { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? SubLedger { get; set; }

    public virtual FinGlAccountGroup FinGlAccountGroup { get; set; } = null!;
}
