using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeKitMasterTemp
{
    public double? KitMasterId { get; set; }

    public string? KitType { get; set; }

    public double? ProductTypeMasterId { get; set; }

    public string? RpeId { get; set; }

    public double? RpeSystemId { get; set; }

    public double? Qty { get; set; }

    public string? Remarks { get; set; }

    public string? KitId { get; set; }

    public double? KitSystemId { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedDate { get; set; }

    public double? KitTypeId { get; set; }
}
