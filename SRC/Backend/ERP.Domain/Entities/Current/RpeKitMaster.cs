using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeKitMaster
{
    public int KitMasterId { get; set; }

    public string? KitType { get; set; }

    public int? ProductTypeMasterId { get; set; }

    public string? RpeId { get; set; }

    public int? RpeSystemId { get; set; }

    public int? Qty { get; set; }

    public string? Remarks { get; set; }

    public string? KitId { get; set; }

    public int? KitSystemId { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? KitTypeId { get; set; }
}
