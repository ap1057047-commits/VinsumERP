using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillMemo
{
    public string? MemoNo { get; set; }

    public string? Branch { get; set; }

    public string? CustomerName { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CustomerAddress { get; set; }

    public int? BillNo { get; set; }

    public DateTime? BillDate { get; set; }

    public decimal? BillAmount { get; set; }

    public int? DocketNo { get; set; }

    public DateTime? DocketDate { get; set; }
}
