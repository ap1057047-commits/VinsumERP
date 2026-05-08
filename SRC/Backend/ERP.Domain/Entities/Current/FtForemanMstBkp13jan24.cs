using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FtForemanMstBkp13jan24
{
    public long FrmnId { get; set; }

    public string? ForemanName { get; set; }

    public string? VehicleNo { get; set; }

    public string? PancardNo { get; set; }

    public string? CardNoLast4digit { get; set; }

    public double? AcNo { get; set; }

    public string? IfscCode { get; set; }

    public string? NameInBank { get; set; }

    public string? Remark { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }
}
