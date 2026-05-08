using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CreditNoteTypeMaster
{
    public int SerialNo { get; set; }

    public string CreditNoteType { get; set; } = null!;

    public string CreditNoteTypeDesc { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
