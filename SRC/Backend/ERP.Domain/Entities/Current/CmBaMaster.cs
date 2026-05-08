using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBaMaster
{
    public int Id { get; set; }

    public string? BranchCode { get; set; }

    public string? PanNo { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? GstinNo { get; set; }

    public decimal? BodRate { get; set; }

    public string? BodFlag { get; set; }

    public decimal? TbbRate { get; set; }

    public string? TbbFlag { get; set; }

    public decimal? FodRate { get; set; }

    public string? FodFlag { get; set; }

    public decimal? PaidRate { get; set; }

    public string? PaidFlag { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateOnly? ModifiedOn { get; set; }
}
