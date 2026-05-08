using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSmgTransDtl
{
    public int TransId { get; set; }

    public string? Vcode { get; set; }

    public string? Vgstin { get; set; }

    public string? Pono { get; set; }

    public string? ScheduleNo { get; set; }

    public DateOnly? ScheduleDate { get; set; }

    public TimeOnly? ScheduleTime { get; set; }

    public string? PartNo { get; set; }

    public int? Qty { get; set; }

    public string? InvNo { get; set; }

    public DateOnly? InvDate { get; set; }

    public string? HsnCode { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? Igst { get; set; }

    public decimal? Total { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
