using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsItemLedgerSerialNo
{
    public decimal Id { get; set; }

    public int? ItemCode { get; set; }

    public string? SerialNo { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public decimal? LedgerId { get; set; }
}
