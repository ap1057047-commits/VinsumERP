using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StSmmDocDetail
{
    public decimal? ConsSuppCode { get; set; }

    public string? SuppPanNo { get; set; }

    public string? SuppBranchCode { get; set; }

    public decimal? SuppSrNo { get; set; }

    public string? DocName { get; set; }

    public string? FileUrl { get; set; }

    public string? FileName { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }

    public string? ModifiedByBranch { get; set; }

    public string? ModifiedByUser { get; set; }

    public DateOnly? ModifiedOnDate { get; set; }
}
