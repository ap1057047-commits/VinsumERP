using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillDetailCreditNoteBackupOn19Nov2022
{
    public long? GroupInvNumber { get; set; }

    public string Branch { get; set; } = null!;

    public int BranchInvNumber { get; set; }

    public DateTime InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public int? SrNo { get; set; }

    public long Dwbno { get; set; }

    public DateTime? DwbDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? TotalPcs { get; set; }

    public decimal? ChargableWeight { get; set; }

    public int? SGroupInvNumber { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
