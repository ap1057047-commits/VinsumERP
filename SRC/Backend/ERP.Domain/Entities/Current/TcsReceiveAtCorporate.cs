using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsReceiveAtCorporate
{
    public int TcsNo { get; set; }

    public DateOnly? ReceiveDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public int? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
