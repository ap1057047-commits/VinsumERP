using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CreditNoteDetailBkp
{
    public int Id { get; set; }

    public string BranchCode { get; set; } = null!;

    public decimal CreditNoteNo { get; set; }

    public DateTime CreditNoteDate { get; set; }

    public int SerialNo { get; set; }

    public string CreditNoteType { get; set; } = null!;

    public string CreditNoteRemarks { get; set; } = null!;

    public decimal CreditNoteAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public decimal? SubTotal { get; set; }
}
