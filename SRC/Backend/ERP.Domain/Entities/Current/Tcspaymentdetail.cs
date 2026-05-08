using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Tcspaymentdetail
{
    public int? TcsNo { get; set; }

    public string? Branch { get; set; }

    public string? DocRef { get; set; }

    public int? Total { get; set; }

    public int? Hamali { get; set; }

    public int? ExtraKm { get; set; }

    public int? Halting { get; set; }

    public int? Rto { get; set; }

    public int? Incentive { get; set; }

    public int? LatePenality { get; set; }

    public int? MaterialDamage { get; set; }

    public int? OtherDed { get; set; }

    public int? Advance { get; set; }

    public int? Balance { get; set; }

    public int? TotalInc { get; set; }

    public int? TotalDed { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateOnly? DocDate { get; set; }

    public int? DocNo { get; set; }

    public decimal? TdsAmount { get; set; }

    public decimal? FinalAmount { get; set; }

    public string? DocBranch { get; set; }

    public string? BankName { get; set; }

    public string? BankAccNo { get; set; }

    public int? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public string? PayMode { get; set; }

    public string? DocType { get; set; }
}
