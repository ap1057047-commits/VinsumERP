using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StSmmCommu
{
    public decimal? ConsSuppCode { get; set; }

    public string? SuppPanNo { get; set; }

    public string? SuppBranchCode { get; set; }

    public decimal? SuppSrNo { get; set; }

    public string? CommType { get; set; }

    public string? CommName { get; set; }

    public string? CommAddress { get; set; }

    public string? CommCity { get; set; }

    public string? CommStateCode { get; set; }

    public decimal? CommPinCode { get; set; }

    public decimal? CommStdCode { get; set; }

    public decimal? CommTele { get; set; }

    public decimal? CommFax { get; set; }

    public decimal? CommmobNo { get; set; }

    public string? CommEmailId { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }

    public string? ModifiedByBranch { get; set; }

    public string? ModifiedByUser { get; set; }

    public DateOnly? ModifiedOnDate { get; set; }
}
