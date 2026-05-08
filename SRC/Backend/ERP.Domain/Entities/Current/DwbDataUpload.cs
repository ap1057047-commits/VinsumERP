using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbDataUpload
{
    public long? Dwbno { get; set; }

    public decimal? Weight { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Amount { get; set; }

    public string? ProductCode { get; set; }

    public string? Servicemode { get; set; }

    public int? BillCust { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Remarks { get; set; }

    public decimal? AwbChrg { get; set; }

    public decimal? Collection { get; set; }

    public decimal? Delivery { get; set; }

    public decimal? Dwb { get; set; }

    public decimal? EssChrg { get; set; }

    public decimal? Fov { get; set; }

    public decimal? Hamali { get; set; }

    public decimal? Misc { get; set; }

    public decimal? WhChrg { get; set; }

    public decimal? Actwt { get; set; }

    public DateOnly? DwbDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? Pkgs { get; set; }

    public string? BillBranch { get; set; }
}
