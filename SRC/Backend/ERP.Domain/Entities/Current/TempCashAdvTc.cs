using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TempCashAdvTc
{
    public string Fin { get; set; } = null!;

    public DateTime? LibDate { get; set; }

    public string LibType { get; set; } = null!;

    public string? TcsBranch { get; set; }

    public string? Tcsno { get; set; }

    public DateTime? Tcsdate { get; set; }

    public string? Supplier { get; set; }

    public string? SupplierPan { get; set; }

    public decimal? TotLhc { get; set; }

    public decimal? Advance { get; set; }

    public int TcsotherAmount { get; set; }

    public int Tcsdeduction { get; set; }

    public int Tcsincentive { get; set; }

    public string Tdsapplicable { get; set; } = null!;

    public string TcspaymentBranch { get; set; } = null!;

    public string User1 { get; set; } = null!;

    public string? SupplierName { get; set; }

    public string? LorryNo { get; set; }

    public int? InvoiceRef { get; set; }

    public int Tdsamount { get; set; }

    public string PrePayAllowed { get; set; } = null!;

    public decimal? MaxPrePayAmount { get; set; }

    public string LibAccount { get; set; } = null!;

    public string PrePayAccount { get; set; } = null!;

    public string DocStatus { get; set; } = null!;

    public string? PaidStatus { get; set; }

    public decimal DebitAmount { get; set; }

    public DateOnly Vchdate { get; set; }

    public decimal LiabiNo { get; set; }

    public string LiabiBranch { get; set; } = null!;

    public string Accountname { get; set; } = null!;

    public string? Narration { get; set; }

    public string? Status { get; set; }

    public decimal? Balance { get; set; }
}
